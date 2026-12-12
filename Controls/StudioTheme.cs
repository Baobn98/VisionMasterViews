using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace VisionViewers
{
    internal static class StudioTheme
    {
        internal static readonly Color Background = Color.FromArgb(16, 18, 21);
        internal static readonly Color Surface = Color.FromArgb(27, 30, 35);
        internal static readonly Color Raised = Color.FromArgb(34, 38, 44);
        internal static readonly Color Input = Color.FromArgb(41, 46, 54);
        internal static readonly Color Viewport = Color.FromArgb(13, 17, 22);
        internal static readonly Color Border = Color.FromArgb(52, 57, 65);
        internal static readonly Color Text = Color.FromArgb(232, 235, 239);
        internal static readonly Color Muted = Color.FromArgb(161, 168, 180);
        internal static readonly Color Accent = Color.FromArgb(115, 147, 245);
        internal static readonly Color Action = Color.FromArgb(62, 99, 207);
        internal static readonly Color ActionHover = Color.FromArgb(76, 115, 225);
        internal static readonly Color ActionPressed = Color.FromArgb(48, 80, 176);
        internal static readonly Color Selection = Color.FromArgb(38, 52, 80);
        internal static readonly Color Success = Color.FromArgb(119, 214, 166);
        internal static readonly Color SuccessBackground = Color.FromArgb(33, 60, 48);
        internal static readonly Color Danger = Color.FromArgb(242, 148, 142);
        internal static readonly Color DangerBackground = Color.FromArgb(66, 41, 44);

        internal static void Button(Button button, bool primary = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.BackColor = primary ? Action : Surface;
            button.ForeColor = Text;
            button.FlatAppearance.BorderColor = primary ? Action : Border;
            button.FlatAppearance.MouseOverBackColor = primary ? ActionHover : Raised;
            button.FlatAppearance.MouseDownBackColor = primary ? ActionPressed : Selection;
        }

        internal static void Grid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Raised;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Raised;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Text;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = Selection;
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Surface;
            grid.RowTemplate.Height = 31;
            grid.ColumnHeadersHeight = 32;
        }

        // Optional OS chrome styling; older Windows versions keep their native title bar.
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
        internal static void TitleBar(Form form)
        {
            if (Environment.OSVersion.Platform != PlatformID.Win32NT) return;
            try
            {
                int enabled = 1;
                if (DwmSetWindowAttribute(form.Handle, 20, ref enabled, sizeof(int)) != 0)
                    DwmSetWindowAttribute(form.Handle, 19, ref enabled, sizeof(int));
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }
    }
}
