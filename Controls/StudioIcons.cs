using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace VisionViewers
{
    internal static class StudioIcons
    {
        private static readonly ConditionalWeakTable<Control, Binding> Bindings = new ConditionalWeakTable<Control, Binding>();

        internal static void Set(Button button, string name, int size = 16, bool keepText = false)
        {
            var binding = Bindings.GetValue(button, key => new Binding(key));
            binding.IconOnly = !keepText;
            if (!keepText)
            {
                button.AutoSize = false;
                button.MinimumSize = Size.Empty;
                button.Padding = Padding.Empty;
                button.Width = 36;
                button.ImageAlign = ContentAlignment.MiddleCenter;
                button.TextImageRelation = TextImageRelation.Overlay;
            }
            binding.Update(name, size);
        }

        internal static void Set(Label label, string name, int size = 16)
        {
            label.ImageAlign = ContentAlignment.MiddleCenter;
            Bind(label, name, size);
        }

        private static void Bind(Control control, string name, int size)
        {
            var binding = Bindings.GetValue(control, key => new Binding(key));
            binding.Update(name, size);
        }

        private sealed class Binding
        {
            private readonly Control _control;
            private string _name;
            private int _size;
            private string _renderKey;
            private Image _image;
            private ToolTip _tooltip;
            internal bool IconOnly;
            private bool _updatingText;

            internal Binding(Control control)
            {
                _control = control;
                control.ForeColorChanged += Refresh;
                control.TextChanged += Refresh;
                control.EnabledChanged += Refresh;
                control.HandleCreated += Refresh;
                control.DpiChangedAfterParent += Refresh;
                control.Disposed += (sender, e) => { _tooltip?.Dispose(); _image?.Dispose(); _image = null; };
            }

            internal void Update(string name, int size)
            {
                _name = name;
                _size = size;
                Refresh(null, EventArgs.Empty);
            }

            private void Refresh(object sender, EventArgs e)
            {
                if (_control.IsDisposed || _name == null) return;
                if (IconOnly && !_updatingText)
                {
                    _updatingText = true;
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(_control.Text))
                        {
                            _control.AccessibleName = _control.Text;
                            if (_tooltip == null) _tooltip = new ToolTip { ShowAlways = true, InitialDelay = 350, ReshowDelay = 100, AutoPopDelay = 8000 };
                            _tooltip.SetToolTip(_control, _control.Text);
                            _control.Text = string.Empty;
                        }
                        else if (_tooltip == null && !string.IsNullOrWhiteSpace(_control.AccessibleName))
                        {
                            _tooltip = new ToolTip { ShowAlways = true, InitialDelay = 350 };
                            _tooltip.SetToolTip(_control, _control.AccessibleName);
                        }
                    }
                    finally { _updatingText = false; }
                }
                string color = !_control.Enabled ? "muted" : _control.ForeColor == StudioTheme.Accent ? "accent"
                    : _control.ForeColor == StudioTheme.Danger ? "danger" : "normal";
                int pixels = Math.Max(1, (int)Math.Round(_size * _control.DeviceDpi / 96.0));
                int gap = _control is Button && !string.IsNullOrEmpty(_control.Text) ? (int)Math.Round(5 * _control.DeviceDpi / 96.0) : 0;
                string key = _name + "-" + color + "-" + pixels + "-" + gap;
                if (_renderKey == key) return;
                string resource = "VisionViewers.Icons." + _name + "-" + color + ".png";
                using (var stream = typeof(StudioIcons).Assembly.GetManifestResourceStream(resource))
                {
                    if (stream == null) throw new InvalidOperationException("Missing icon resource: " + resource);
                    using (var source = Image.FromStream(stream))
                    {
                        var image = new Bitmap(pixels + gap, pixels, PixelFormat.Format32bppPArgb);
                        image.SetResolution(_control.DeviceDpi, _control.DeviceDpi);
                        using (var graphics = Graphics.FromImage(image))
                        {
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            graphics.DrawImage(source, new Rectangle(0, 0, pixels, pixels));
                        }
                        var old = _image;
                        _image = image;
                        if (_control is Button button) button.Image = image;
                        else if (_control is Label label) label.Image = image;
                        old?.Dispose();
                        _renderKey = key;
                    }
                }
            }
        }
    }
}
