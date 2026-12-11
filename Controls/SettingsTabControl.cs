using System.Drawing;
using System.Windows.Forms;

namespace VisionViewers
{
    // Presentation only: keep native tab selection and keyboard navigation.
    public sealed class SettingsTabControl : TabControl
    {
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (TabCount == 0) return;
            int width = System.Math.Max(92, (ClientSize.Width - 12 * TabCount - 4) / TabCount);
            if (ItemSize.Width != width) ItemSize = new Size(width, ItemSize.Height);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            base.OnDrawItem(e);
            if (e.Index < 0 || e.Index >= TabCount) return;

            bool selected = e.Index == SelectedIndex;
            var bounds = e.Bounds;
            var accent = Color.FromArgb(71, 217, 204);
            var foreground = selected ? Color.WhiteSmoke : Color.FromArgb(174, 192, 210);
            using (var background = new SolidBrush(selected ? Color.FromArgb(28, 57, 67) : Color.FromArgb(24, 33, 46)))
                e.Graphics.FillRectangle(background, bounds);
            if (selected)
                using (var marker = new SolidBrush(accent))
                    e.Graphics.FillRectangle(marker, bounds.Left + 1, bounds.Bottom - 3, bounds.Width - 2, 3);

            TextRenderer.DrawText(e.Graphics, TabPages[e.Index].Text, Font, bounds, foreground,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (Focused && ShowFocusCues && selected)
            {
                bounds.Inflate(-3, -4);
                ControlPaint.DrawFocusRectangle(e.Graphics, bounds, foreground, Color.FromArgb(28, 57, 67));
            }
        }
    }
}
