using System.Drawing;
using System.Windows.Forms;

namespace VisionViewers
{
    public sealed partial class FormSetting
    {
        private void ApplyStudioAppearance()
        {
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(1280, 820);
            MinimumSize = new Size(1100, 760);
            solutionListGroupTitle.AutoEllipsis = true;
            solutionListGroupTitle.TextAlign = ContentAlignment.MiddleLeft;
            settingsTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            settingsSubtitle.ForeColor = StudioTheme.Muted;
            visionViewResetTrigger.Paint += PaintResetTriggerText;
            CreateSettingsNavigation();
            StyleSettingsControls(this);
            HandleCreated += (sender, e) => StudioTheme.TitleBar(this);
        }

        private void PaintResetTriggerText(object sender, PaintEventArgs e)
        {
            var checkbox = (CheckBox)sender;
            if (checkbox.Enabled) return;

            var glyphSize = CheckBoxRenderer.GetGlyphSize(e.Graphics,
                System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedDisabled);
            var textBounds = checkbox.ClientRectangle;
            textBounds.X += glyphSize.Width + 3;
            textBounds.Width = System.Math.Max(0, textBounds.Width - glyphSize.Width - 3);
            TextRenderer.DrawText(e.Graphics, checkbox.Text, checkbox.Font, textBounds,
                checkbox.ForeColor, checkbox.BackColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
        private void CreateSettingsNavigation()
        {
            var shell = new Panel { Dock = DockStyle.Fill, Margin = settingsTabs.Margin, BackColor = StudioTheme.Background };
            var navigation = new FlowLayoutPanel
            {
                Dock = DockStyle.Left, Width = 64, Padding = new Padding(8, 10, 8, 0),
                FlowDirection = FlowDirection.TopDown, WrapContents = false,
                AutoScroll = true, BackColor = StudioTheme.Surface
            };
            var content = new Panel { Dock = DockStyle.Fill, BackColor = StudioTheme.Background };
            settingsLayout.Controls.Remove(settingsTabs);
            settingsLayout.Controls.Add(shell, 0, 1);
            shell.Controls.Add(content);
            shell.Controls.Add(navigation);
            content.Controls.Add(settingsTabs);
            settingsTabs.Dock = DockStyle.None;
            settingsTabs.ItemSize = new Size(1, 1);
            settingsTabs.SizeMode = TabSizeMode.Fixed;
            settingsTabs.Appearance = TabAppearance.FlatButtons;
            settingsTabs.DrawMode = TabDrawMode.Normal;
            System.Action layout = () =>
            {
                // Keep native page selection while clipping native tab chrome behind the sidebar.
                int header = settingsTabs.DisplayRectangle.Top;
                settingsTabs.SetBounds(-4, -header, content.ClientSize.Width + 8, content.ClientSize.Height + header + 4);
            };
            System.Action rebuild = () =>
            {
                foreach (Control control in System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Cast<Control>(navigation.Controls))) control.Dispose();
                foreach (TabPage page in settingsTabs.TabPages)
                {
                    var button = new Button
                    {
                        Text = page.Text, Width = 44, Height = 42, Tag = page,
                        TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), Margin = new Padding(0, 0, 0, 4)
                    };
                    StudioTheme.Button(button);
                    string icon = page == visionViewPage ? "scan-line" : page == plcPage ? "network"
                        : page == controllerPage ? "lightbulb" : page == toolResultPage ? "list-checks" : "sliders-horizontal";
                    StudioIcons.Set(button, icon);
                    button.Width = 44;
                    button.ImageAlign = ContentAlignment.MiddleCenter;
                    button.Padding = Padding.Empty;
                    button.BackColor = settingsTabs.SelectedTab == page ? StudioTheme.Selection : StudioTheme.Surface;
                    button.ForeColor = settingsTabs.SelectedTab == page ? StudioTheme.Accent : StudioTheme.Text;
                    button.Click += (sender, e) => settingsTabs.SelectedTab = page;
                    navigation.Controls.Add(button);
                }
                layout();
            };
            settingsTabs.SelectedIndexChanged += (sender, e) =>
            {
                foreach (Control control in navigation.Controls)
                {
                    bool selected = control.Tag == settingsTabs.SelectedTab;
                    control.BackColor = selected ? StudioTheme.Selection : StudioTheme.Surface;
                    control.ForeColor = selected ? StudioTheme.Accent : StudioTheme.Text;
                }
            };
            settingsTabs.ControlAdded += (sender, e) =>
            {
                e.Control.TextChanged += (source, args) => rebuild();
                rebuild();
            };
            settingsTabs.ControlRemoved += (sender, e) => rebuild();
            content.SizeChanged += (sender, e) => layout();
            Shown += (sender, e) => rebuild();
            rebuild();
        }

        private void StyleSettingsControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                var layout = child as TableLayoutPanel;
                if (layout != null && layout.ColumnCount == 1 && layout.ColumnStyles.Count == 0)
                    layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                var button = child as Button;
                if (button != null)
                {
                    bool primary = button.BackColor == StudioTheme.Action;
                    bool danger = button.ForeColor == StudioTheme.Danger;
                    button.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                    if (button.Tag is TabPage) continue;
                    StudioTheme.Button(button, primary);
                    if (danger) button.ForeColor = StudioTheme.Danger;
                    if (button == saveButton) StudioIcons.Set(button, "save");
                    else if (button == closeButton) StudioIcons.Set(button, "x");
                    else if (button == plcTestButton || button == controllerTestButton) StudioIcons.Set(button, "plug-zap", 14);
                    else if (danger) StudioIcons.Set(button, "trash-2", 14);
                    else if (button == addVisionViewButton || button == addToolButton || button == addRegisterButton || button == addColumnButton)
                        StudioIcons.Set(button, "plus", 14);
                    else if (button == editLightMappingButton) StudioIcons.Set(button, "plus", 14);
                }
                var grid = child as DataGridView;
                if (grid != null) StudioTheme.Grid(grid);
                StyleSettingsControls(child);
            }
        }
    }
}
