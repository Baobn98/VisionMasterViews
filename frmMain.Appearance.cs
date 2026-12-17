using System.Drawing;
using System.Windows.Forms;

namespace VisionViewers
{
    public partial class frmMain
    {
        private static void MakeIconOnly(Button button, string icon, string tooltip, int size = 16)
        {
            StudioIcons.Set(button, icon, size);
            button.Text = string.Empty;
            button.ImageAlign = ContentAlignment.MiddleCenter;
            button.TextImageRelation = TextImageRelation.Overlay;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(2, 4, 2, 4);
            button.AccessibleName = tooltip;
        }

        private Label _historyTitle;

        private static Image LoadCompanyLogo()
        {
            const string resourceName = "VisionViewers.Brand.hantec_logo.png";
            using (var stream = typeof(frmMain).Assembly.GetManifestResourceStream(resourceName))
                return stream == null ? null : new Bitmap(stream);
        }

        private void ApplyStudioAppearance()
        {
            SuspendLayout();
            rootLayout.SuspendLayout();
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(1366, 900);
            MinimumSize = new Size(1100, 760);
            companyLogo.Image = LoadCompanyLogo();
            companyLogo.BackColor = Color.White;
            companyLogo.SizeMode = PictureBoxSizeMode.Zoom;
            companyLogo.Width = 220;
            companyLogo.Visible = companyLogo.Image != null;
            logoPlaceholder.Text = companyLogo.Visible ? string.Empty : "HANTEC";
            logoPlaceholder.Visible = !companyLogo.Visible;
            logoPlaceholder.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            workspaceLayout.Margin = new Padding(0, 0, 12, 12);
            cameraArea.Margin = Padding.Empty;
            cameraArea.BackColor = Background;
            renderGrid.BackColor = Background;
            stationPanel.Margin = new Padding(0, 0, 0, 12);
            stationPanel.Padding = new Padding(14);
            stationLayout.RowStyles[0].Height = 25;
            stationLayout.RowStyles[1].Height = 24;
            stationLayout.RowStyles[3].Height = 112;
            stationLayout.RowStyles[4].Height = 0;
            deviceLayout.ColumnStyles[1].Width = 44;
            verdictScroll.BackColor = Surface;
            verdictList.BackColor = Surface;
            historyLayout.Padding = new Padding(12, 6, 12, 8);
            historyLayout.RowCount = 3;
            historyLayout.RowStyles.Clear();
            historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            historyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            historyLayout.SetCellPosition(historyFilters, new TableLayoutPanelCellPosition(0, 1));
            historyLayout.SetCellPosition(resultsGrid, new TableLayoutPanelCellPosition(0, 2));
            _historyTitle = TextLabel("Lịch sử kết quả", 10, true);
            historyLayout.Controls.Add(_historyTitle, 0, 0);
            historyFilters.ColumnStyles[0].Width = 230;
            historyFilters.ColumnStyles[1].Width = 125;
            historyFilters.ColumnStyles[2].Width = 145;
            historyFilters.ColumnStyles[4].Width = 130;
            historyFilters.ColumnStyles[5].Width = 44;
            _historyRowCount.BackColor = StudioTheme.Input;
            foreach (var button in new[] { settingsButton, restoreGridButton, togglePanelButton, _toggleFooter,
                reconnectPlcButton, reconnectControllerButton })
                StudioTheme.Button(button);
            StudioTheme.Button(exportButton, true);
            StudioIcons.Set(settingsButton, "settings-2", keepText: true);
            settingsButtonHost.Width = 268;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Clear();
            for (int i = 0; i < 4; i++) tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.Width = 160;
            _showHiddenViewsButton = new Button { Name = "showHiddenViewsButton" };
            StudioTheme.Button(_showHiddenViewsButton);
            MakeIconOnly(_showHiddenViewsButton, "layout-grid", "Show hidden VisionViews");
            tableLayoutPanel1.Controls.Add(_showHiddenViewsButton, 3, 0);
            MakeIconOnly(restoreGridButton, "layout-grid", "Restore camera grid");
            MakeIconOnly(togglePanelButton, "panel-right", "Show or hide station panel");
            MakeIconOnly(_toggleFooter, "panel-bottom", "Show or hide result history");
            MakeIconOnly(reconnectPlcButton, "refresh-cw", "Reconnect PLC", 14);
            MakeIconOnly(reconnectControllerButton, "refresh-cw", "Reconnect light controller", 14);
            MakeIconOnly(exportButton, "download", "Export Excel");
            exportButton.Dock = DockStyle.None;
            exportButton.Anchor = AnchorStyles.Right;
            exportButton.Size = new Size(36, 32);
            var brand = new Label
            {
                Dock = DockStyle.Left, Width = 42, Margin = Padding.Empty,
                BackColor = StudioTheme.Action, ForeColor = StudioTheme.Text
            };
            StudioIcons.Set(brand, "scan-line", 26);
            headerPanel.Controls.Add(brand);
            headerPanel.Controls.SetChildIndex(brand, headerPanel.Controls.Count - 1);
            logoPlaceholder.Padding = new Padding(12, 0, 0, 0);
            StudioTheme.Grid(resultsGrid);
            resultsGrid.CellFormatting += (sender, e) =>
            {
                if (e.Value == null || resultsGrid.Columns[e.ColumnIndex].Name != "IsOk") return;
                string verdict = e.Value.ToString();
                e.CellStyle.ForeColor = verdict == "OK" ? StudioTheme.Success : StudioTheme.Danger;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            };
            var status = TextLabel(Localize("HANTEC  /  Machine vision workspace", "HANTEC", "HANTEC"), 8, false, Muted);
            status.Padding = new Padding(4, 0, 0, 0);
            rootLayout.Controls.Add(status, 0, 3);
            rootLayout.SetColumnSpan(status, 2);
            HandleCreated += (sender, e) => StudioTheme.TitleBar(this);
            rootLayout.ResumeLayout(true);
            ResumeLayout(true);
        }
    }
}
