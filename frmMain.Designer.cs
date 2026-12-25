using System.Windows.Forms;

namespace VisionViewers
{
    partial class frmMain
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this._toggleFooter = new Button();
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.settingsButtonHost = new System.Windows.Forms.Panel();
            this.logoPlaceholder = new System.Windows.Forms.Label();
            this.companyLogo = new System.Windows.Forms.PictureBox();
            this.workspaceLayout = new System.Windows.Forms.TableLayoutPanel();
            this.cameraArea = new System.Windows.Forms.Panel();
            this.renderGrid = new System.Windows.Forms.TableLayoutPanel();
            this.noViewsLabel = new System.Windows.Forms.Label();
            this.stationPanel = new System.Windows.Forms.Panel();
            this.stationLayout = new System.Windows.Forms.TableLayoutPanel();
            this.verdictHeading = new System.Windows.Forms.Label();
            this.verdictSubheading = new System.Windows.Forms.Label();
            this.verdictScroll = new System.Windows.Forms.Panel();
            this.verdictList = new System.Windows.Forms.TableLayoutPanel();
            this.deviceLayout = new System.Windows.Forms.TableLayoutPanel();
            this.connectionTitle = new System.Windows.Forms.Label();
            this.plcStatusLabel = new System.Windows.Forms.Label();
            this.reconnectPlcButton = new System.Windows.Forms.Button();
            this.controllerStatusLabel = new System.Windows.Forms.Label();
            this.reconnectControllerButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.editVisionJobButton = new System.Windows.Forms.Button();
            this.historyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.historyFilters = new System.Windows.Forms.TableLayoutPanel();
            this.visionViewField = new System.Windows.Forms.Panel();
            this.solutionFieldLayout = new System.Windows.Forms.TableLayoutPanel();
            this.solutionFieldLabel = new System.Windows.Forms.Label();
            this.visionViewComboBox = new System.Windows.Forms.ComboBox();
            this.filterField = new System.Windows.Forms.Panel();
            this.filterFieldLayout = new System.Windows.Forms.TableLayoutPanel();
            this.filterFieldLabel = new System.Windows.Forms.Label();
            this.resultsFilterComboBox = new System.Windows.Forms.ComboBox();
            this.dateFilterPanel = new System.Windows.Forms.Panel();
            this.dateFilterPanelLayout = new System.Windows.Forms.TableLayoutPanel();
            this.dateFilterPanelLabel = new System.Windows.Forms.Label();
            this.resultsDatePicker = new System.Windows.Forms.DateTimePicker();
            this.exportButton = new System.Windows.Forms.Button();
            this.resultsGrid = new System.Windows.Forms.DataGridView();
            this.timeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.verdictColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.restoreGridButton = new System.Windows.Forms.Button();
            this.togglePanelButton = new System.Windows.Forms.Button();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.companyLogo)).BeginInit();
            this.workspaceLayout.SuspendLayout();
            this.cameraArea.SuspendLayout();
            this.stationPanel.SuspendLayout();
            this.stationLayout.SuspendLayout();
            this.verdictScroll.SuspendLayout();
            this.deviceLayout.SuspendLayout();
            this.historyLayout.SuspendLayout();
            this.historyFilters.SuspendLayout();
            this.visionViewField.SuspendLayout();
            this.solutionFieldLayout.SuspendLayout();
            this.filterField.SuspendLayout();
            this.filterFieldLayout.SuspendLayout();
            this.dateFilterPanel.SuspendLayout();
            this.dateFilterPanelLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.resultsGrid)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 2;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 294F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.SetColumnSpan(this.headerPanel, 2);
            this.rootLayout.Controls.Add(this.workspaceLayout, 0, 1);
            this.rootLayout.Controls.Add(this.historyLayout, 0, 2);
            this.rootLayout.Controls.Add(this.stationPanel, 1, 1);
            this.rootLayout.SetRowSpan(this.stationPanel, 1);
            this.rootLayout.SetColumnSpan(this.historyLayout, 2);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Padding = new System.Windows.Forms.Padding(18, 0, 18, 10);
            this.rootLayout.RowCount = 4;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.rootLayout.Size = new System.Drawing.Size(1250, 780);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = VisionViewers.StudioTheme.Surface;
            this.headerPanel.Controls.Add(this.logoPlaceholder);
            this.headerPanel.Controls.Add(this.companyLogo);
            this.headerPanel.Controls.Add(this.settingsButtonHost);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(14, 12);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.headerPanel.Size = new System.Drawing.Size(1222, 56);
            this.headerPanel.TabIndex = 0;
            // 
            // logoPlaceholder
            // 
            this.logoPlaceholder.AutoEllipsis = true;
            this.logoPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logoPlaceholder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.logoPlaceholder.ForeColor = VisionViewers.StudioTheme.Text;
            this.logoPlaceholder.Location = new System.Drawing.Point(232, 4);
            this.logoPlaceholder.Margin = new System.Windows.Forms.Padding(0);
            this.logoPlaceholder.Name = "logoPlaceholder";
            this.logoPlaceholder.Size = new System.Drawing.Size(978, 48);
            this.logoPlaceholder.TabIndex = 0;
            this.logoPlaceholder.Text = "HANTEC";
            this.logoPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // companyLogo
            // 
            this.companyLogo.AccessibleName = "Logo công ty";
            this.companyLogo.Dock = System.Windows.Forms.DockStyle.Left;
            this.companyLogo.Location = new System.Drawing.Point(12, 4);
            this.companyLogo.Name = "companyLogo";
            this.companyLogo.Size = new System.Drawing.Size(220, 48);
            this.companyLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.companyLogo.TabIndex = 1;
            this.companyLogo.TabStop = false;
            this.companyLogo.Visible = false;
            // 
            // workspaceLayout
            // 
            this.workspaceLayout.ColumnCount = 1;
            this.workspaceLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.workspaceLayout.Controls.Add(this.cameraArea, 0, 0);
            this.workspaceLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workspaceLayout.Location = new System.Drawing.Point(14, 76);
            this.workspaceLayout.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.workspaceLayout.Name = "workspaceLayout";
            this.workspaceLayout.RowCount = 1;
            this.workspaceLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.workspaceLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 483F));
            this.workspaceLayout.Size = new System.Drawing.Size(1222, 483);
            this.workspaceLayout.TabIndex = 1;
            // 
            // cameraArea
            // 
            this.cameraArea.AutoScroll = true;
            this.cameraArea.BackColor = VisionViewers.StudioTheme.Viewport;
            this.cameraArea.Controls.Add(this.renderGrid);
            this.cameraArea.Controls.Add(this.noViewsLabel);
            this.cameraArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cameraArea.Location = new System.Drawing.Point(0, 0);
            this.cameraArea.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cameraArea.Name = "cameraArea";
            this.cameraArea.Size = new System.Drawing.Size(920, 483);
            this.cameraArea.TabIndex = 1;
            // 
            // renderGrid
            // 
            this.renderGrid.ColumnCount = 1;
            this.renderGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.renderGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.renderGrid.Location = new System.Drawing.Point(0, 0);
            this.renderGrid.Margin = new System.Windows.Forms.Padding(0);
            this.renderGrid.Name = "renderGrid";
            this.renderGrid.RowCount = 1;
            this.renderGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.renderGrid.Size = new System.Drawing.Size(920, 100);
            this.renderGrid.TabIndex = 0;
            this.renderGrid.Visible = false;
            // 
            // noViewsLabel
            // 
            this.noViewsLabel.AutoEllipsis = true;
            this.noViewsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.noViewsLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.noViewsLabel.ForeColor = VisionViewers.StudioTheme.Muted;
            this.noViewsLabel.Location = new System.Drawing.Point(0, 0);
            this.noViewsLabel.Margin = new System.Windows.Forms.Padding(0);
            this.noViewsLabel.Name = "noViewsLabel";
            this.noViewsLabel.Size = new System.Drawing.Size(920, 483);
            this.noViewsLabel.TabIndex = 1;
            this.noViewsLabel.Text = "Chưa có VisionView. Thêm VisionView trong Cài đặt.";
            this.noViewsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // stationPanel
            // 
            this.stationPanel.BackColor = VisionViewers.StudioTheme.Surface;
            this.stationPanel.Controls.Add(this.stationLayout);
            this.stationPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stationPanel.Location = new System.Drawing.Point(928, 0);
            this.stationPanel.Margin = new System.Windows.Forms.Padding(0);
            this.stationPanel.Name = "stationPanel";
            this.stationPanel.Padding = new System.Windows.Forms.Padding(10);
            this.stationPanel.Size = new System.Drawing.Size(294, 483);
            this.stationPanel.TabIndex = 2;
            // 
            // stationLayout
            // 
            this.stationLayout.ColumnCount = 1;
            this.stationLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stationLayout.Controls.Add(this.verdictHeading, 0, 0);
            this.stationLayout.Controls.Add(this.verdictSubheading, 0, 1);
            this.stationLayout.Controls.Add(this.verdictScroll, 0, 2);
            this.stationLayout.Controls.Add(this.deviceLayout, 0, 3);
            this.stationLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stationLayout.Location = new System.Drawing.Point(10, 10);
            this.stationLayout.Margin = new System.Windows.Forms.Padding(0);
            this.stationLayout.Name = "stationLayout";
            this.stationLayout.RowCount = 5;
            this.stationLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.stationLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.stationLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stationLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 93F));
            this.stationLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.stationLayout.Size = new System.Drawing.Size(274, 463);
            this.stationLayout.TabIndex = 0;
            // 
            // verdictHeading
            // 
            this.verdictHeading.AutoEllipsis = true;
            this.verdictHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.verdictHeading.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.verdictHeading.ForeColor = VisionViewers.StudioTheme.Text;
            this.verdictHeading.Location = new System.Drawing.Point(0, 0);
            this.verdictHeading.Margin = new System.Windows.Forms.Padding(0);
            this.verdictHeading.Name = "verdictHeading";
            this.verdictHeading.Size = new System.Drawing.Size(274, 24);
            this.verdictHeading.TabIndex = 0;
            this.verdictHeading.Text = "Kết quả theo trạm";
            this.verdictHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // verdictSubheading
            // 
            this.verdictSubheading.AutoEllipsis = true;
            this.verdictSubheading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.verdictSubheading.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.verdictSubheading.ForeColor = VisionViewers.StudioTheme.Muted;
            this.verdictSubheading.Location = new System.Drawing.Point(0, 24);
            this.verdictSubheading.Margin = new System.Windows.Forms.Padding(0);
            this.verdictSubheading.Name = "verdictSubheading";
            this.verdictSubheading.Size = new System.Drawing.Size(274, 21);
            this.verdictSubheading.TabIndex = 1;
            this.verdictSubheading.Text = "Kết quả lần chạy gần nhất";
            this.verdictSubheading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // verdictScroll
            // 
            this.verdictScroll.AutoScroll = true;
            this.verdictScroll.Controls.Add(this.verdictList);
            this.verdictScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.verdictScroll.Location = new System.Drawing.Point(0, 45);
            this.verdictScroll.Margin = new System.Windows.Forms.Padding(0);
            this.verdictScroll.Name = "verdictScroll";
            this.verdictScroll.Size = new System.Drawing.Size(274, 289);
            this.verdictScroll.TabIndex = 2;
            // 
            // verdictList
            // 
            this.verdictList.AutoSize = true;
            this.verdictList.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.verdictList.ColumnCount = 1;
            this.verdictList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.verdictList.Dock = System.Windows.Forms.DockStyle.Top;
            this.verdictList.Location = new System.Drawing.Point(0, 0);
            this.verdictList.Margin = new System.Windows.Forms.Padding(0);
            this.verdictList.Name = "verdictList";
            this.verdictList.RowCount = 1;
            this.verdictList.Size = new System.Drawing.Size(274, 0);
            this.verdictList.TabIndex = 0;
            // 
            // deviceLayout
            // 
            this.deviceLayout.ColumnCount = 2;
            this.deviceLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.deviceLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107F));
            this.deviceLayout.Controls.Add(this.connectionTitle, 0, 0);
            this.deviceLayout.Controls.Add(this.plcStatusLabel, 0, 1);
            this.deviceLayout.Controls.Add(this.reconnectPlcButton, 1, 1);
            this.deviceLayout.Controls.Add(this.controllerStatusLabel, 0, 2);
            this.deviceLayout.Controls.Add(this.reconnectControllerButton, 1, 2);
            this.deviceLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deviceLayout.Location = new System.Drawing.Point(0, 334);
            this.deviceLayout.Margin = new System.Windows.Forms.Padding(0);
            this.deviceLayout.Name = "deviceLayout";
            this.deviceLayout.RowCount = 3;
            this.deviceLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.deviceLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.deviceLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.deviceLayout.Size = new System.Drawing.Size(274, 93);
            this.deviceLayout.TabIndex = 3;
            // 
            // connectionTitle
            // 
            this.connectionTitle.AutoEllipsis = true;
            this.deviceLayout.SetColumnSpan(this.connectionTitle, 2);
            this.connectionTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.connectionTitle.ForeColor = VisionViewers.StudioTheme.Text;
            this.connectionTitle.Location = new System.Drawing.Point(0, 0);
            this.connectionTitle.Margin = new System.Windows.Forms.Padding(0);
            this.connectionTitle.Name = "connectionTitle";
            this.connectionTitle.Size = new System.Drawing.Size(274, 21);
            this.connectionTitle.TabIndex = 0;
            this.connectionTitle.Text = "Kết nối thiết bị";
            this.connectionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcStatusLabel
            // 
            this.plcStatusLabel.AutoEllipsis = true;
            this.plcStatusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.plcStatusLabel.ForeColor = VisionViewers.StudioTheme.Muted;
            this.plcStatusLabel.Location = new System.Drawing.Point(0, 21);
            this.plcStatusLabel.Margin = new System.Windows.Forms.Padding(0);
            this.plcStatusLabel.Name = "plcStatusLabel";
            this.plcStatusLabel.Size = new System.Drawing.Size(167, 36);
            this.plcStatusLabel.TabIndex = 1;
            this.plcStatusLabel.Text = "PLC · Chưa kiểm tra";
            this.plcStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // reconnectPlcButton
            // 
            this.reconnectPlcButton.AccessibleName = "Kết nối lại PLC";
            this.reconnectPlcButton.BackColor = VisionViewers.StudioTheme.Surface;
            this.reconnectPlcButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reconnectPlcButton.Enabled = false;
            this.reconnectPlcButton.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            this.reconnectPlcButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reconnectPlcButton.ForeColor = VisionViewers.StudioTheme.Text;
            this.reconnectPlcButton.Location = new System.Drawing.Point(169, 25);
            this.reconnectPlcButton.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.reconnectPlcButton.Name = "reconnectPlcButton";
            this.reconnectPlcButton.Size = new System.Drawing.Size(103, 28);
            this.reconnectPlcButton.TabIndex = 2;
            this.reconnectPlcButton.Text = "Kết nối lại";
            this.reconnectPlcButton.UseVisualStyleBackColor = false;
            // 
            // controllerStatusLabel
            // 
            this.controllerStatusLabel.AutoEllipsis = true;
            this.controllerStatusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.controllerStatusLabel.ForeColor = VisionViewers.StudioTheme.Muted;
            this.controllerStatusLabel.Location = new System.Drawing.Point(0, 57);
            this.controllerStatusLabel.Margin = new System.Windows.Forms.Padding(0);
            this.controllerStatusLabel.Name = "controllerStatusLabel";
            this.controllerStatusLabel.Size = new System.Drawing.Size(167, 36);
            this.controllerStatusLabel.TabIndex = 3;
            this.controllerStatusLabel.Text = "Controller đèn · Chưa kiểm tra";
            this.controllerStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // reconnectControllerButton
            // 
            this.reconnectControllerButton.AccessibleName = "Kết nối lại controller đèn";
            this.reconnectControllerButton.BackColor = VisionViewers.StudioTheme.Surface;
            this.reconnectControllerButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reconnectControllerButton.Enabled = false;
            this.reconnectControllerButton.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            this.reconnectControllerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reconnectControllerButton.ForeColor = VisionViewers.StudioTheme.Text;
            this.reconnectControllerButton.Location = new System.Drawing.Point(169, 61);
            this.reconnectControllerButton.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.reconnectControllerButton.Name = "reconnectControllerButton";
            this.reconnectControllerButton.Size = new System.Drawing.Size(103, 28);
            this.reconnectControllerButton.TabIndex = 4;
            this.reconnectControllerButton.Text = "Kết nối lại";
            this.reconnectControllerButton.UseVisualStyleBackColor = false;
            // 
            // settingsButtonHost
            //
            this.settingsButtonHost.Dock = System.Windows.Forms.DockStyle.Right;
            this.settingsButtonHost.Width = 404;
            this.settingsButtonHost.Controls.Add(this.tableLayoutPanel1);
            this.settingsButtonHost.Controls.Add(this.editVisionJobButton);
            this.settingsButtonHost.Controls.Add(this.settingsButton);
            this.settingsButtonHost.Name = "settingsButtonHost";
            //
            // settingsButton
            // 
            this.settingsButton.Dock = System.Windows.Forms.DockStyle.None;
            this.settingsButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.settingsButton.BackColor = VisionViewers.StudioTheme.Surface;
            this.settingsButton.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            this.settingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.settingsButton.ForeColor = VisionViewers.StudioTheme.Text;
            this.settingsButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.settingsButton.Location = new System.Drawing.Point(276, 9);
            this.settingsButton.Margin = System.Windows.Forms.Padding.Empty;
            this.settingsButton.Name = "settingsButton";
            this.settingsButton.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.settingsButton.Size = new System.Drawing.Size(100, 34);
            this.settingsButton.TabIndex = 4;
            this.settingsButton.Text = "Cài đặt";
            this.settingsButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.settingsButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.settingsButton.UseVisualStyleBackColor = false;
            //
            // editVisionJobButton
            //
            this.editVisionJobButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.editVisionJobButton.BackColor = VisionViewers.StudioTheme.Surface;
            this.editVisionJobButton.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            this.editVisionJobButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editVisionJobButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.editVisionJobButton.ForeColor = VisionViewers.StudioTheme.Text;
            this.editVisionJobButton.Location = new System.Drawing.Point(168, 9);
            this.editVisionJobButton.Margin = System.Windows.Forms.Padding.Empty;
            this.editVisionJobButton.Name = "editVisionJobButton";
            this.editVisionJobButton.Size = new System.Drawing.Size(100, 34);
            this.editVisionJobButton.TabIndex = 5;
            this.editVisionJobButton.Text = "Sửa job";
            this.editVisionJobButton.UseVisualStyleBackColor = false;
            // 
            // historyLayout
            // 
            this.historyLayout.BackColor = VisionViewers.StudioTheme.Surface;
            this.historyLayout.ColumnCount = 1;
            this.historyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.historyLayout.Controls.Add(this.historyFilters, 0, 0);
            this.historyLayout.Controls.Add(this.resultsGrid, 0, 1);
            this.historyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.historyLayout.Location = new System.Drawing.Point(14, 567);
            this.historyLayout.Margin = new System.Windows.Forms.Padding(0);
            this.historyLayout.Name = "historyLayout";
            this.historyLayout.Padding = new System.Windows.Forms.Padding(10, 6, 10, 8);
            this.historyLayout.RowCount = 2;
            this.historyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.historyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.historyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.historyLayout.Size = new System.Drawing.Size(1222, 201);
            this.historyLayout.TabIndex = 2;
            // 
            // historyFilters
            // 
            this.historyFilters.ColumnCount = 6;
            this.historyFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.historyFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.historyFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.historyFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.historyFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.historyFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 123F));
            this.historyFilters.Controls.Add(this.visionViewField, 0, 0);
            this.historyFilters.Controls.Add(this.filterField, 1, 0);
            this.historyFilters.Controls.Add(this.dateFilterPanel, 2, 0);
            this.historyFilters.Controls.Add(this.exportButton, 5, 0);
            this.historyFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.historyFilters.Location = new System.Drawing.Point(10, 6);
            this.historyFilters.Margin = new System.Windows.Forms.Padding(0);
            this.historyFilters.Name = "historyFilters";
            this.historyFilters.RowCount = 1;
            this.historyFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.historyFilters.Size = new System.Drawing.Size(1202, 56);
            this.historyFilters.TabIndex = 1;
            // 
            // visionViewField
            // 
            this.visionViewField.Controls.Add(this.solutionFieldLayout);
            this.visionViewField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visionViewField.Location = new System.Drawing.Point(0, 0);
            this.visionViewField.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.visionViewField.Name = "visionViewField";
            this.visionViewField.Size = new System.Drawing.Size(232, 56);
            this.visionViewField.TabIndex = 0;
            // 
            // solutionFieldLayout
            // 
            this.solutionFieldLayout.ColumnCount = 1;
            this.solutionFieldLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionFieldLayout.Controls.Add(this.solutionFieldLabel, 0, 0);
            this.solutionFieldLayout.Controls.Add(this.visionViewComboBox, 0, 1);
            this.solutionFieldLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionFieldLayout.Location = new System.Drawing.Point(0, 0);
            this.solutionFieldLayout.Margin = new System.Windows.Forms.Padding(0);
            this.solutionFieldLayout.Name = "solutionFieldLayout";
            this.solutionFieldLayout.RowCount = 2;
            this.solutionFieldLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
            this.solutionFieldLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionFieldLayout.Size = new System.Drawing.Size(232, 56);
            this.solutionFieldLayout.TabIndex = 0;
            // 
            // solutionFieldLabel
            // 
            this.solutionFieldLabel.AutoEllipsis = true;
            this.solutionFieldLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionFieldLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.solutionFieldLabel.ForeColor = VisionViewers.StudioTheme.Muted;
            this.solutionFieldLabel.Location = new System.Drawing.Point(0, 0);
            this.solutionFieldLabel.Margin = new System.Windows.Forms.Padding(0);
            this.solutionFieldLabel.Name = "solutionFieldLabel";
            this.solutionFieldLabel.Size = new System.Drawing.Size(232, 19);
            this.solutionFieldLabel.TabIndex = 0;
            this.solutionFieldLabel.Text = "VisionView";
            this.solutionFieldLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visionViewComboBox
            // 
            this.visionViewComboBox.AccessibleName = "VisionView";
            this.visionViewComboBox.BackColor = VisionViewers.StudioTheme.Surface;
            this.visionViewComboBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.visionViewComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.visionViewComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.visionViewComboBox.ForeColor = VisionViewers.StudioTheme.Text;
            this.visionViewComboBox.Location = new System.Drawing.Point(0, 19);
            this.visionViewComboBox.Margin = new System.Windows.Forms.Padding(0);
            this.visionViewComboBox.Name = "visionViewComboBox";
            this.visionViewComboBox.Size = new System.Drawing.Size(232, 25);
            this.visionViewComboBox.TabIndex = 1;
            // 
            // filterField
            // 
            this.filterField.Controls.Add(this.filterFieldLayout);
            this.filterField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterField.Location = new System.Drawing.Point(240, 0);
            this.filterField.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.filterField.Name = "filterField";
            this.filterField.Size = new System.Drawing.Size(137, 56);
            this.filterField.TabIndex = 1;
            // 
            // filterFieldLayout
            // 
            this.filterFieldLayout.ColumnCount = 1;
            this.filterFieldLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterFieldLayout.Controls.Add(this.filterFieldLabel, 0, 0);
            this.filterFieldLayout.Controls.Add(this.resultsFilterComboBox, 0, 1);
            this.filterFieldLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterFieldLayout.Location = new System.Drawing.Point(0, 0);
            this.filterFieldLayout.Margin = new System.Windows.Forms.Padding(0);
            this.filterFieldLayout.Name = "filterFieldLayout";
            this.filterFieldLayout.RowCount = 2;
            this.filterFieldLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
            this.filterFieldLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterFieldLayout.Size = new System.Drawing.Size(137, 56);
            this.filterFieldLayout.TabIndex = 0;
            // 
            // filterFieldLabel
            // 
            this.filterFieldLabel.AutoEllipsis = true;
            this.filterFieldLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterFieldLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.filterFieldLabel.ForeColor = VisionViewers.StudioTheme.Muted;
            this.filterFieldLabel.Location = new System.Drawing.Point(0, 0);
            this.filterFieldLabel.Margin = new System.Windows.Forms.Padding(0);
            this.filterFieldLabel.Name = "filterFieldLabel";
            this.filterFieldLabel.Size = new System.Drawing.Size(137, 19);
            this.filterFieldLabel.TabIndex = 0;
            this.filterFieldLabel.Text = "Kiểu lọc";
            this.filterFieldLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // resultsFilterComboBox
            // 
            this.resultsFilterComboBox.AccessibleName = "Kiểu lọc";
            this.resultsFilterComboBox.BackColor = VisionViewers.StudioTheme.Surface;
            this.resultsFilterComboBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.resultsFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.resultsFilterComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.resultsFilterComboBox.ForeColor = VisionViewers.StudioTheme.Text;
            this.resultsFilterComboBox.Items.AddRange(new object[] {
            "Mới nhất",
            "Theo ngày"});
            this.resultsFilterComboBox.Location = new System.Drawing.Point(0, 19);
            this.resultsFilterComboBox.Margin = new System.Windows.Forms.Padding(0);
            this.resultsFilterComboBox.Name = "resultsFilterComboBox";
            this.resultsFilterComboBox.Size = new System.Drawing.Size(137, 25);
            this.resultsFilterComboBox.TabIndex = 1;
            // 
            // dateFilterPanel
            // 
            this.dateFilterPanel.Controls.Add(this.dateFilterPanelLayout);
            this.dateFilterPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dateFilterPanel.Location = new System.Drawing.Point(385, 0);
            this.dateFilterPanel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.dateFilterPanel.Name = "dateFilterPanel";
            this.dateFilterPanel.Size = new System.Drawing.Size(152, 56);
            this.dateFilterPanel.TabIndex = 2;
            this.dateFilterPanel.Visible = false;
            // 
            // dateFilterPanelLayout
            // 
            this.dateFilterPanelLayout.ColumnCount = 1;
            this.dateFilterPanelLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dateFilterPanelLayout.Controls.Add(this.dateFilterPanelLabel, 0, 0);
            this.dateFilterPanelLayout.Controls.Add(this.resultsDatePicker, 0, 1);
            this.dateFilterPanelLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dateFilterPanelLayout.Location = new System.Drawing.Point(0, 0);
            this.dateFilterPanelLayout.Margin = new System.Windows.Forms.Padding(0);
            this.dateFilterPanelLayout.Name = "dateFilterPanelLayout";
            this.dateFilterPanelLayout.RowCount = 2;
            this.dateFilterPanelLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
            this.dateFilterPanelLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dateFilterPanelLayout.Size = new System.Drawing.Size(152, 56);
            this.dateFilterPanelLayout.TabIndex = 0;
            // 
            // dateFilterPanelLabel
            // 
            this.dateFilterPanelLabel.AutoEllipsis = true;
            this.dateFilterPanelLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dateFilterPanelLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dateFilterPanelLabel.ForeColor = VisionViewers.StudioTheme.Muted;
            this.dateFilterPanelLabel.Location = new System.Drawing.Point(0, 0);
            this.dateFilterPanelLabel.Margin = new System.Windows.Forms.Padding(0);
            this.dateFilterPanelLabel.Name = "dateFilterPanelLabel";
            this.dateFilterPanelLabel.Size = new System.Drawing.Size(152, 19);
            this.dateFilterPanelLabel.TabIndex = 0;
            this.dateFilterPanelLabel.Text = "Ngày kiểm tra";
            this.dateFilterPanelLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // resultsDatePicker
            // 
            this.resultsDatePicker.AccessibleName = "Ngày kiểm tra";
            this.resultsDatePicker.CustomFormat = "dd/MM/yyyy";
            this.resultsDatePicker.Dock = System.Windows.Forms.DockStyle.Top;
            this.resultsDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.resultsDatePicker.Location = new System.Drawing.Point(0, 19);
            this.resultsDatePicker.Margin = new System.Windows.Forms.Padding(0);
            this.resultsDatePicker.Name = "resultsDatePicker";
            this.resultsDatePicker.Size = new System.Drawing.Size(152, 25);
            this.resultsDatePicker.TabIndex = 1;
            // 
            // exportButton
            // 
            this.exportButton.BackColor = VisionViewers.StudioTheme.Action;
            this.exportButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exportButton.Enabled = false;
            this.exportButton.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Action;
            this.exportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exportButton.ForeColor = VisionViewers.StudioTheme.Background;
            this.exportButton.Location = new System.Drawing.Point(1081, 20);
            this.exportButton.Margin = new System.Windows.Forms.Padding(2, 20, 0, 7);
            this.exportButton.Name = "exportButton";
            this.exportButton.Size = new System.Drawing.Size(121, 29);
            this.exportButton.TabIndex = 3;
            this.exportButton.Text = "Xuất Excel";
            this.exportButton.UseVisualStyleBackColor = false;
            // 
            // resultsGrid
            // 
            this.resultsGrid.AccessibleName = "Lịch sử kết quả";
            this.resultsGrid.AllowUserToAddRows = false;
            this.resultsGrid.AllowUserToDeleteRows = false;
            this.resultsGrid.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = VisionViewers.StudioTheme.Surface;
            this.resultsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.resultsGrid.BackgroundColor = VisionViewers.StudioTheme.Surface;
            this.resultsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.resultsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.BackColor = VisionViewers.StudioTheme.Raised;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle5.ForeColor = VisionViewers.StudioTheme.Text;
            this.resultsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.resultsGrid.ColumnHeadersHeight = 28;
            this.resultsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.resultsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.timeColumn,
            this.verdictColumn,
            this.valueColumn});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = VisionViewers.StudioTheme.Surface;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = VisionViewers.StudioTheme.Text;
            dataGridViewCellStyle6.SelectionBackColor = VisionViewers.StudioTheme.Border;
            dataGridViewCellStyle6.SelectionForeColor = VisionViewers.StudioTheme.Text;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.resultsGrid.DefaultCellStyle = dataGridViewCellStyle6;
            this.resultsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultsGrid.EnableHeadersVisualStyles = false;
            this.resultsGrid.GridColor = VisionViewers.StudioTheme.Border;
            this.resultsGrid.Location = new System.Drawing.Point(10, 62);
            this.resultsGrid.Margin = new System.Windows.Forms.Padding(0);
            this.resultsGrid.MultiSelect = false;
            this.resultsGrid.Name = "resultsGrid";
            this.resultsGrid.ReadOnly = true;
            this.resultsGrid.RowHeadersVisible = false;
            this.resultsGrid.RowTemplate.Height = 25;
            this.resultsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.resultsGrid.Size = new System.Drawing.Size(1202, 131);
            this.resultsGrid.TabIndex = 2;
            // 
            // timeColumn
            // 
            this.timeColumn.HeaderText = "Thời gian";
            this.timeColumn.Name = "timeColumn";
            this.timeColumn.ReadOnly = true;
            this.timeColumn.Width = 185;
            // 
            // verdictColumn
            // 
            this.verdictColumn.HeaderText = "Kết quả";
            this.verdictColumn.Name = "verdictColumn";
            this.verdictColumn.ReadOnly = true;
            this.verdictColumn.Width = 112;
            // 
            // valueColumn
            // 
            this.valueColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.valueColumn.HeaderText = "Giá trị";
            this.valueColumn.Name = "valueColumn";
            this.valueColumn.ReadOnly = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.Controls.Add(this.togglePanelButton, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this._toggleFooter, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.restoreGridButton, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.None;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 5);
            this.tableLayoutPanel1.Margin = System.Windows.Forms.Padding.Empty;
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(120, 42);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // restoreGridButton
            // 
            this.restoreGridButton.BackColor = VisionViewers.StudioTheme.Surface;
            this.restoreGridButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.restoreGridButton.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            this.restoreGridButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.restoreGridButton.ForeColor = VisionViewers.StudioTheme.Text;
            this.restoreGridButton.Location = new System.Drawing.Point(2, 4);
            this.restoreGridButton.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.restoreGridButton.Name = "restoreGridButton";
            this.restoreGridButton.Size = new System.Drawing.Size(96, 40);
            this.restoreGridButton.TabIndex = 4;
            this.restoreGridButton.Text = "Về lưới";
            this.restoreGridButton.UseVisualStyleBackColor = false;
            this.restoreGridButton.Visible = false;
            // 
            // togglePanelButton
            // 
            this.togglePanelButton.BackColor = VisionViewers.StudioTheme.Surface;
            this.togglePanelButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togglePanelButton.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            this.togglePanelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.togglePanelButton.ForeColor = VisionViewers.StudioTheme.Text;
            this.togglePanelButton.Location = new System.Drawing.Point(102, 4);
            this.togglePanelButton.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.togglePanelButton.Name = "togglePanelButton";
            this.togglePanelButton.Size = new System.Drawing.Size(96, 40);
            this.togglePanelButton.TabIndex = 5;
            this.togglePanelButton.Text = "Ẩn thông số";
            this.togglePanelButton.UseVisualStyleBackColor = false;
            //
            //btnToggleFooter
            //
            this._toggleFooter.Text = "Ẩn lịch sử";
            this._toggleFooter.Dock = DockStyle.Fill;
            this._toggleFooter.FlatStyle = FlatStyle.Flat;
            this._toggleFooter.ForeColor = VisionViewers.StudioTheme.Text;
            this._toggleFooter.BackColor = VisionViewers.StudioTheme.Surface;
            this._toggleFooter.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = VisionViewers.StudioTheme.Background;
            this.ClientSize = new System.Drawing.Size(1250, 780);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = VisionViewers.StudioTheme.Text;
            this.MinimumSize = new System.Drawing.Size(1010, 665);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HANTEC";
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.companyLogo)).EndInit();
            this.workspaceLayout.ResumeLayout(false);
            this.cameraArea.ResumeLayout(false);
            this.stationPanel.ResumeLayout(false);
            this.stationLayout.ResumeLayout(false);
            this.verdictScroll.ResumeLayout(false);
            this.verdictScroll.PerformLayout();
            this.deviceLayout.ResumeLayout(false);
            this.historyLayout.ResumeLayout(false);
            this.historyFilters.ResumeLayout(false);
            this.visionViewField.ResumeLayout(false);
            this.solutionFieldLayout.ResumeLayout(false);
            this.filterField.ResumeLayout(false);
            this.filterFieldLayout.ResumeLayout(false);
            this.dateFilterPanel.ResumeLayout(false);
            this.dateFilterPanelLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.resultsGrid)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Button _toggleFooter;
        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Panel settingsButtonHost;
        private System.Windows.Forms.Label logoPlaceholder;
        private System.Windows.Forms.PictureBox companyLogo;
        private System.Windows.Forms.TableLayoutPanel historyLayout;
        private System.Windows.Forms.TableLayoutPanel historyFilters;
        private System.Windows.Forms.ComboBox visionViewComboBox;
        private System.Windows.Forms.ComboBox resultsFilterComboBox;
        private System.Windows.Forms.DateTimePicker resultsDatePicker;
        private System.Windows.Forms.Panel visionViewField;
        private System.Windows.Forms.TableLayoutPanel solutionFieldLayout;
        private System.Windows.Forms.Label solutionFieldLabel;
        private System.Windows.Forms.Panel filterField;
        private System.Windows.Forms.TableLayoutPanel filterFieldLayout;
        private System.Windows.Forms.Label filterFieldLabel;
        private System.Windows.Forms.Panel dateFilterPanel;
        private System.Windows.Forms.TableLayoutPanel dateFilterPanelLayout;
        private System.Windows.Forms.Label dateFilterPanelLabel;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.DataGridView resultsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn timeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn verdictColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valueColumn;
        private System.Windows.Forms.TableLayoutPanel workspaceLayout;
        private System.Windows.Forms.Panel cameraArea;
        private System.Windows.Forms.TableLayoutPanel renderGrid;
        private System.Windows.Forms.Label noViewsLabel;
        private System.Windows.Forms.Panel stationPanel;
        private System.Windows.Forms.TableLayoutPanel stationLayout;
        private System.Windows.Forms.Label verdictHeading;
        private System.Windows.Forms.Label verdictSubheading;
        private System.Windows.Forms.Panel verdictScroll;
        private System.Windows.Forms.TableLayoutPanel verdictList;
        private System.Windows.Forms.TableLayoutPanel deviceLayout;
        private System.Windows.Forms.Label connectionTitle;
        private System.Windows.Forms.Label plcStatusLabel;
        private System.Windows.Forms.Button reconnectPlcButton;
        private System.Windows.Forms.Label controllerStatusLabel;
        private System.Windows.Forms.Button reconnectControllerButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.Button editVisionJobButton;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button togglePanelButton;
        private System.Windows.Forms.Button restoreGridButton;
    }
}


