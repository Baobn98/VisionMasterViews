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
            if (TabCount == 0 || ItemSize.Height <= 1 || Alignment == TabAlignment.Left || Alignment == TabAlignment.Right) return;
            int width = System.Math.Max(92, (ClientSize.Width - 12 * TabCount - 4) / TabCount);
            if (ItemSize.Width != width) ItemSize = new Size(width, ItemSize.Height);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            base.OnDrawItem(e);
            if (e.Index < 0 || e.Index >= TabCount) return;

            bool selected = e.Index == SelectedIndex;
            var bounds = e.Bounds;
            var accent = VisionViewers.StudioTheme.Accent;
            var foreground = selected ? Color.WhiteSmoke : VisionViewers.StudioTheme.Muted;
            using (var background = new SolidBrush(selected ? VisionViewers.StudioTheme.Selection : VisionViewers.StudioTheme.Surface))
                e.Graphics.FillRectangle(background, bounds);
            if (selected)
                using (var marker = new SolidBrush(accent))
                    e.Graphics.FillRectangle(marker, bounds.Left, bounds.Top + 3, 3, bounds.Height - 6);

            TextRenderer.DrawText(e.Graphics, TabPages[e.Index].Text, Font, bounds, foreground,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (Focused && ShowFocusCues && selected)
            {
                bounds.Inflate(-3, -4);
                ControlPaint.DrawFocusRectangle(e.Graphics, bounds, foreground, VisionViewers.StudioTheme.Selection);
            }
        }
    }
}
