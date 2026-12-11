using System.Drawing;
using System.Windows.Forms;

namespace VisionViewers
{
    partial class FormSetting
    {
        private Label plcMultiplierLabel;
        private NumericUpDown plcMultiplierEditor;
        private Label plcMultiplierHint;

        private void InitializePlcMultiplierControls(FlowLayoutPanel layout)
        {
            plcMultiplierLabel = new Label { AutoSize = true, Margin = new Padding(3, 16, 3, 3) };
            plcMultiplierEditor = new NumericUpDown
            {
                Name = "plcResultMultiplier", Width = 230, Minimum = -1000000000m, Maximum = 1000000000m,
                DecimalPlaces = 4, Value = 100, ThousandsSeparator = true,
                BackColor = Color.FromArgb(18, 26, 38), ForeColor = Color.WhiteSmoke
            };
            plcMultiplierHint = new Label { AutoSize = true, ForeColor = Color.FromArgb(160, 181, 202) };
            layout.Controls.AddRange(new Control[] { plcMultiplierLabel, plcMultiplierEditor, plcMultiplierHint });
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.settingsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.settingsHeading = new System.Windows.Forms.TableLayoutPanel();
            this.settingsTitle = new System.Windows.Forms.Label();
            this.settingsSubtitle = new System.Windows.Forms.Label();
            this.settingsTabs = new VisionViewers.SettingsTabControl();
            this.visionViewPage = new System.Windows.Forms.TabPage();
            this.solutionLayout = new System.Windows.Forms.TableLayoutPanel();
            this.solutionHeading = new System.Windows.Forms.TableLayoutPanel();
            this.solutionTitle = new System.Windows.Forms.Label();
            this.solutionSubtitle = new System.Windows.Forms.Label();
            this.solutionSplit = new System.Windows.Forms.TableLayoutPanel();
            this.solutionListGroup = new System.Windows.Forms.TableLayoutPanel();
            this.solutionListGroupTitle = new System.Windows.Forms.Label();
            this.solutionListLayout = new System.Windows.Forms.TableLayoutPanel();
            this.visionViewList = new System.Windows.Forms.ListBox();
            this.addVisionViewButton = new System.Windows.Forms.Button();
            this.visionViewDetails = new System.Windows.Forms.TableLayoutPanel();
            this.solutionDetailGroup = new System.Windows.Forms.TableLayoutPanel();
            this.solutionDetailGroupTitle = new System.Windows.Forms.Label();
            this.solutionDetailLayout = new System.Windows.Forms.TableLayoutPanel();
            this.solutionFields = new System.Windows.Forms.TableLayoutPanel();
            this.solutionNameField = new System.Windows.Forms.TableLayoutPanel();
            this.solutionNameLabel = new System.Windows.Forms.Label();
            this.visionViewName = new System.Windows.Forms.TextBox();
            this.visionViewFlowField = new System.Windows.Forms.TableLayoutPanel();
            this.visionViewFlowLabel = new System.Windows.Forms.Label();
            this.visionViewFlow = new System.Windows.Forms.ComboBox();
            this.solutionPlcField = new System.Windows.Forms.TableLayoutPanel();
            this.solutionPlcLabel = new System.Windows.Forms.Label();
            this.visionViewPlc = new System.Windows.Forms.ComboBox();
            this.solutionControllerField = new System.Windows.Forms.TableLayoutPanel();
            this.solutionControllerLabel = new System.Windows.Forms.Label();
            this.visionViewController = new System.Windows.Forms.ComboBox();
            this.solutionTriggerField = new System.Windows.Forms.TableLayoutPanel();
            this.solutionTriggerLabel = new System.Windows.Forms.Label();
            this.visionViewTriggerAddress = new System.Windows.Forms.TextBox();
            this.deleteVisionViewButton = new System.Windows.Forms.Button();
            this.plcMappingGroup = new System.Windows.Forms.TableLayoutPanel();
            this.plcMappingGroupTitle = new System.Windows.Forms.Label();
            this.plcMappingLayout = new System.Windows.Forms.TableLayoutPanel();
            this.plcMappings = new System.Windows.Forms.DataGridView();
            this.registerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accessTypeColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.columnNameColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.mappingDeleteColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.addRegisterButton = new System.Windows.Forms.Button();
            this.lightMappingGroup = new System.Windows.Forms.TableLayoutPanel();
            this.lightMappingGroupTitle = new System.Windows.Forms.Label();
            this.lightFields = new System.Windows.Forms.TableLayoutPanel();
            this.lightMappingComField = new System.Windows.Forms.TableLayoutPanel();
            this.lightMappingComLabel = new System.Windows.Forms.Label();
            this.lightMappingCom = new System.Windows.Forms.TextBox();
            this.lightMappingValueField = new System.Windows.Forms.TableLayoutPanel();
            this.lightMappingValueLabel = new System.Windows.Forms.Label();
            this.lightMappingValue = new System.Windows.Forms.NumericUpDown();
            this.editLightMappingButton = new System.Windows.Forms.Button();
            this.deleteLightMappingButton = new System.Windows.Forms.Button();
            this.plcPage = new System.Windows.Forms.TabPage();
            this.plcLayout = new System.Windows.Forms.TableLayoutPanel();
            this.plcHeading = new System.Windows.Forms.TableLayoutPanel();
            this.plcTitle = new System.Windows.Forms.Label();
            this.plcSubtitle = new System.Windows.Forms.Label();
            this.plcBody = new System.Windows.Forms.TableLayoutPanel();
            this.plcDeviceGroup = new System.Windows.Forms.TableLayoutPanel();
            this.plcDeviceGroupTitle = new System.Windows.Forms.Label();
            this.plcFields = new System.Windows.Forms.TableLayoutPanel();
            this.plcDeviceField = new System.Windows.Forms.TableLayoutPanel();
            this.plcDeviceLabel = new System.Windows.Forms.Label();
            this.plcDevice = new System.Windows.Forms.TextBox();
            this.plcIpAddressField = new System.Windows.Forms.TableLayoutPanel();
            this.plcIpAddressLabel = new System.Windows.Forms.Label();
            this.plcIpAddress = new System.Windows.Forms.TextBox();
            this.plcPortField = new System.Windows.Forms.TableLayoutPanel();
            this.plcPortLabel = new System.Windows.Forms.Label();
            this.plcPort = new System.Windows.Forms.NumericUpDown();
            this.plcStatusField = new System.Windows.Forms.TableLayoutPanel();
            this.plcStatusLabel = new System.Windows.Forms.Label();
            this.plcStatus = new System.Windows.Forms.Label();
            this.plcTestButton = new System.Windows.Forms.Button();
            this.controllerPage = new System.Windows.Forms.TabPage();
            this.controllerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.controllerHeading = new System.Windows.Forms.TableLayoutPanel();
            this.controllerTitle = new System.Windows.Forms.Label();
            this.controllerSubtitle = new System.Windows.Forms.Label();
            this.controllerBody = new System.Windows.Forms.TableLayoutPanel();
            this.controllerDeviceGroup = new System.Windows.Forms.TableLayoutPanel();
            this.controllerDeviceGroupTitle = new System.Windows.Forms.Label();
            this.controllerFields = new System.Windows.Forms.TableLayoutPanel();
            this.controllerDeviceField = new System.Windows.Forms.TableLayoutPanel();
            this.controllerDeviceLabel = new System.Windows.Forms.Label();
            this.controllerDevice = new System.Windows.Forms.ComboBox();
            this.controllerIpAddressField = new System.Windows.Forms.TableLayoutPanel();
            this.controllerIpAddressLabel = new System.Windows.Forms.Label();
            this.controllerIpAddress = new System.Windows.Forms.TextBox();
            this.controllerPortField = new System.Windows.Forms.TableLayoutPanel();
            this.controllerPortLabel = new System.Windows.Forms.Label();
            this.controllerPort = new System.Windows.Forms.NumericUpDown();
            this.controllerStatusField = new System.Windows.Forms.TableLayoutPanel();
            this.controllerStatusLabel = new System.Windows.Forms.Label();
            this.controllerStatus = new System.Windows.Forms.Label();
            this.controllerTestButton = new System.Windows.Forms.Button();
            this.toolResultPage = new System.Windows.Forms.TabPage();
            this.toolResultLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolResultHeading = new System.Windows.Forms.TableLayoutPanel();
            this.toolResultTitle = new System.Windows.Forms.Label();
            this.toolResultSubtitle = new System.Windows.Forms.Label();
            this.toolBody = new System.Windows.Forms.TableLayoutPanel();
            this.toolVisionViewField = new System.Windows.Forms.TableLayoutPanel();
            this.toolVisionViewLabel = new System.Windows.Forms.Label();
            this.toolVisionView = new System.Windows.Forms.ComboBox();
            this.toolSplit = new System.Windows.Forms.TableLayoutPanel();
            this.toolListGroup = new System.Windows.Forms.TableLayoutPanel();
            this.toolListGroupTitle = new System.Windows.Forms.Label();
            this.toolListLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolList = new System.Windows.Forms.ListBox();
            this.addToolButton = new System.Windows.Forms.Button();
            this.toolDetails = new System.Windows.Forms.TableLayoutPanel();
            this.toolDetailGroup = new System.Windows.Forms.TableLayoutPanel();
            this.toolDetailGroupTitle = new System.Windows.Forms.Label();
            this.toolNameLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolNameField = new System.Windows.Forms.TableLayoutPanel();
            this.toolNameLabel = new System.Windows.Forms.Label();
            this.toolName = new System.Windows.Forms.ComboBox();
            this.deleteToolButton = new System.Windows.Forms.Button();
            this.columnsGroup = new System.Windows.Forms.TableLayoutPanel();
            this.columnsGroupTitle = new System.Windows.Forms.Label();
            this.columnsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.columnScroll = new System.Windows.Forms.Panel();
            this.columnRows = new System.Windows.Forms.TableLayoutPanel();
            this.addColumnButton = new System.Windows.Forms.Button();
            this.settingsFooter = new System.Windows.Forms.TableLayoutPanel();
            this.settingsStatus = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.settingsLayout.SuspendLayout();
            this.settingsHeading.SuspendLayout();
            this.settingsTabs.SuspendLayout();
            this.visionViewPage.SuspendLayout();
            this.solutionLayout.SuspendLayout();
            this.solutionHeading.SuspendLayout();
            this.solutionSplit.SuspendLayout();
            this.solutionListGroup.SuspendLayout();
            this.solutionListLayout.SuspendLayout();
            this.visionViewDetails.SuspendLayout();
            this.solutionDetailGroup.SuspendLayout();
            this.solutionDetailLayout.SuspendLayout();
            this.solutionFields.SuspendLayout();
            this.solutionNameField.SuspendLayout();
            this.visionViewFlowField.SuspendLayout();
            this.solutionPlcField.SuspendLayout();
            this.solutionControllerField.SuspendLayout();
            this.solutionTriggerField.SuspendLayout();
            this.plcMappingGroup.SuspendLayout();
            this.plcMappingLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.plcMappings)).BeginInit();
            this.lightMappingGroup.SuspendLayout();
            this.lightFields.SuspendLayout();
            this.lightMappingComField.SuspendLayout();
            this.lightMappingValueField.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lightMappingValue)).BeginInit();
            this.plcPage.SuspendLayout();
            this.plcLayout.SuspendLayout();
            this.plcHeading.SuspendLayout();
            this.plcBody.SuspendLayout();
            this.plcDeviceGroup.SuspendLayout();
            this.plcFields.SuspendLayout();
            this.plcDeviceField.SuspendLayout();
            this.plcIpAddressField.SuspendLayout();
            this.plcPortField.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.plcPort)).BeginInit();
            this.plcStatusField.SuspendLayout();
            this.controllerPage.SuspendLayout();
            this.controllerLayout.SuspendLayout();
            this.controllerHeading.SuspendLayout();
            this.controllerBody.SuspendLayout();
            this.controllerDeviceGroup.SuspendLayout();
            this.controllerFields.SuspendLayout();
            this.controllerDeviceField.SuspendLayout();
            this.controllerIpAddressField.SuspendLayout();
            this.controllerPortField.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.controllerPort)).BeginInit();
            this.controllerStatusField.SuspendLayout();
            this.toolResultPage.SuspendLayout();
            this.toolResultLayout.SuspendLayout();
            this.toolResultHeading.SuspendLayout();
            this.toolBody.SuspendLayout();
            this.toolVisionViewField.SuspendLayout();
            this.toolSplit.SuspendLayout();
            this.toolListGroup.SuspendLayout();
            this.toolListLayout.SuspendLayout();
            this.toolDetails.SuspendLayout();
            this.toolDetailGroup.SuspendLayout();
            this.toolNameLayout.SuspendLayout();
            this.toolNameField.SuspendLayout();
            this.columnsGroup.SuspendLayout();
            this.columnsLayout.SuspendLayout();
            this.columnScroll.SuspendLayout();
            this.settingsFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // settingsLayout
            // 
            this.settingsLayout.ColumnCount = 1;
            this.settingsLayout.Controls.Add(this.settingsHeading, 0, 0);
            this.settingsLayout.Controls.Add(this.settingsTabs, 0, 1);
            this.settingsLayout.Controls.Add(this.settingsFooter, 0, 2);
            this.settingsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsLayout.Location = new System.Drawing.Point(0, 0);
            this.settingsLayout.Margin = new System.Windows.Forms.Padding(0);
            this.settingsLayout.Name = "settingsLayout";
            this.settingsLayout.Padding = new System.Windows.Forms.Padding(22, 10, 22, 10);
            this.settingsLayout.RowCount = 3;
            this.settingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.settingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.settingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.settingsLayout.Size = new System.Drawing.Size(1060, 740);
            this.settingsLayout.TabIndex = 0;
            // 
            // settingsHeading
            // 
            this.settingsHeading.ColumnCount = 1;
            this.settingsHeading.Controls.Add(this.settingsTitle, 0, 0);
            this.settingsHeading.Controls.Add(this.settingsSubtitle, 0, 1);
            this.settingsHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsHeading.Location = new System.Drawing.Point(22, 10);
            this.settingsHeading.Margin = new System.Windows.Forms.Padding(0);
            this.settingsHeading.Name = "settingsHeading";
            this.settingsHeading.RowCount = 2;
            this.settingsHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.settingsHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.settingsHeading.Size = new System.Drawing.Size(1016, 68);
            this.settingsHeading.TabIndex = 0;
            // 
            // settingsTitle
            // 
            this.settingsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.settingsTitle.Location = new System.Drawing.Point(3, 0);
            this.settingsTitle.Name = "settingsTitle";
            this.settingsTitle.Size = new System.Drawing.Size(1010, 38);
            this.settingsTitle.TabIndex = 0;
            this.settingsTitle.Text = "Settings";
            this.settingsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // settingsSubtitle
            // 
            this.settingsSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(181)))), ((int)(((byte)(202)))));
            this.settingsSubtitle.Location = new System.Drawing.Point(3, 38);
            this.settingsSubtitle.Name = "settingsSubtitle";
            this.settingsSubtitle.Size = new System.Drawing.Size(1010, 30);
            this.settingsSubtitle.TabIndex = 1;
            this.settingsSubtitle.Text = "VISIONVIEWERS  /  CONFIGURATION";
            // 
            // settingsTabs
            // 
            this.settingsTabs.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.settingsTabs.Controls.Add(this.visionViewPage);
            this.settingsTabs.Controls.Add(this.plcPage);
            this.settingsTabs.Controls.Add(this.controllerPage);
            this.settingsTabs.Controls.Add(this.toolResultPage);
            this.settingsTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsTabs.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.settingsTabs.ItemSize = new System.Drawing.Size(239, 36);
            this.settingsTabs.Location = new System.Drawing.Point(25, 81);
            this.settingsTabs.Name = "settingsTabs";
            this.settingsTabs.Padding = new System.Drawing.Point(12, 4);
            this.settingsTabs.SelectedIndex = 0;
            this.settingsTabs.Size = new System.Drawing.Size(1010, 590);
            this.settingsTabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.settingsTabs.TabIndex = 1;
            // 
            // visionViewPage
            // 
            this.visionViewPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(20)))), ((int)(((byte)(29)))));
            this.visionViewPage.Controls.Add(this.solutionLayout);
            this.visionViewPage.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.visionViewPage.Location = new System.Drawing.Point(4, 40);
            this.visionViewPage.Name = "visionViewPage";
            this.visionViewPage.Padding = new System.Windows.Forms.Padding(12);
            this.visionViewPage.Size = new System.Drawing.Size(1002, 546);
            this.visionViewPage.TabIndex = 0;
            this.visionViewPage.Text = "VisionView";
            // 
            // solutionLayout
            // 
            this.solutionLayout.ColumnCount = 1;
            this.solutionLayout.Controls.Add(this.solutionHeading, 0, 0);
            this.solutionLayout.Controls.Add(this.solutionSplit, 0, 1);
            this.solutionLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionLayout.Location = new System.Drawing.Point(12, 12);
            this.solutionLayout.Margin = new System.Windows.Forms.Padding(0);
            this.solutionLayout.Name = "solutionLayout";
            this.solutionLayout.RowCount = 2;
            this.solutionLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 59F));
            this.solutionLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionLayout.Size = new System.Drawing.Size(978, 522);
            this.solutionLayout.TabIndex = 0;
            // 
            // solutionHeading
            // 
            this.solutionHeading.ColumnCount = 1;
            this.solutionHeading.Controls.Add(this.solutionTitle, 0, 0);
            this.solutionHeading.Controls.Add(this.solutionSubtitle, 0, 1);
            this.solutionHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionHeading.Location = new System.Drawing.Point(0, 0);
            this.solutionHeading.Margin = new System.Windows.Forms.Padding(0);
            this.solutionHeading.Name = "solutionHeading";
            this.solutionHeading.RowCount = 2;
            this.solutionHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.solutionHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.solutionHeading.Size = new System.Drawing.Size(978, 59);
            this.solutionHeading.TabIndex = 0;
            // 
            // solutionTitle
            // 
            this.solutionTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.solutionTitle.Location = new System.Drawing.Point(3, 0);
            this.solutionTitle.Name = "solutionTitle";
            this.solutionTitle.Size = new System.Drawing.Size(972, 33);
            this.solutionTitle.TabIndex = 0;
            this.solutionTitle.Text = "VisionView settings";
            this.solutionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // solutionSubtitle
            // 
            this.solutionSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(181)))), ((int)(((byte)(202)))));
            this.solutionSubtitle.Location = new System.Drawing.Point(3, 33);
            this.solutionSubtitle.Name = "solutionSubtitle";
            this.solutionSubtitle.Size = new System.Drawing.Size(972, 26);
            this.solutionSubtitle.TabIndex = 1;
            this.solutionSubtitle.Text = "Select a solution to edit its devices and mappings.";
            // 
            // solutionSplit
            // 
            this.solutionSplit.ColumnCount = 2;
            this.solutionSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.solutionSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72F));
            this.solutionSplit.Controls.Add(this.solutionListGroup, 0, 0);
            this.solutionSplit.Controls.Add(this.visionViewDetails, 1, 0);
            this.solutionSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionSplit.Location = new System.Drawing.Point(0, 59);
            this.solutionSplit.Margin = new System.Windows.Forms.Padding(0);
            this.solutionSplit.Name = "solutionSplit";
            this.solutionSplit.RowCount = 1;
            this.solutionSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionSplit.Size = new System.Drawing.Size(978, 463);
            this.solutionSplit.TabIndex = 1;
            // 
            // solutionListGroup
            // 
            this.solutionListGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.solutionListGroup.ColumnCount = 2;
            this.solutionListGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionListGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.solutionListGroup.Controls.Add(this.solutionListGroupTitle, 0, 0);
            this.solutionListGroup.Controls.Add(this.solutionListLayout, 0, 1);
            this.solutionListGroup.Controls.Add(this.addVisionViewButton, 1, 0);
            this.solutionListGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionListGroup.Location = new System.Drawing.Point(0, 0);
            this.solutionListGroup.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.solutionListGroup.Name = "solutionListGroup";
            this.solutionListGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.solutionListGroup.RowCount = 2;
            this.solutionListGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.solutionListGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionListGroup.Size = new System.Drawing.Size(261, 463);
            this.solutionListGroup.TabIndex = 0;
            // 
            // solutionListGroupTitle
            // 
            this.solutionListGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionListGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.solutionListGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.solutionListGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.solutionListGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.solutionListGroupTitle.Name = "solutionListGroupTitle";
            this.solutionListGroupTitle.Size = new System.Drawing.Size(112, 40);
            this.solutionListGroupTitle.TabIndex = 0;
            this.solutionListGroupTitle.Text = "VisionViews";
            this.solutionListGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // solutionListLayout
            // 
            this.solutionListLayout.ColumnCount = 1;
            this.solutionListGroup.SetColumnSpan(this.solutionListLayout, 2);
            this.solutionListLayout.Controls.Add(this.visionViewList, 0, 0);
            this.solutionListLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionListLayout.Location = new System.Drawing.Point(15, 49);
            this.solutionListLayout.Margin = new System.Windows.Forms.Padding(0);
            this.solutionListLayout.Name = "solutionListLayout";
            this.solutionListLayout.RowCount = 1;
            this.solutionListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionListLayout.Size = new System.Drawing.Size(231, 402);
            this.solutionListLayout.TabIndex = 0;
            // 
            // visionViewList
            // 
            this.visionViewList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.visionViewList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.visionViewList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visionViewList.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.visionViewList.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.visionViewList.HorizontalScrollbar = true;
            this.visionViewList.IntegralHeight = false;
            this.visionViewList.ItemHeight = 17;
            this.visionViewList.Location = new System.Drawing.Point(3, 3);
            this.visionViewList.Name = "visionViewList";
            this.visionViewList.Size = new System.Drawing.Size(228, 396);
            this.visionViewList.TabIndex = 1;
            // 
            // addVisionViewButton
            // 
            this.addVisionViewButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.addVisionViewButton.AutoSize = true;
            this.addVisionViewButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(188)))), ((int)(((byte)(180)))));
            this.addVisionViewButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(188)))), ((int)(((byte)(180)))));
            this.addVisionViewButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addVisionViewButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(23)))), ((int)(((byte)(28)))));
            this.addVisionViewButton.Location = new System.Drawing.Point(130, 13);
            this.addVisionViewButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.addVisionViewButton.Name = "addVisionViewButton";
            this.addVisionViewButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.addVisionViewButton.Size = new System.Drawing.Size(113, 31);
            this.addVisionViewButton.TabIndex = 0;
            this.addVisionViewButton.Text = "Add VisionView";
            this.addVisionViewButton.UseVisualStyleBackColor = false;
            // 
            // visionViewDetails
            // 
            this.visionViewDetails.ColumnCount = 1;
            this.visionViewDetails.Controls.Add(this.solutionDetailGroup, 0, 0);
            this.visionViewDetails.Controls.Add(this.plcMappingGroup, 0, 1);
            this.visionViewDetails.Controls.Add(this.lightMappingGroup, 0, 2);
            this.visionViewDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visionViewDetails.Location = new System.Drawing.Point(273, 0);
            this.visionViewDetails.Margin = new System.Windows.Forms.Padding(0);
            this.visionViewDetails.Name = "visionViewDetails";
            this.visionViewDetails.RowCount = 3;
            this.visionViewDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 208F));
            this.visionViewDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visionViewDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 119F));
            this.visionViewDetails.Size = new System.Drawing.Size(705, 463);
            this.visionViewDetails.TabIndex = 1;
            // 
            // solutionDetailGroup
            // 
            this.solutionDetailGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.solutionDetailGroup.ColumnCount = 2;
            this.solutionDetailGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionDetailGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.solutionDetailGroup.Controls.Add(this.solutionDetailGroupTitle, 0, 0);
            this.solutionDetailGroup.Controls.Add(this.solutionDetailLayout, 0, 1);
            this.solutionDetailGroup.Controls.Add(this.deleteVisionViewButton, 1, 0);
            this.solutionDetailGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionDetailGroup.Location = new System.Drawing.Point(3, 3);
            this.solutionDetailGroup.Name = "solutionDetailGroup";
            this.solutionDetailGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.solutionDetailGroup.RowCount = 2;
            this.solutionDetailGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.solutionDetailGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionDetailGroup.Size = new System.Drawing.Size(699, 202);
            this.solutionDetailGroup.TabIndex = 0;
            // 
            // solutionDetailGroupTitle
            // 
            this.solutionDetailGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionDetailGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.solutionDetailGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.solutionDetailGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.solutionDetailGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.solutionDetailGroupTitle.Name = "solutionDetailGroupTitle";
            this.solutionDetailGroupTitle.Size = new System.Drawing.Size(539, 40);
            this.solutionDetailGroupTitle.TabIndex = 0;
            this.solutionDetailGroupTitle.Text = "VisionView details";
            this.solutionDetailGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // solutionDetailLayout
            // 
            this.solutionDetailLayout.ColumnCount = 1;
            this.solutionDetailGroup.SetColumnSpan(this.solutionDetailLayout, 2);
            this.solutionDetailLayout.Controls.Add(this.solutionFields, 0, 0);
            this.solutionDetailLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionDetailLayout.Location = new System.Drawing.Point(15, 49);
            this.solutionDetailLayout.Margin = new System.Windows.Forms.Padding(0);
            this.solutionDetailLayout.Name = "solutionDetailLayout";
            this.solutionDetailLayout.RowCount = 1;
            this.solutionDetailLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionDetailLayout.Size = new System.Drawing.Size(669, 141);
            this.solutionDetailLayout.TabIndex = 0;
            // 
            // solutionFields
            // 
            this.solutionFields.ColumnCount = 2;
            this.solutionFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.solutionFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.solutionFields.Controls.Add(this.solutionNameField, 0, 0);
            this.solutionFields.Controls.Add(this.visionViewFlowField, 1, 0);
            this.solutionFields.Controls.Add(this.solutionPlcField, 0, 1);
            this.solutionFields.Controls.Add(this.solutionControllerField, 1, 1);
            this.solutionFields.Controls.Add(this.solutionTriggerField, 0, 2);
            this.solutionFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionFields.Location = new System.Drawing.Point(0, 0);
            this.solutionFields.Margin = new System.Windows.Forms.Padding(0);
            this.solutionFields.Name = "solutionFields";
            this.solutionFields.RowCount = 3;
            this.solutionFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.solutionFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.solutionFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.solutionFields.Size = new System.Drawing.Size(669, 141);
            this.solutionFields.TabIndex = 1;
            // 
            // solutionNameField
            // 
            this.solutionNameField.ColumnCount = 1;
            this.solutionNameField.Controls.Add(this.solutionNameLabel, 0, 0);
            this.solutionNameField.Controls.Add(this.visionViewName, 0, 1);
            this.solutionNameField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionNameField.Location = new System.Drawing.Point(3, 1);
            this.solutionNameField.Margin = new System.Windows.Forms.Padding(3, 1, 7, 1);
            this.solutionNameField.Name = "solutionNameField";
            this.solutionNameField.RowCount = 2;
            this.solutionNameField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.solutionNameField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionNameField.Size = new System.Drawing.Size(324, 44);
            this.solutionNameField.TabIndex = 0;
            // 
            // solutionNameLabel
            // 
            this.solutionNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionNameLabel.Location = new System.Drawing.Point(0, 0);
            this.solutionNameLabel.Margin = new System.Windows.Forms.Padding(0);
            this.solutionNameLabel.Name = "solutionNameLabel";
            this.solutionNameLabel.Size = new System.Drawing.Size(324, 21);
            this.solutionNameLabel.TabIndex = 0;
            this.solutionNameLabel.Text = "VisionView name";
            this.solutionNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visionViewName
            // 
            this.visionViewName.AccessibleName = "VisionView name";
            this.visionViewName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.visionViewName.Dock = System.Windows.Forms.DockStyle.Top;
            this.visionViewName.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.visionViewName.Location = new System.Drawing.Point(0, 21);
            this.visionViewName.Margin = new System.Windows.Forms.Padding(0);
            this.visionViewName.MaxLength = 256;
            this.visionViewName.Name = "visionViewName";
            this.visionViewName.Size = new System.Drawing.Size(324, 23);
            this.visionViewName.TabIndex = 1;
            // 
            // visionViewFlowField
            // 
            this.visionViewFlowField.ColumnCount = 1;
            this.visionViewFlowField.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visionViewFlowField.Controls.Add(this.visionViewFlowLabel, 0, 0);
            this.visionViewFlowField.Controls.Add(this.visionViewFlow, 0, 1);
            this.visionViewFlowField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visionViewFlowField.Location = new System.Drawing.Point(337, 1);
            this.visionViewFlowField.Margin = new System.Windows.Forms.Padding(3, 1, 7, 1);
            this.visionViewFlowField.Name = "visionViewFlowField";
            this.visionViewFlowField.RowCount = 2;
            this.visionViewFlowField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.visionViewFlowField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visionViewFlowField.Size = new System.Drawing.Size(325, 44);
            this.visionViewFlowField.TabIndex = 1;
            // 
            // visionViewFlowLabel
            // 
            this.visionViewFlowLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visionViewFlowLabel.Location = new System.Drawing.Point(0, 0);
            this.visionViewFlowLabel.Margin = new System.Windows.Forms.Padding(0);
            this.visionViewFlowLabel.Name = "visionViewFlowLabel";
            this.visionViewFlowLabel.Size = new System.Drawing.Size(325, 21);
            this.visionViewFlowLabel.TabIndex = 0;
            this.visionViewFlowLabel.Text = "VisionView path";
            this.visionViewFlowLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visionViewFlow
            // 
            this.visionViewFlow.AccessibleName = "VisionView path";
            this.visionViewFlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.visionViewFlow.Dock = System.Windows.Forms.DockStyle.Top;
            this.visionViewFlow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.visionViewFlow.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.visionViewFlow.Location = new System.Drawing.Point(0, 21);
            this.visionViewFlow.Margin = new System.Windows.Forms.Padding(0);
            this.visionViewFlow.Name = "visionViewFlow";
            this.visionViewFlow.Size = new System.Drawing.Size(325, 23);
            this.visionViewFlow.TabIndex = 1;
            // 
            // solutionPlcField
            // 
            this.solutionPlcField.ColumnCount = 1;
            this.solutionPlcField.Controls.Add(this.solutionPlcLabel, 0, 0);
            this.solutionPlcField.Controls.Add(this.visionViewPlc, 0, 1);
            this.solutionPlcField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionPlcField.Location = new System.Drawing.Point(3, 47);
            this.solutionPlcField.Margin = new System.Windows.Forms.Padding(3, 1, 7, 1);
            this.solutionPlcField.Name = "solutionPlcField";
            this.solutionPlcField.RowCount = 2;
            this.solutionPlcField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.solutionPlcField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionPlcField.Size = new System.Drawing.Size(324, 44);
            this.solutionPlcField.TabIndex = 2;
            // 
            // solutionPlcLabel
            // 
            this.solutionPlcLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionPlcLabel.Location = new System.Drawing.Point(0, 0);
            this.solutionPlcLabel.Margin = new System.Windows.Forms.Padding(0);
            this.solutionPlcLabel.Name = "solutionPlcLabel";
            this.solutionPlcLabel.Size = new System.Drawing.Size(324, 21);
            this.solutionPlcLabel.TabIndex = 0;
            this.solutionPlcLabel.Text = "PLC";
            this.solutionPlcLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visionViewPlc
            // 
            this.visionViewPlc.AccessibleName = "PLC";
            this.visionViewPlc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.visionViewPlc.Dock = System.Windows.Forms.DockStyle.Top;
            this.visionViewPlc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.visionViewPlc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.visionViewPlc.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.visionViewPlc.Location = new System.Drawing.Point(0, 21);
            this.visionViewPlc.Margin = new System.Windows.Forms.Padding(0);
            this.visionViewPlc.Name = "visionViewPlc";
            this.visionViewPlc.Size = new System.Drawing.Size(324, 23);
            this.visionViewPlc.TabIndex = 1;
            // 
            // solutionControllerField
            // 
            this.solutionControllerField.ColumnCount = 1;
            this.solutionControllerField.Controls.Add(this.solutionControllerLabel, 0, 0);
            this.solutionControllerField.Controls.Add(this.visionViewController, 0, 1);
            this.solutionControllerField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionControllerField.Location = new System.Drawing.Point(337, 47);
            this.solutionControllerField.Margin = new System.Windows.Forms.Padding(3, 1, 7, 1);
            this.solutionControllerField.Name = "solutionControllerField";
            this.solutionControllerField.RowCount = 2;
            this.solutionControllerField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.solutionControllerField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionControllerField.Size = new System.Drawing.Size(325, 44);
            this.solutionControllerField.TabIndex = 3;
            // 
            // solutionControllerLabel
            // 
            this.solutionControllerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionControllerLabel.Location = new System.Drawing.Point(0, 0);
            this.solutionControllerLabel.Margin = new System.Windows.Forms.Padding(0);
            this.solutionControllerLabel.Name = "solutionControllerLabel";
            this.solutionControllerLabel.Size = new System.Drawing.Size(325, 21);
            this.solutionControllerLabel.TabIndex = 0;
            this.solutionControllerLabel.Text = "Light controller";
            this.solutionControllerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visionViewController
            // 
            this.visionViewController.AccessibleName = "Light controller";
            this.visionViewController.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.visionViewController.Dock = System.Windows.Forms.DockStyle.Top;
            this.visionViewController.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.visionViewController.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.visionViewController.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.visionViewController.Location = new System.Drawing.Point(0, 21);
            this.visionViewController.Margin = new System.Windows.Forms.Padding(0);
            this.visionViewController.Name = "visionViewController";
            this.visionViewController.Size = new System.Drawing.Size(325, 23);
            this.visionViewController.TabIndex = 1;
            // 
            // solutionTriggerField
            // 
            this.solutionTriggerField.ColumnCount = 1;
            this.solutionTriggerField.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionTriggerField.Controls.Add(this.solutionTriggerLabel, 0, 0);
            this.solutionTriggerField.Controls.Add(this.visionViewTriggerAddress, 0, 1);
            this.solutionTriggerField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionTriggerField.Location = new System.Drawing.Point(3, 93);
            this.solutionTriggerField.Margin = new System.Windows.Forms.Padding(3, 1, 7, 1);
            this.solutionTriggerField.Name = "solutionTriggerField";
            this.solutionTriggerField.RowCount = 2;
            this.solutionTriggerField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.solutionTriggerField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.solutionTriggerField.Size = new System.Drawing.Size(324, 47);
            this.solutionTriggerField.TabIndex = 4;
            // 
            // solutionTriggerLabel
            // 
            this.solutionTriggerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solutionTriggerLabel.Location = new System.Drawing.Point(0, 0);
            this.solutionTriggerLabel.Margin = new System.Windows.Forms.Padding(0);
            this.solutionTriggerLabel.Name = "solutionTriggerLabel";
            this.solutionTriggerLabel.Size = new System.Drawing.Size(324, 21);
            this.solutionTriggerLabel.TabIndex = 0;
            this.solutionTriggerLabel.Text = "PLC trigger address (optional)";
            this.solutionTriggerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visionViewTriggerAddress
            // 
            this.visionViewTriggerAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.visionViewTriggerAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visionViewTriggerAddress.Dock = System.Windows.Forms.DockStyle.Top;
            this.visionViewTriggerAddress.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.visionViewTriggerAddress.Location = new System.Drawing.Point(0, 21);
            this.visionViewTriggerAddress.Margin = new System.Windows.Forms.Padding(0);
            this.visionViewTriggerAddress.MaxLength = 256;
            this.visionViewTriggerAddress.Name = "visionViewTriggerAddress";
            this.visionViewTriggerAddress.Size = new System.Drawing.Size(324, 23);
            this.visionViewTriggerAddress.TabIndex = 1;
            // 
            // deleteVisionViewButton
            // 
            this.deleteVisionViewButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.deleteVisionViewButton.AutoSize = true;
            this.deleteVisionViewButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.deleteVisionViewButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.deleteVisionViewButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteVisionViewButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(166)))), ((int)(((byte)(161)))));
            this.deleteVisionViewButton.Location = new System.Drawing.Point(557, 13);
            this.deleteVisionViewButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.deleteVisionViewButton.Name = "deleteVisionViewButton";
            this.deleteVisionViewButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.deleteVisionViewButton.Size = new System.Drawing.Size(124, 31);
            this.deleteVisionViewButton.TabIndex = 0;
            this.deleteVisionViewButton.Text = "Delete VisionView";
            this.deleteVisionViewButton.UseVisualStyleBackColor = false;
            // 
            // plcMappingGroup
            // 
            this.plcMappingGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.plcMappingGroup.ColumnCount = 2;
            this.plcMappingGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcMappingGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.plcMappingGroup.Controls.Add(this.plcMappingGroupTitle, 0, 0);
            this.plcMappingGroup.Controls.Add(this.plcMappingLayout, 0, 1);
            this.plcMappingGroup.Controls.Add(this.addRegisterButton, 1, 0);
            this.plcMappingGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcMappingGroup.Location = new System.Drawing.Point(3, 211);
            this.plcMappingGroup.Name = "plcMappingGroup";
            this.plcMappingGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.plcMappingGroup.RowCount = 2;
            this.plcMappingGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.plcMappingGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcMappingGroup.Size = new System.Drawing.Size(699, 130);
            this.plcMappingGroup.TabIndex = 1;
            // 
            // plcMappingGroupTitle
            // 
            this.plcMappingGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcMappingGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.plcMappingGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.plcMappingGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.plcMappingGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.plcMappingGroupTitle.Name = "plcMappingGroupTitle";
            this.plcMappingGroupTitle.Size = new System.Drawing.Size(568, 40);
            this.plcMappingGroupTitle.TabIndex = 0;
            this.plcMappingGroupTitle.Text = "PLC register mappings";
            this.plcMappingGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcMappingLayout
            // 
            this.plcMappingLayout.ColumnCount = 1;
            this.plcMappingGroup.SetColumnSpan(this.plcMappingLayout, 2);
            this.plcMappingLayout.Controls.Add(this.plcMappings, 0, 0);
            this.plcMappingLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcMappingLayout.Location = new System.Drawing.Point(15, 49);
            this.plcMappingLayout.Margin = new System.Windows.Forms.Padding(0);
            this.plcMappingLayout.Name = "plcMappingLayout";
            this.plcMappingLayout.RowCount = 1;
            this.plcMappingLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcMappingLayout.Size = new System.Drawing.Size(669, 69);
            this.plcMappingLayout.TabIndex = 0;
            // 
            // plcMappings
            // 
            this.plcMappings.AllowUserToAddRows = false;
            this.plcMappings.AllowUserToDeleteRows = false;
            this.plcMappings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.plcMappings.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.plcMappings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.plcMappings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.plcMappings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(53)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(53)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.WhiteSmoke;
            this.plcMappings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.plcMappings.ColumnHeadersHeight = 32;
            this.plcMappings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.registerColumn,
            this.accessTypeColumn,
            this.columnNameColumn,
            this.mappingDeleteColumn});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(87)))), ((int)(((byte)(96)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.plcMappings.DefaultCellStyle = dataGridViewCellStyle2;
            this.plcMappings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcMappings.EnableHeadersVisualStyles = false;
            this.plcMappings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.plcMappings.Location = new System.Drawing.Point(3, 3);
            this.plcMappings.Name = "plcMappings";
            this.plcMappings.RowHeadersVisible = false;
            this.plcMappings.RowTemplate.Height = 30;
            this.plcMappings.Size = new System.Drawing.Size(663, 63);
            this.plcMappings.TabIndex = 1;
            // 
            // registerColumn
            // 
            this.registerColumn.HeaderText = "Address register";
            this.registerColumn.MaxInputLength = 256;
            this.registerColumn.Name = "registerColumn";
            // 
            // accessTypeColumn
            // 
            this.accessTypeColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.accessTypeColumn.HeaderText = "Access type";
            this.accessTypeColumn.Name = "accessTypeColumn";
            // 
            // columnNameColumn
            // 
            this.columnNameColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.columnNameColumn.HeaderText = "Result column";
            this.columnNameColumn.Name = "columnNameColumn";
            // 
            // mappingDeleteColumn
            // 
            this.mappingDeleteColumn.FillWeight = 45F;
            this.mappingDeleteColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mappingDeleteColumn.HeaderText = "Action";
            this.mappingDeleteColumn.Name = "mappingDeleteColumn";
            this.mappingDeleteColumn.Text = "Delete";
            this.mappingDeleteColumn.UseColumnTextForButtonValue = true;
            // 
            // addRegisterButton
            // 
            this.addRegisterButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.addRegisterButton.AutoSize = true;
            this.addRegisterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.addRegisterButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.addRegisterButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addRegisterButton.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.addRegisterButton.Location = new System.Drawing.Point(586, 13);
            this.addRegisterButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.addRegisterButton.Name = "addRegisterButton";
            this.addRegisterButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.addRegisterButton.Size = new System.Drawing.Size(95, 31);
            this.addRegisterButton.TabIndex = 0;
            this.addRegisterButton.Text = "Add register";
            this.addRegisterButton.UseVisualStyleBackColor = false;
            // 
            // lightMappingGroup
            // 
            this.lightMappingGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.lightMappingGroup.ColumnCount = 1;
            this.lightMappingGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lightMappingGroup.Controls.Add(this.lightMappingGroupTitle, 0, 0);
            this.lightMappingGroup.Controls.Add(this.lightFields, 0, 1);
            this.lightMappingGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightMappingGroup.Location = new System.Drawing.Point(3, 347);
            this.lightMappingGroup.Name = "lightMappingGroup";
            this.lightMappingGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.lightMappingGroup.RowCount = 2;
            this.lightMappingGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.lightMappingGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lightMappingGroup.Size = new System.Drawing.Size(699, 113);
            this.lightMappingGroup.TabIndex = 2;
            // 
            // lightMappingGroupTitle
            // 
            this.lightMappingGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightMappingGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lightMappingGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lightMappingGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.lightMappingGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lightMappingGroupTitle.Name = "lightMappingGroupTitle";
            this.lightMappingGroupTitle.Size = new System.Drawing.Size(669, 28);
            this.lightMappingGroupTitle.TabIndex = 0;
            this.lightMappingGroupTitle.Text = "Light controller mapping";
            this.lightMappingGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lightFields
            // 
            this.lightFields.ColumnCount = 4;
            this.lightFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.lightFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.lightFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.lightFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.lightFields.Controls.Add(this.lightMappingComField, 0, 0);
            this.lightFields.Controls.Add(this.lightMappingValueField, 1, 0);
            this.lightFields.Controls.Add(this.editLightMappingButton, 2, 0);
            this.lightFields.Controls.Add(this.deleteLightMappingButton, 3, 0);
            this.lightFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightFields.Location = new System.Drawing.Point(15, 37);
            this.lightFields.Margin = new System.Windows.Forms.Padding(0);
            this.lightFields.Name = "lightFields";
            this.lightFields.RowCount = 1;
            this.lightFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lightFields.Size = new System.Drawing.Size(669, 64);
            this.lightFields.TabIndex = 0;
            // 
            // lightMappingComField
            // 
            this.lightMappingComField.ColumnCount = 1;
            this.lightMappingComField.Controls.Add(this.lightMappingComLabel, 0, 0);
            this.lightMappingComField.Controls.Add(this.lightMappingCom, 0, 1);
            this.lightMappingComField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightMappingComField.Location = new System.Drawing.Point(3, 3);
            this.lightMappingComField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.lightMappingComField.Name = "lightMappingComField";
            this.lightMappingComField.RowCount = 2;
            this.lightMappingComField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.lightMappingComField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lightMappingComField.Size = new System.Drawing.Size(319, 58);
            this.lightMappingComField.TabIndex = 0;
            // 
            // lightMappingComLabel
            // 
            this.lightMappingComLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightMappingComLabel.Location = new System.Drawing.Point(0, 0);
            this.lightMappingComLabel.Margin = new System.Windows.Forms.Padding(0);
            this.lightMappingComLabel.Name = "lightMappingComLabel";
            this.lightMappingComLabel.Size = new System.Drawing.Size(319, 21);
            this.lightMappingComLabel.TabIndex = 0;
            this.lightMappingComLabel.Text = "COM";
            this.lightMappingComLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lightMappingCom
            // 
            this.lightMappingCom.AccessibleName = "COM";
            this.lightMappingCom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.lightMappingCom.Dock = System.Windows.Forms.DockStyle.Top;
            this.lightMappingCom.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lightMappingCom.Location = new System.Drawing.Point(0, 21);
            this.lightMappingCom.Margin = new System.Windows.Forms.Padding(0);
            this.lightMappingCom.MaxLength = 32;
            this.lightMappingCom.Name = "lightMappingCom";
            this.lightMappingCom.Size = new System.Drawing.Size(319, 23);
            this.lightMappingCom.TabIndex = 1;
            // 
            // lightMappingValueField
            // 
            this.lightMappingValueField.ColumnCount = 1;
            this.lightMappingValueField.Controls.Add(this.lightMappingValueLabel, 0, 0);
            this.lightMappingValueField.Controls.Add(this.lightMappingValue, 0, 1);
            this.lightMappingValueField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightMappingValueField.Location = new System.Drawing.Point(332, 3);
            this.lightMappingValueField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.lightMappingValueField.Name = "lightMappingValueField";
            this.lightMappingValueField.RowCount = 2;
            this.lightMappingValueField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.lightMappingValueField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lightMappingValueField.Size = new System.Drawing.Size(131, 58);
            this.lightMappingValueField.TabIndex = 1;
            // 
            // lightMappingValueLabel
            // 
            this.lightMappingValueLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightMappingValueLabel.Location = new System.Drawing.Point(0, 0);
            this.lightMappingValueLabel.Margin = new System.Windows.Forms.Padding(0);
            this.lightMappingValueLabel.Name = "lightMappingValueLabel";
            this.lightMappingValueLabel.Size = new System.Drawing.Size(131, 21);
            this.lightMappingValueLabel.TabIndex = 0;
            this.lightMappingValueLabel.Text = "Value";
            this.lightMappingValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lightMappingValue
            // 
            this.lightMappingValue.AccessibleName = "Value";
            this.lightMappingValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.lightMappingValue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lightMappingValue.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lightMappingValue.Location = new System.Drawing.Point(0, 21);
            this.lightMappingValue.Margin = new System.Windows.Forms.Padding(0);
            this.lightMappingValue.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.lightMappingValue.Name = "lightMappingValue";
            this.lightMappingValue.Size = new System.Drawing.Size(131, 23);
            this.lightMappingValue.TabIndex = 1;
            // 
            // editLightMappingButton
            // 
            this.editLightMappingButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.editLightMappingButton.AutoSize = true;
            this.editLightMappingButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.editLightMappingButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.editLightMappingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editLightMappingButton.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.editLightMappingButton.Location = new System.Drawing.Point(473, 16);
            this.editLightMappingButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.editLightMappingButton.Name = "editLightMappingButton";
            this.editLightMappingButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.editLightMappingButton.Size = new System.Drawing.Size(104, 31);
            this.editLightMappingButton.TabIndex = 2;
            this.editLightMappingButton.Text = "Add mapping";
            this.editLightMappingButton.UseVisualStyleBackColor = false;
            // 
            // deleteLightMappingButton
            // 
            this.deleteLightMappingButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.deleteLightMappingButton.AutoSize = true;
            this.deleteLightMappingButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.deleteLightMappingButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.deleteLightMappingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteLightMappingButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(166)))), ((int)(((byte)(161)))));
            this.deleteLightMappingButton.Location = new System.Drawing.Point(584, 16);
            this.deleteLightMappingButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.deleteLightMappingButton.Name = "deleteLightMappingButton";
            this.deleteLightMappingButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.deleteLightMappingButton.Size = new System.Drawing.Size(82, 31);
            this.deleteLightMappingButton.TabIndex = 3;
            this.deleteLightMappingButton.Text = "Delete";
            this.deleteLightMappingButton.UseVisualStyleBackColor = false;
            // 
            // plcPage
            // 
            this.plcPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(20)))), ((int)(((byte)(29)))));
            this.plcPage.Controls.Add(this.plcLayout);
            this.plcPage.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.plcPage.Location = new System.Drawing.Point(4, 40);
            this.plcPage.Name = "plcPage";
            this.plcPage.Padding = new System.Windows.Forms.Padding(12);
            this.plcPage.Size = new System.Drawing.Size(1002, 546);
            this.plcPage.TabIndex = 1;
            this.plcPage.Text = "PLC";
            // 
            // plcLayout
            // 
            this.plcLayout.ColumnCount = 1;
            this.plcLayout.Controls.Add(this.plcHeading, 0, 0);
            this.plcLayout.Controls.Add(this.plcBody, 0, 1);
            this.plcLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcLayout.Location = new System.Drawing.Point(12, 12);
            this.plcLayout.Margin = new System.Windows.Forms.Padding(0);
            this.plcLayout.Name = "plcLayout";
            this.plcLayout.RowCount = 2;
            this.plcLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 59F));
            this.plcLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcLayout.Size = new System.Drawing.Size(978, 522);
            this.plcLayout.TabIndex = 0;
            // 
            // plcHeading
            // 
            this.plcHeading.ColumnCount = 1;
            this.plcHeading.Controls.Add(this.plcTitle, 0, 0);
            this.plcHeading.Controls.Add(this.plcSubtitle, 0, 1);
            this.plcHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcHeading.Location = new System.Drawing.Point(0, 0);
            this.plcHeading.Margin = new System.Windows.Forms.Padding(0);
            this.plcHeading.Name = "plcHeading";
            this.plcHeading.RowCount = 2;
            this.plcHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.plcHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.plcHeading.Size = new System.Drawing.Size(978, 59);
            this.plcHeading.TabIndex = 0;
            // 
            // plcTitle
            // 
            this.plcTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.plcTitle.Location = new System.Drawing.Point(3, 0);
            this.plcTitle.Name = "plcTitle";
            this.plcTitle.Size = new System.Drawing.Size(972, 33);
            this.plcTitle.TabIndex = 0;
            this.plcTitle.Text = "PLC connection";
            this.plcTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcSubtitle
            // 
            this.plcSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(181)))), ((int)(((byte)(202)))));
            this.plcSubtitle.Location = new System.Drawing.Point(3, 33);
            this.plcSubtitle.Name = "plcSubtitle";
            this.plcSubtitle.Size = new System.Drawing.Size(972, 26);
            this.plcSubtitle.TabIndex = 1;
            this.plcSubtitle.Text = "Edit the device name, IP address, and port, then test the connection.";
            // 
            // plcBody
            // 
            this.plcBody.ColumnCount = 1;
            this.plcBody.Controls.Add(this.plcDeviceGroup, 0, 0);
            this.plcBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcBody.Location = new System.Drawing.Point(0, 59);
            this.plcBody.Margin = new System.Windows.Forms.Padding(0);
            this.plcBody.Name = "plcBody";
            this.plcBody.RowCount = 2;
            this.plcBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 244F));
            this.plcBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcBody.Size = new System.Drawing.Size(978, 463);
            this.plcBody.TabIndex = 1;
            // 
            // plcDeviceGroup
            // 
            this.plcDeviceGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.plcDeviceGroup.ColumnCount = 1;
            this.plcDeviceGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcDeviceGroup.Controls.Add(this.plcDeviceGroupTitle, 0, 0);
            this.plcDeviceGroup.Controls.Add(this.plcFields, 0, 1);
            this.plcDeviceGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcDeviceGroup.Location = new System.Drawing.Point(3, 3);
            this.plcDeviceGroup.Name = "plcDeviceGroup";
            this.plcDeviceGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.plcDeviceGroup.RowCount = 2;
            this.plcDeviceGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.plcDeviceGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcDeviceGroup.Size = new System.Drawing.Size(972, 238);
            this.plcDeviceGroup.TabIndex = 0;
            // 
            // plcDeviceGroupTitle
            // 
            this.plcDeviceGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcDeviceGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.plcDeviceGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.plcDeviceGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.plcDeviceGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.plcDeviceGroupTitle.Name = "plcDeviceGroupTitle";
            this.plcDeviceGroupTitle.Size = new System.Drawing.Size(942, 28);
            this.plcDeviceGroupTitle.TabIndex = 0;
            this.plcDeviceGroupTitle.Text = "PLC endpoint";
            this.plcDeviceGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcFields
            // 
            this.plcFields.ColumnCount = 2;
            this.plcFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.plcFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.plcFields.Controls.Add(this.plcDeviceField, 0, 0);
            this.plcFields.Controls.Add(this.plcIpAddressField, 0, 1);
            this.plcFields.Controls.Add(this.plcPortField, 1, 1);
            this.plcFields.Controls.Add(this.plcStatusField, 0, 2);
            this.plcFields.Controls.Add(this.plcTestButton, 1, 2);
            this.plcFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcFields.Location = new System.Drawing.Point(15, 37);
            this.plcFields.Margin = new System.Windows.Forms.Padding(0);
            this.plcFields.Name = "plcFields";
            this.plcFields.RowCount = 3;
            this.plcFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.plcFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.plcFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.plcFields.Size = new System.Drawing.Size(942, 189);
            this.plcFields.TabIndex = 0;
            // 
            // plcDeviceField
            // 
            this.plcFields.SetColumnSpan(this.plcDeviceField, 2);
            this.plcDeviceField.ColumnCount = 1;
            this.plcDeviceField.Controls.Add(this.plcDeviceLabel, 0, 0);
            this.plcDeviceField.Controls.Add(this.plcDevice, 0, 1);
            this.plcDeviceField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcDeviceField.Location = new System.Drawing.Point(3, 3);
            this.plcDeviceField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.plcDeviceField.Name = "plcDeviceField";
            this.plcDeviceField.RowCount = 2;
            this.plcDeviceField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.plcDeviceField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcDeviceField.Size = new System.Drawing.Size(932, 56);
            this.plcDeviceField.TabIndex = 0;
            // 
            // plcDeviceLabel
            // 
            this.plcDeviceLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcDeviceLabel.Location = new System.Drawing.Point(0, 0);
            this.plcDeviceLabel.Margin = new System.Windows.Forms.Padding(0);
            this.plcDeviceLabel.Name = "plcDeviceLabel";
            this.plcDeviceLabel.Size = new System.Drawing.Size(932, 21);
            this.plcDeviceLabel.TabIndex = 0;
            this.plcDeviceLabel.Text = "Device";
            this.plcDeviceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcDevice
            // 
            this.plcDevice.AccessibleName = "Device";
            this.plcDevice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.plcDevice.Dock = System.Windows.Forms.DockStyle.Top;
            this.plcDevice.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.plcDevice.Location = new System.Drawing.Point(0, 21);
            this.plcDevice.Margin = new System.Windows.Forms.Padding(0);
            this.plcDevice.MaxLength = 256;
            this.plcDevice.Name = "plcDevice";
            this.plcDevice.Size = new System.Drawing.Size(932, 23);
            this.plcDevice.TabIndex = 1;
            // 
            // plcIpAddressField
            // 
            this.plcIpAddressField.ColumnCount = 1;
            this.plcIpAddressField.Controls.Add(this.plcIpAddressLabel, 0, 0);
            this.plcIpAddressField.Controls.Add(this.plcIpAddress, 0, 1);
            this.plcIpAddressField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcIpAddressField.Location = new System.Drawing.Point(3, 65);
            this.plcIpAddressField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.plcIpAddressField.Name = "plcIpAddressField";
            this.plcIpAddressField.RowCount = 2;
            this.plcIpAddressField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.plcIpAddressField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcIpAddressField.Size = new System.Drawing.Size(649, 56);
            this.plcIpAddressField.TabIndex = 1;
            // 
            // plcIpAddressLabel
            // 
            this.plcIpAddressLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcIpAddressLabel.Location = new System.Drawing.Point(0, 0);
            this.plcIpAddressLabel.Margin = new System.Windows.Forms.Padding(0);
            this.plcIpAddressLabel.Name = "plcIpAddressLabel";
            this.plcIpAddressLabel.Size = new System.Drawing.Size(649, 21);
            this.plcIpAddressLabel.TabIndex = 0;
            this.plcIpAddressLabel.Text = "IP address";
            this.plcIpAddressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcIpAddress
            // 
            this.plcIpAddress.AccessibleName = "IP address";
            this.plcIpAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.plcIpAddress.Dock = System.Windows.Forms.DockStyle.Top;
            this.plcIpAddress.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.plcIpAddress.Location = new System.Drawing.Point(0, 21);
            this.plcIpAddress.Margin = new System.Windows.Forms.Padding(0);
            this.plcIpAddress.MaxLength = 64;
            this.plcIpAddress.Name = "plcIpAddress";
            this.plcIpAddress.Size = new System.Drawing.Size(649, 23);
            this.plcIpAddress.TabIndex = 1;
            // 
            // plcPortField
            // 
            this.plcPortField.ColumnCount = 1;
            this.plcPortField.Controls.Add(this.plcPortLabel, 0, 0);
            this.plcPortField.Controls.Add(this.plcPort, 0, 1);
            this.plcPortField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcPortField.Location = new System.Drawing.Point(662, 65);
            this.plcPortField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.plcPortField.Name = "plcPortField";
            this.plcPortField.RowCount = 2;
            this.plcPortField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.plcPortField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcPortField.Size = new System.Drawing.Size(273, 56);
            this.plcPortField.TabIndex = 2;
            // 
            // plcPortLabel
            // 
            this.plcPortLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcPortLabel.Location = new System.Drawing.Point(0, 0);
            this.plcPortLabel.Margin = new System.Windows.Forms.Padding(0);
            this.plcPortLabel.Name = "plcPortLabel";
            this.plcPortLabel.Size = new System.Drawing.Size(273, 21);
            this.plcPortLabel.TabIndex = 0;
            this.plcPortLabel.Text = "Port";
            this.plcPortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcPort
            // 
            this.plcPort.AccessibleName = "Port";
            this.plcPort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.plcPort.Dock = System.Windows.Forms.DockStyle.Top;
            this.plcPort.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.plcPort.Location = new System.Drawing.Point(0, 21);
            this.plcPort.Margin = new System.Windows.Forms.Padding(0);
            this.plcPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.plcPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.plcPort.Name = "plcPort";
            this.plcPort.Size = new System.Drawing.Size(273, 23);
            this.plcPort.TabIndex = 1;
            this.plcPort.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // plcStatusField
            // 
            this.plcStatusField.ColumnCount = 1;
            this.plcStatusField.Controls.Add(this.plcStatusLabel, 0, 0);
            this.plcStatusField.Controls.Add(this.plcStatus, 0, 1);
            this.plcStatusField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcStatusField.Location = new System.Drawing.Point(3, 127);
            this.plcStatusField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.plcStatusField.Name = "plcStatusField";
            this.plcStatusField.RowCount = 2;
            this.plcStatusField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.plcStatusField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.plcStatusField.Size = new System.Drawing.Size(649, 59);
            this.plcStatusField.TabIndex = 3;
            // 
            // plcStatusLabel
            // 
            this.plcStatusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcStatusLabel.Location = new System.Drawing.Point(0, 0);
            this.plcStatusLabel.Margin = new System.Windows.Forms.Padding(0);
            this.plcStatusLabel.Name = "plcStatusLabel";
            this.plcStatusLabel.Size = new System.Drawing.Size(649, 21);
            this.plcStatusLabel.TabIndex = 0;
            this.plcStatusLabel.Text = "Connection status";
            this.plcStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcStatus
            // 
            this.plcStatus.AccessibleName = "Connection status";
            this.plcStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plcStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(181)))), ((int)(((byte)(202)))));
            this.plcStatus.Location = new System.Drawing.Point(0, 21);
            this.plcStatus.Margin = new System.Windows.Forms.Padding(0);
            this.plcStatus.Name = "plcStatus";
            this.plcStatus.Size = new System.Drawing.Size(649, 23);
            this.plcStatus.TabIndex = 1;
            this.plcStatus.Text = "Not tested";
            this.plcStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plcTestButton
            // 
            this.plcTestButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.plcTestButton.AutoSize = true;
            this.plcTestButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.plcTestButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.plcTestButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.plcTestButton.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.plcTestButton.Location = new System.Drawing.Point(825, 141);
            this.plcTestButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.plcTestButton.Name = "plcTestButton";
            this.plcTestButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.plcTestButton.Size = new System.Drawing.Size(114, 31);
            this.plcTestButton.TabIndex = 4;
            this.plcTestButton.Text = "Test connection";
            this.plcTestButton.UseVisualStyleBackColor = false;
            // 
            // controllerPage
            // 
            this.controllerPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(20)))), ((int)(((byte)(29)))));
            this.controllerPage.Controls.Add(this.controllerLayout);
            this.controllerPage.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.controllerPage.Location = new System.Drawing.Point(4, 40);
            this.controllerPage.Name = "controllerPage";
            this.controllerPage.Padding = new System.Windows.Forms.Padding(12);
            this.controllerPage.Size = new System.Drawing.Size(1002, 546);
            this.controllerPage.TabIndex = 2;
            this.controllerPage.Text = "Controller";
            // 
            // controllerLayout
            // 
            this.controllerLayout.ColumnCount = 1;
            this.controllerLayout.Controls.Add(this.controllerHeading, 0, 0);
            this.controllerLayout.Controls.Add(this.controllerBody, 0, 1);
            this.controllerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerLayout.Location = new System.Drawing.Point(12, 12);
            this.controllerLayout.Margin = new System.Windows.Forms.Padding(0);
            this.controllerLayout.Name = "controllerLayout";
            this.controllerLayout.RowCount = 2;
            this.controllerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 59F));
            this.controllerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controllerLayout.Size = new System.Drawing.Size(978, 522);
            this.controllerLayout.TabIndex = 0;
            // 
            // controllerHeading
            // 
            this.controllerHeading.ColumnCount = 1;
            this.controllerHeading.Controls.Add(this.controllerTitle, 0, 0);
            this.controllerHeading.Controls.Add(this.controllerSubtitle, 0, 1);
            this.controllerHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerHeading.Location = new System.Drawing.Point(0, 0);
            this.controllerHeading.Margin = new System.Windows.Forms.Padding(0);
            this.controllerHeading.Name = "controllerHeading";
            this.controllerHeading.RowCount = 2;
            this.controllerHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.controllerHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.controllerHeading.Size = new System.Drawing.Size(978, 59);
            this.controllerHeading.TabIndex = 0;
            // 
            // controllerTitle
            // 
            this.controllerTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.controllerTitle.Location = new System.Drawing.Point(3, 0);
            this.controllerTitle.Name = "controllerTitle";
            this.controllerTitle.Size = new System.Drawing.Size(972, 33);
            this.controllerTitle.TabIndex = 0;
            this.controllerTitle.Text = "Light controller connection";
            this.controllerTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // controllerSubtitle
            // 
            this.controllerSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(181)))), ((int)(((byte)(202)))));
            this.controllerSubtitle.Location = new System.Drawing.Point(3, 33);
            this.controllerSubtitle.Name = "controllerSubtitle";
            this.controllerSubtitle.Size = new System.Drawing.Size(972, 26);
            this.controllerSubtitle.TabIndex = 1;
            this.controllerSubtitle.Text = "Edit the IP address and port, then test the connection.";
            // 
            // controllerBody
            // 
            this.controllerBody.ColumnCount = 1;
            this.controllerBody.Controls.Add(this.controllerDeviceGroup, 0, 0);
            this.controllerBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerBody.Location = new System.Drawing.Point(0, 59);
            this.controllerBody.Margin = new System.Windows.Forms.Padding(0);
            this.controllerBody.Name = "controllerBody";
            this.controllerBody.RowCount = 2;
            this.controllerBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 244F));
            this.controllerBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controllerBody.Size = new System.Drawing.Size(978, 463);
            this.controllerBody.TabIndex = 1;
            // 
            // controllerDeviceGroup
            // 
            this.controllerDeviceGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.controllerDeviceGroup.ColumnCount = 1;
            this.controllerDeviceGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controllerDeviceGroup.Controls.Add(this.controllerDeviceGroupTitle, 0, 0);
            this.controllerDeviceGroup.Controls.Add(this.controllerFields, 0, 1);
            this.controllerDeviceGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerDeviceGroup.Location = new System.Drawing.Point(3, 3);
            this.controllerDeviceGroup.Name = "controllerDeviceGroup";
            this.controllerDeviceGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.controllerDeviceGroup.RowCount = 2;
            this.controllerDeviceGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.controllerDeviceGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controllerDeviceGroup.Size = new System.Drawing.Size(972, 238);
            this.controllerDeviceGroup.TabIndex = 0;
            // 
            // controllerDeviceGroupTitle
            // 
            this.controllerDeviceGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerDeviceGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.controllerDeviceGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.controllerDeviceGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.controllerDeviceGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.controllerDeviceGroupTitle.Name = "controllerDeviceGroupTitle";
            this.controllerDeviceGroupTitle.Size = new System.Drawing.Size(942, 28);
            this.controllerDeviceGroupTitle.TabIndex = 0;
            this.controllerDeviceGroupTitle.Text = "Controller endpoint";
            this.controllerDeviceGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // controllerFields
            // 
            this.controllerFields.ColumnCount = 2;
            this.controllerFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.controllerFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.controllerFields.Controls.Add(this.controllerDeviceField, 0, 0);
            this.controllerFields.Controls.Add(this.controllerIpAddressField, 0, 1);
            this.controllerFields.Controls.Add(this.controllerPortField, 1, 1);
            this.controllerFields.Controls.Add(this.controllerStatusField, 0, 2);
            this.controllerFields.Controls.Add(this.controllerTestButton, 1, 2);
            this.controllerFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerFields.Location = new System.Drawing.Point(15, 37);
            this.controllerFields.Margin = new System.Windows.Forms.Padding(0);
            this.controllerFields.Name = "controllerFields";
            this.controllerFields.RowCount = 3;
            this.controllerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.controllerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.controllerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.controllerFields.Size = new System.Drawing.Size(942, 189);
            this.controllerFields.TabIndex = 0;
            // 
            // controllerDeviceField
            // 
            this.controllerDeviceField.ColumnCount = 1;
            this.controllerFields.SetColumnSpan(this.controllerDeviceField, 2);
            this.controllerDeviceField.Controls.Add(this.controllerDeviceLabel, 0, 0);
            this.controllerDeviceField.Controls.Add(this.controllerDevice, 0, 1);
            this.controllerDeviceField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerDeviceField.Location = new System.Drawing.Point(3, 3);
            this.controllerDeviceField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.controllerDeviceField.Name = "controllerDeviceField";
            this.controllerDeviceField.RowCount = 2;
            this.controllerDeviceField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.controllerDeviceField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controllerDeviceField.Size = new System.Drawing.Size(932, 56);
            this.controllerDeviceField.TabIndex = 0;
            // 
            // controllerDeviceLabel
            // 
            this.controllerDeviceLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerDeviceLabel.Location = new System.Drawing.Point(0, 0);
            this.controllerDeviceLabel.Margin = new System.Windows.Forms.Padding(0);
            this.controllerDeviceLabel.Name = "controllerDeviceLabel";
            this.controllerDeviceLabel.Size = new System.Drawing.Size(932, 21);
            this.controllerDeviceLabel.TabIndex = 0;
            this.controllerDeviceLabel.Text = "Device";
            this.controllerDeviceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // controllerDevice
            // 
            this.controllerDevice.AccessibleName = "Device";
            this.controllerDevice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.controllerDevice.Dock = System.Windows.Forms.DockStyle.Top;
            this.controllerDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.controllerDevice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.controllerDevice.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.controllerDevice.Location = new System.Drawing.Point(0, 21);
            this.controllerDevice.Margin = new System.Windows.Forms.Padding(0);
            this.controllerDevice.Name = "controllerDevice";
            this.controllerDevice.Size = new System.Drawing.Size(932, 23);
            this.controllerDevice.TabIndex = 1;
            // 
            // controllerIpAddressField
            // 
            this.controllerIpAddressField.ColumnCount = 1;
            this.controllerIpAddressField.Controls.Add(this.controllerIpAddressLabel, 0, 0);
            this.controllerIpAddressField.Controls.Add(this.controllerIpAddress, 0, 1);
            this.controllerIpAddressField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerIpAddressField.Location = new System.Drawing.Point(3, 65);
            this.controllerIpAddressField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.controllerIpAddressField.Name = "controllerIpAddressField";
            this.controllerIpAddressField.RowCount = 2;
            this.controllerIpAddressField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.controllerIpAddressField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controllerIpAddressField.Size = new System.Drawing.Size(649, 56);
            this.controllerIpAddressField.TabIndex = 1;
            // 
            // controllerIpAddressLabel
            // 
            this.controllerIpAddressLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerIpAddressLabel.Location = new System.Drawing.Point(0, 0);
            this.controllerIpAddressLabel.Margin = new System.Windows.Forms.Padding(0);
            this.controllerIpAddressLabel.Name = "controllerIpAddressLabel";
            this.controllerIpAddressLabel.Size = new System.Drawing.Size(649, 21);
            this.controllerIpAddressLabel.TabIndex = 0;
            this.controllerIpAddressLabel.Text = "IP address";
            this.controllerIpAddressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // controllerIpAddress
            // 
            this.controllerIpAddress.AccessibleName = "IP address";
            this.controllerIpAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.controllerIpAddress.Dock = System.Windows.Forms.DockStyle.Top;
            this.controllerIpAddress.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.controllerIpAddress.Location = new System.Drawing.Point(0, 21);
            this.controllerIpAddress.Margin = new System.Windows.Forms.Padding(0);
            this.controllerIpAddress.MaxLength = 64;
            this.controllerIpAddress.Name = "controllerIpAddress";
            this.controllerIpAddress.Size = new System.Drawing.Size(649, 23);
            this.controllerIpAddress.TabIndex = 1;
            // 
            // controllerPortField
            // 
            this.controllerPortField.ColumnCount = 1;
            this.controllerPortField.Controls.Add(this.controllerPortLabel, 0, 0);
            this.controllerPortField.Controls.Add(this.controllerPort, 0, 1);
            this.controllerPortField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerPortField.Location = new System.Drawing.Point(662, 65);
            this.controllerPortField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.controllerPortField.Name = "controllerPortField";
            this.controllerPortField.RowCount = 2;
            this.controllerPortField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.controllerPortField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controllerPortField.Size = new System.Drawing.Size(273, 56);
            this.controllerPortField.TabIndex = 2;
            // 
            // controllerPortLabel
            // 
            this.controllerPortLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerPortLabel.Location = new System.Drawing.Point(0, 0);
            this.controllerPortLabel.Margin = new System.Windows.Forms.Padding(0);
            this.controllerPortLabel.Name = "controllerPortLabel";
            this.controllerPortLabel.Size = new System.Drawing.Size(273, 21);
            this.controllerPortLabel.TabIndex = 0;
            this.controllerPortLabel.Text = "Port";
            this.controllerPortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // controllerPort
            // 
            this.controllerPort.AccessibleName = "Port";
            this.controllerPort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.controllerPort.Dock = System.Windows.Forms.DockStyle.Top;
            this.controllerPort.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.controllerPort.Location = new System.Drawing.Point(0, 21);
            this.controllerPort.Margin = new System.Windows.Forms.Padding(0);
            this.controllerPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.controllerPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.controllerPort.Name = "controllerPort";
            this.controllerPort.Size = new System.Drawing.Size(273, 23);
            this.controllerPort.TabIndex = 1;
            this.controllerPort.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // controllerStatusField
            // 
            this.controllerStatusField.ColumnCount = 1;
            this.controllerStatusField.Controls.Add(this.controllerStatusLabel, 0, 0);
            this.controllerStatusField.Controls.Add(this.controllerStatus, 0, 1);
            this.controllerStatusField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerStatusField.Location = new System.Drawing.Point(3, 127);
            this.controllerStatusField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.controllerStatusField.Name = "controllerStatusField";
            this.controllerStatusField.RowCount = 2;
            this.controllerStatusField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.controllerStatusField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controllerStatusField.Size = new System.Drawing.Size(649, 59);
            this.controllerStatusField.TabIndex = 3;
            // 
            // controllerStatusLabel
            // 
            this.controllerStatusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controllerStatusLabel.Location = new System.Drawing.Point(0, 0);
            this.controllerStatusLabel.Margin = new System.Windows.Forms.Padding(0);
            this.controllerStatusLabel.Name = "controllerStatusLabel";
            this.controllerStatusLabel.Size = new System.Drawing.Size(649, 21);
            this.controllerStatusLabel.TabIndex = 0;
            this.controllerStatusLabel.Text = "Connection status";
            this.controllerStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // controllerStatus
            // 
            this.controllerStatus.AccessibleName = "Connection status";
            this.controllerStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.controllerStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(181)))), ((int)(((byte)(202)))));
            this.controllerStatus.Location = new System.Drawing.Point(0, 21);
            this.controllerStatus.Margin = new System.Windows.Forms.Padding(0);
            this.controllerStatus.Name = "controllerStatus";
            this.controllerStatus.Size = new System.Drawing.Size(649, 23);
            this.controllerStatus.TabIndex = 1;
            this.controllerStatus.Text = "Not tested";
            this.controllerStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // controllerTestButton
            // 
            this.controllerTestButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.controllerTestButton.AutoSize = true;
            this.controllerTestButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.controllerTestButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.controllerTestButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.controllerTestButton.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.controllerTestButton.Location = new System.Drawing.Point(825, 141);
            this.controllerTestButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.controllerTestButton.Name = "controllerTestButton";
            this.controllerTestButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.controllerTestButton.Size = new System.Drawing.Size(114, 31);
            this.controllerTestButton.TabIndex = 4;
            this.controllerTestButton.Text = "Test connection";
            this.controllerTestButton.UseVisualStyleBackColor = false;
            // 
            // toolResultPage
            // 
            this.toolResultPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(20)))), ((int)(((byte)(29)))));
            this.toolResultPage.Controls.Add(this.toolResultLayout);
            this.toolResultPage.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.toolResultPage.Location = new System.Drawing.Point(4, 40);
            this.toolResultPage.Name = "toolResultPage";
            this.toolResultPage.Padding = new System.Windows.Forms.Padding(12);
            this.toolResultPage.Size = new System.Drawing.Size(1002, 546);
            this.toolResultPage.TabIndex = 3;
            this.toolResultPage.Text = "Tool Result";
            // 
            // toolResultLayout
            // 
            this.toolResultLayout.ColumnCount = 1;
            this.toolResultLayout.Controls.Add(this.toolResultHeading, 0, 0);
            this.toolResultLayout.Controls.Add(this.toolBody, 0, 1);
            this.toolResultLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolResultLayout.Location = new System.Drawing.Point(12, 12);
            this.toolResultLayout.Margin = new System.Windows.Forms.Padding(0);
            this.toolResultLayout.Name = "toolResultLayout";
            this.toolResultLayout.RowCount = 2;
            this.toolResultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 59F));
            this.toolResultLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolResultLayout.Size = new System.Drawing.Size(978, 522);
            this.toolResultLayout.TabIndex = 0;
            // 
            // toolResultHeading
            // 
            this.toolResultHeading.ColumnCount = 1;
            this.toolResultHeading.Controls.Add(this.toolResultTitle, 0, 0);
            this.toolResultHeading.Controls.Add(this.toolResultSubtitle, 0, 1);
            this.toolResultHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolResultHeading.Location = new System.Drawing.Point(0, 0);
            this.toolResultHeading.Margin = new System.Windows.Forms.Padding(0);
            this.toolResultHeading.Name = "toolResultHeading";
            this.toolResultHeading.RowCount = 2;
            this.toolResultHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.toolResultHeading.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.toolResultHeading.Size = new System.Drawing.Size(978, 59);
            this.toolResultHeading.TabIndex = 0;
            // 
            // toolResultTitle
            // 
            this.toolResultTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolResultTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.toolResultTitle.Location = new System.Drawing.Point(3, 0);
            this.toolResultTitle.Name = "toolResultTitle";
            this.toolResultTitle.Size = new System.Drawing.Size(972, 33);
            this.toolResultTitle.TabIndex = 0;
            this.toolResultTitle.Text = "Tool Result";
            this.toolResultTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolResultSubtitle
            // 
            this.toolResultSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolResultSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(181)))), ((int)(((byte)(202)))));
            this.toolResultSubtitle.Location = new System.Drawing.Point(3, 33);
            this.toolResultSubtitle.Name = "toolResultSubtitle";
            this.toolResultSubtitle.Size = new System.Drawing.Size(972, 26);
            this.toolResultSubtitle.TabIndex = 1;
            this.toolResultSubtitle.Text = "Choose a solution and a tool to configure its result columns.";
            // 
            // toolBody
            // 
            this.toolBody.ColumnCount = 1;
            this.toolBody.Controls.Add(this.toolVisionViewField, 0, 0);
            this.toolBody.Controls.Add(this.toolSplit, 0, 1);
            this.toolBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolBody.Location = new System.Drawing.Point(0, 59);
            this.toolBody.Margin = new System.Windows.Forms.Padding(0);
            this.toolBody.Name = "toolBody";
            this.toolBody.RowCount = 2;
            this.toolBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 57F));
            this.toolBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolBody.Size = new System.Drawing.Size(978, 463);
            this.toolBody.TabIndex = 1;
            // 
            // toolVisionViewField
            // 
            this.toolVisionViewField.ColumnCount = 1;
            this.toolVisionViewField.Controls.Add(this.toolVisionViewLabel, 0, 0);
            this.toolVisionViewField.Controls.Add(this.toolVisionView, 0, 1);
            this.toolVisionViewField.Dock = System.Windows.Forms.DockStyle.Left;
            this.toolVisionViewField.Location = new System.Drawing.Point(3, 3);
            this.toolVisionViewField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.toolVisionViewField.Name = "toolVisionViewField";
            this.toolVisionViewField.RowCount = 2;
            this.toolVisionViewField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.toolVisionViewField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolVisionViewField.Size = new System.Drawing.Size(300, 51);
            this.toolVisionViewField.TabIndex = 0;
            // 
            // toolVisionViewLabel
            // 
            this.toolVisionViewLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolVisionViewLabel.Location = new System.Drawing.Point(0, 0);
            this.toolVisionViewLabel.Margin = new System.Windows.Forms.Padding(0);
            this.toolVisionViewLabel.Name = "toolVisionViewLabel";
            this.toolVisionViewLabel.Size = new System.Drawing.Size(300, 21);
            this.toolVisionViewLabel.TabIndex = 0;
            this.toolVisionViewLabel.Text = "VisionView";
            this.toolVisionViewLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolVisionView
            // 
            this.toolVisionView.AccessibleName = "VisionView";
            this.toolVisionView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.toolVisionView.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolVisionView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.toolVisionView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.toolVisionView.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.toolVisionView.Location = new System.Drawing.Point(0, 21);
            this.toolVisionView.Margin = new System.Windows.Forms.Padding(0);
            this.toolVisionView.Name = "toolVisionView";
            this.toolVisionView.Size = new System.Drawing.Size(300, 23);
            this.toolVisionView.TabIndex = 1;
            // 
            // toolSplit
            // 
            this.toolSplit.ColumnCount = 2;
            this.toolSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.toolSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72F));
            this.toolSplit.Controls.Add(this.toolListGroup, 0, 0);
            this.toolSplit.Controls.Add(this.toolDetails, 1, 0);
            this.toolSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolSplit.Location = new System.Drawing.Point(0, 57);
            this.toolSplit.Margin = new System.Windows.Forms.Padding(0);
            this.toolSplit.Name = "toolSplit";
            this.toolSplit.RowCount = 1;
            this.toolSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolSplit.Size = new System.Drawing.Size(978, 406);
            this.toolSplit.TabIndex = 1;
            // 
            // toolListGroup
            // 
            this.toolListGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.toolListGroup.ColumnCount = 2;
            this.toolListGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolListGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.toolListGroup.Controls.Add(this.toolListGroupTitle, 0, 0);
            this.toolListGroup.Controls.Add(this.toolListLayout, 0, 1);
            this.toolListGroup.Controls.Add(this.addToolButton, 1, 0);
            this.toolListGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolListGroup.Location = new System.Drawing.Point(0, 0);
            this.toolListGroup.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.toolListGroup.Name = "toolListGroup";
            this.toolListGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.toolListGroup.RowCount = 2;
            this.toolListGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.toolListGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolListGroup.Size = new System.Drawing.Size(261, 406);
            this.toolListGroup.TabIndex = 0;
            // 
            // toolListGroupTitle
            // 
            this.toolListGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolListGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.toolListGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.toolListGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.toolListGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.toolListGroupTitle.Name = "toolListGroupTitle";
            this.toolListGroupTitle.Size = new System.Drawing.Size(143, 40);
            this.toolListGroupTitle.TabIndex = 0;
            this.toolListGroupTitle.Text = "Tools";
            this.toolListGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolListLayout
            // 
            this.toolListLayout.ColumnCount = 1;
            this.toolListGroup.SetColumnSpan(this.toolListLayout, 2);
            this.toolListLayout.Controls.Add(this.toolList, 0, 0);
            this.toolListLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolListLayout.Location = new System.Drawing.Point(15, 49);
            this.toolListLayout.Margin = new System.Windows.Forms.Padding(0);
            this.toolListLayout.Name = "toolListLayout";
            this.toolListLayout.RowCount = 1;
            this.toolListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolListLayout.Size = new System.Drawing.Size(231, 345);
            this.toolListLayout.TabIndex = 0;
            // 
            // toolList
            // 
            this.toolList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.toolList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.toolList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolList.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toolList.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.toolList.HorizontalScrollbar = true;
            this.toolList.IntegralHeight = false;
            this.toolList.ItemHeight = 17;
            this.toolList.Location = new System.Drawing.Point(3, 3);
            this.toolList.Name = "toolList";
            this.toolList.Size = new System.Drawing.Size(228, 339);
            this.toolList.TabIndex = 1;
            // 
            // addToolButton
            // 
            this.addToolButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.addToolButton.AutoSize = true;
            this.addToolButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(188)))), ((int)(((byte)(180)))));
            this.addToolButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(188)))), ((int)(((byte)(180)))));
            this.addToolButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addToolButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(23)))), ((int)(((byte)(28)))));
            this.addToolButton.Location = new System.Drawing.Point(161, 13);
            this.addToolButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.addToolButton.Name = "addToolButton";
            this.addToolButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.addToolButton.Size = new System.Drawing.Size(82, 31);
            this.addToolButton.TabIndex = 0;
            this.addToolButton.Text = "Add tool";
            this.addToolButton.UseVisualStyleBackColor = false;
            // 
            // toolDetails
            // 
            this.toolDetails.ColumnCount = 1;
            this.toolDetails.Controls.Add(this.toolDetailGroup, 0, 0);
            this.toolDetails.Controls.Add(this.columnsGroup, 0, 1);
            this.toolDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolDetails.Location = new System.Drawing.Point(273, 0);
            this.toolDetails.Margin = new System.Windows.Forms.Padding(0);
            this.toolDetails.Name = "toolDetails";
            this.toolDetails.RowCount = 2;
            this.toolDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.toolDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolDetails.Size = new System.Drawing.Size(705, 406);
            this.toolDetails.TabIndex = 1;
            // 
            // toolDetailGroup
            // 
            this.toolDetailGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.toolDetailGroup.ColumnCount = 2;
            this.toolDetailGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolDetailGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.toolDetailGroup.Controls.Add(this.toolDetailGroupTitle, 0, 0);
            this.toolDetailGroup.Controls.Add(this.toolNameLayout, 0, 1);
            this.toolDetailGroup.Controls.Add(this.deleteToolButton, 1, 0);
            this.toolDetailGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolDetailGroup.Location = new System.Drawing.Point(3, 3);
            this.toolDetailGroup.Name = "toolDetailGroup";
            this.toolDetailGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.toolDetailGroup.RowCount = 2;
            this.toolDetailGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.toolDetailGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolDetailGroup.Size = new System.Drawing.Size(699, 98);
            this.toolDetailGroup.TabIndex = 0;
            // 
            // toolDetailGroupTitle
            // 
            this.toolDetailGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolDetailGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.toolDetailGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.toolDetailGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.toolDetailGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.toolDetailGroupTitle.Name = "toolDetailGroupTitle";
            this.toolDetailGroupTitle.Size = new System.Drawing.Size(575, 40);
            this.toolDetailGroupTitle.TabIndex = 0;
            this.toolDetailGroupTitle.Text = "Tool details";
            this.toolDetailGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolNameLayout
            // 
            this.toolNameLayout.ColumnCount = 1;
            this.toolDetailGroup.SetColumnSpan(this.toolNameLayout, 2);
            this.toolNameLayout.Controls.Add(this.toolNameField, 0, 0);
            this.toolNameLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolNameLayout.Location = new System.Drawing.Point(15, 49);
            this.toolNameLayout.Margin = new System.Windows.Forms.Padding(0);
            this.toolNameLayout.Name = "toolNameLayout";
            this.toolNameLayout.RowCount = 1;
            this.toolNameLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolNameLayout.Size = new System.Drawing.Size(669, 37);
            this.toolNameLayout.TabIndex = 0;
            // 
            // toolNameField
            // 
            this.toolNameField.ColumnCount = 1;
            this.toolNameField.Controls.Add(this.toolNameLabel, 0, 0);
            this.toolNameField.Controls.Add(this.toolName, 0, 1);
            this.toolNameField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolNameField.Location = new System.Drawing.Point(3, 3);
            this.toolNameField.Margin = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.toolNameField.Name = "toolNameField";
            this.toolNameField.RowCount = 2;
            this.toolNameField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.toolNameField.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolNameField.Size = new System.Drawing.Size(659, 31);
            this.toolNameField.TabIndex = 1;
            // 
            // toolNameLabel
            // 
            this.toolNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolNameLabel.Location = new System.Drawing.Point(0, 0);
            this.toolNameLabel.Margin = new System.Windows.Forms.Padding(0);
            this.toolNameLabel.Name = "toolNameLabel";
            this.toolNameLabel.Size = new System.Drawing.Size(659, 21);
            this.toolNameLabel.TabIndex = 0;
            this.toolNameLabel.Text = "Tool Result";
            this.toolNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolName
            // 
            this.toolName.AccessibleName = "Tool Result";
            this.toolName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(26)))), ((int)(((byte)(38)))));
            this.toolName.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.toolName.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.toolName.Location = new System.Drawing.Point(0, 21);
            this.toolName.Margin = new System.Windows.Forms.Padding(0);
            this.toolName.Name = "toolName";
            this.toolName.Size = new System.Drawing.Size(659, 23);
            this.toolName.TabIndex = 1;
            // 
            // deleteToolButton
            // 
            this.deleteToolButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.deleteToolButton.AutoSize = true;
            this.deleteToolButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.deleteToolButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.deleteToolButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteToolButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(166)))), ((int)(((byte)(161)))));
            this.deleteToolButton.Location = new System.Drawing.Point(593, 13);
            this.deleteToolButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.deleteToolButton.Name = "deleteToolButton";
            this.deleteToolButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.deleteToolButton.Size = new System.Drawing.Size(88, 31);
            this.deleteToolButton.TabIndex = 0;
            this.deleteToolButton.Text = "Delete tool";
            this.deleteToolButton.UseVisualStyleBackColor = false;
            // 
            // columnsGroup
            // 
            this.columnsGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.columnsGroup.ColumnCount = 2;
            this.columnsGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.columnsGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.columnsGroup.Controls.Add(this.columnsGroupTitle, 0, 0);
            this.columnsGroup.Controls.Add(this.columnsLayout, 0, 1);
            this.columnsGroup.Controls.Add(this.addColumnButton, 1, 0);
            this.columnsGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnsGroup.Location = new System.Drawing.Point(3, 107);
            this.columnsGroup.Name = "columnsGroup";
            this.columnsGroup.Padding = new System.Windows.Forms.Padding(15, 9, 15, 12);
            this.columnsGroup.RowCount = 2;
            this.columnsGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.columnsGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.columnsGroup.Size = new System.Drawing.Size(699, 296);
            this.columnsGroup.TabIndex = 1;
            // 
            // columnsGroupTitle
            // 
            this.columnsGroupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnsGroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.columnsGroupTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.columnsGroupTitle.Location = new System.Drawing.Point(15, 9);
            this.columnsGroupTitle.Margin = new System.Windows.Forms.Padding(0);
            this.columnsGroupTitle.Name = "columnsGroupTitle";
            this.columnsGroupTitle.Size = new System.Drawing.Size(566, 40);
            this.columnsGroupTitle.TabIndex = 0;
            this.columnsGroupTitle.Text = "Result columns";
            this.columnsGroupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // columnsLayout
            // 
            this.columnsLayout.ColumnCount = 1;
            this.columnsGroup.SetColumnSpan(this.columnsLayout, 2);
            this.columnsLayout.Controls.Add(this.columnScroll, 0, 0);
            this.columnsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnsLayout.Location = new System.Drawing.Point(15, 49);
            this.columnsLayout.Margin = new System.Windows.Forms.Padding(0);
            this.columnsLayout.Name = "columnsLayout";
            this.columnsLayout.RowCount = 1;
            this.columnsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.columnsLayout.Size = new System.Drawing.Size(669, 235);
            this.columnsLayout.TabIndex = 0;
            // 
            // columnScroll
            // 
            this.columnScroll.AutoScroll = true;
            this.columnScroll.Controls.Add(this.columnRows);
            this.columnScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnScroll.Location = new System.Drawing.Point(3, 3);
            this.columnScroll.Name = "columnScroll";
            this.columnScroll.Size = new System.Drawing.Size(663, 229);
            this.columnScroll.TabIndex = 1;
            // 
            // columnRows
            // 
            this.columnRows.AutoSize = true;
            this.columnRows.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.columnRows.ColumnCount = 1;
            this.columnRows.Dock = System.Windows.Forms.DockStyle.Top;
            this.columnRows.Location = new System.Drawing.Point(0, 0);
            this.columnRows.Margin = new System.Windows.Forms.Padding(0);
            this.columnRows.Name = "columnRows";
            this.columnRows.RowCount = 1;
            this.columnRows.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.columnRows.Size = new System.Drawing.Size(663, 0);
            this.columnRows.TabIndex = 0;
            // 
            // addColumnButton
            // 
            this.addColumnButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.addColumnButton.AutoSize = true;
            this.addColumnButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.addColumnButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.addColumnButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addColumnButton.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.addColumnButton.Location = new System.Drawing.Point(584, 13);
            this.addColumnButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.addColumnButton.Name = "addColumnButton";
            this.addColumnButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.addColumnButton.Size = new System.Drawing.Size(97, 31);
            this.addColumnButton.TabIndex = 0;
            this.addColumnButton.Text = "Add column";
            this.addColumnButton.UseVisualStyleBackColor = false;
            // 
            // settingsFooter
            // 
            this.settingsFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.settingsFooter.ColumnCount = 3;
            this.settingsFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.settingsFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.settingsFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.settingsFooter.Controls.Add(this.settingsStatus, 0, 0);
            this.settingsFooter.Controls.Add(this.closeButton, 1, 0);
            this.settingsFooter.Controls.Add(this.saveButton, 2, 0);
            this.settingsFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsFooter.Location = new System.Drawing.Point(22, 682);
            this.settingsFooter.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.settingsFooter.Name = "settingsFooter";
            this.settingsFooter.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.settingsFooter.RowCount = 1;
            this.settingsFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.settingsFooter.Size = new System.Drawing.Size(1016, 48);
            this.settingsFooter.TabIndex = 2;
            // 
            // settingsStatus
            // 
            this.settingsStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(181)))), ((int)(((byte)(202)))));
            this.settingsStatus.Location = new System.Drawing.Point(15, 0);
            this.settingsStatus.Name = "settingsStatus";
            this.settingsStatus.Size = new System.Drawing.Size(797, 48);
            this.settingsStatus.TabIndex = 0;
            this.settingsStatus.Text = "Loading settings…";
            this.settingsStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // closeButton
            // 
            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.closeButton.AutoSize = true;
            this.closeButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.closeButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(76)))), ((int)(((byte)(96)))));
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.closeButton.Location = new System.Drawing.Point(818, 8);
            this.closeButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.closeButton.Name = "closeButton";
            this.closeButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.closeButton.Size = new System.Drawing.Size(82, 31);
            this.closeButton.TabIndex = 1;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = false;
            // 
            // saveButton
            // 
            this.saveButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.saveButton.AutoSize = true;
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(188)))), ((int)(((byte)(180)))));
            this.saveButton.Enabled = false;
            this.saveButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(188)))), ((int)(((byte)(180)))));
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(23)))), ((int)(((byte)(28)))));
            this.saveButton.Location = new System.Drawing.Point(906, 8);
            this.saveButton.MinimumSize = new System.Drawing.Size(82, 31);
            this.saveButton.Name = "saveButton";
            this.saveButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.saveButton.Size = new System.Drawing.Size(99, 31);
            this.saveButton.TabIndex = 2;
            this.saveButton.Text = "Save settings";
            this.saveButton.UseVisualStyleBackColor = false;
            // 
            // FormSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(20)))), ((int)(((byte)(29)))));
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(1060, 740);
            this.Controls.Add(this.settingsLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.MinimumSize = new System.Drawing.Size(840, 720);
            this.Name = "FormSetting";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VisionViewers — Settings";
            this.settingsLayout.ResumeLayout(false);
            this.settingsHeading.ResumeLayout(false);
            this.settingsTabs.ResumeLayout(false);
            this.visionViewPage.ResumeLayout(false);
            this.solutionLayout.ResumeLayout(false);
            this.solutionHeading.ResumeLayout(false);
            this.solutionSplit.ResumeLayout(false);
            this.solutionListGroup.ResumeLayout(false);
            this.solutionListGroup.PerformLayout();
            this.solutionListLayout.ResumeLayout(false);
            this.visionViewDetails.ResumeLayout(false);
            this.solutionDetailGroup.ResumeLayout(false);
            this.solutionDetailGroup.PerformLayout();
            this.solutionDetailLayout.ResumeLayout(false);
            this.solutionFields.ResumeLayout(false);
            this.solutionNameField.ResumeLayout(false);
            this.solutionNameField.PerformLayout();
            this.visionViewFlowField.ResumeLayout(false);
            this.solutionPlcField.ResumeLayout(false);
            this.solutionControllerField.ResumeLayout(false);
            this.solutionTriggerField.ResumeLayout(false);
            this.solutionTriggerField.PerformLayout();
            this.plcMappingGroup.ResumeLayout(false);
            this.plcMappingGroup.PerformLayout();
            this.plcMappingLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.plcMappings)).EndInit();
            this.lightMappingGroup.ResumeLayout(false);
            this.lightFields.ResumeLayout(false);
            this.lightFields.PerformLayout();
            this.lightMappingComField.ResumeLayout(false);
            this.lightMappingComField.PerformLayout();
            this.lightMappingValueField.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lightMappingValue)).EndInit();
            this.plcPage.ResumeLayout(false);
            this.plcLayout.ResumeLayout(false);
            this.plcHeading.ResumeLayout(false);
            this.plcBody.ResumeLayout(false);
            this.plcDeviceGroup.ResumeLayout(false);
            this.plcFields.ResumeLayout(false);
            this.plcFields.PerformLayout();
            this.plcDeviceField.ResumeLayout(false);
            this.plcIpAddressField.ResumeLayout(false);
            this.plcIpAddressField.PerformLayout();
            this.plcPortField.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.plcPort)).EndInit();
            this.plcStatusField.ResumeLayout(false);
            this.controllerPage.ResumeLayout(false);
            this.controllerLayout.ResumeLayout(false);
            this.controllerHeading.ResumeLayout(false);
            this.controllerBody.ResumeLayout(false);
            this.controllerDeviceGroup.ResumeLayout(false);
            this.controllerFields.ResumeLayout(false);
            this.controllerFields.PerformLayout();
            this.controllerDeviceField.ResumeLayout(false);
            this.controllerIpAddressField.ResumeLayout(false);
            this.controllerIpAddressField.PerformLayout();
            this.controllerPortField.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.controllerPort)).EndInit();
            this.controllerStatusField.ResumeLayout(false);
            this.toolResultPage.ResumeLayout(false);
            this.toolResultLayout.ResumeLayout(false);
            this.toolResultHeading.ResumeLayout(false);
            this.toolBody.ResumeLayout(false);
            this.toolVisionViewField.ResumeLayout(false);
            this.toolSplit.ResumeLayout(false);
            this.toolListGroup.ResumeLayout(false);
            this.toolListGroup.PerformLayout();
            this.toolListLayout.ResumeLayout(false);
            this.toolDetails.ResumeLayout(false);
            this.toolDetailGroup.ResumeLayout(false);
            this.toolDetailGroup.PerformLayout();
            this.toolNameLayout.ResumeLayout(false);
            this.toolNameField.ResumeLayout(false);
            this.columnsGroup.ResumeLayout(false);
            this.columnsGroup.PerformLayout();
            this.columnsLayout.ResumeLayout(false);
            this.columnScroll.ResumeLayout(false);
            this.columnScroll.PerformLayout();
            this.settingsFooter.ResumeLayout(false);
            this.settingsFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        private TableLayoutPanel settingsLayout;
        private TableLayoutPanel settingsHeading;
        private Label settingsTitle;
        private Label settingsSubtitle;
        private SettingsTabControl settingsTabs;
        private TabPage visionViewPage;
        private TableLayoutPanel solutionLayout;
        private TableLayoutPanel solutionHeading;
        private Label solutionTitle;
        private Label solutionSubtitle;
        private TableLayoutPanel solutionSplit;
        private Button addVisionViewButton;
        private ListBox visionViewList;
        private TableLayoutPanel solutionListLayout;
        private TableLayoutPanel solutionListGroup;
        private Label solutionListGroupTitle;
        private TableLayoutPanel visionViewDetails;
        private TableLayoutPanel solutionFields;
        private TableLayoutPanel solutionTriggerField;
        private Label solutionTriggerLabel;
        private TextBox visionViewTriggerAddress;
        private TextBox visionViewName;
        private ComboBox visionViewFlow;
        private ComboBox visionViewPlc;
        private ComboBox visionViewController;
        private TableLayoutPanel solutionNameField;
        private Label solutionNameLabel;
        private TableLayoutPanel visionViewFlowField;
        private Label visionViewFlowLabel;
        private TableLayoutPanel solutionPlcField;
        private Label solutionPlcLabel;
        private TableLayoutPanel solutionControllerField;
        private Label solutionControllerLabel;
        private Button deleteVisionViewButton;
        private TableLayoutPanel solutionDetailLayout;
        private TableLayoutPanel solutionDetailGroup;
        private Label solutionDetailGroupTitle;
        private DataGridView plcMappings;
        private DataGridViewTextBoxColumn registerColumn;
        private DataGridViewComboBoxColumn accessTypeColumn;
        private DataGridViewComboBoxColumn columnNameColumn;
        private DataGridViewButtonColumn mappingDeleteColumn;
        private Button addRegisterButton;
        private TableLayoutPanel plcMappingLayout;
        private TableLayoutPanel plcMappingGroup;
        private Label plcMappingGroupTitle;
        private TableLayoutPanel lightFields;
        private TextBox lightMappingCom;
        private TableLayoutPanel lightMappingComField;
        private Label lightMappingComLabel;
        private NumericUpDown lightMappingValue;
        private TableLayoutPanel lightMappingValueField;
        private Label lightMappingValueLabel;
        private Button editLightMappingButton;
        private Button deleteLightMappingButton;
        private TableLayoutPanel lightMappingGroup;
        private Label lightMappingGroupTitle;
        private TabPage plcPage;
        private TableLayoutPanel plcLayout;
        private TableLayoutPanel plcHeading;
        private Label plcTitle;
        private Label plcSubtitle;
        private TableLayoutPanel plcBody;
        private TableLayoutPanel plcFields;
        private TextBox plcDevice;
        private TableLayoutPanel plcDeviceField;
        private Label plcDeviceLabel;
        private TextBox plcIpAddress;
        private TableLayoutPanel plcIpAddressField;
        private Label plcIpAddressLabel;
        private NumericUpDown plcPort;
        private TableLayoutPanel plcPortField;
        private Label plcPortLabel;
        private Label plcStatus;
        private TableLayoutPanel plcStatusField;
        private Label plcStatusLabel;
        private Button plcTestButton;
        private TableLayoutPanel plcDeviceGroup;
        private Label plcDeviceGroupTitle;
        private TabPage controllerPage;
        private TableLayoutPanel controllerLayout;
        private TableLayoutPanel controllerHeading;
        private Label controllerTitle;
        private Label controllerSubtitle;
        private TableLayoutPanel controllerBody;
        private TableLayoutPanel controllerFields;
        private ComboBox controllerDevice;
        private TableLayoutPanel controllerDeviceField;
        private Label controllerDeviceLabel;
        private TextBox controllerIpAddress;
        private TableLayoutPanel controllerIpAddressField;
        private Label controllerIpAddressLabel;
        private NumericUpDown controllerPort;
        private TableLayoutPanel controllerPortField;
        private Label controllerPortLabel;
        private Label controllerStatus;
        private TableLayoutPanel controllerStatusField;
        private Label controllerStatusLabel;
        private Button controllerTestButton;
        private TableLayoutPanel controllerDeviceGroup;
        private Label controllerDeviceGroupTitle;
        private TabPage toolResultPage;
        private TableLayoutPanel toolResultLayout;
        private TableLayoutPanel toolResultHeading;
        private Label toolResultTitle;
        private Label toolResultSubtitle;
        private TableLayoutPanel toolBody;
        private ComboBox toolVisionView;
        private TableLayoutPanel toolVisionViewField;
        private Label toolVisionViewLabel;
        private TableLayoutPanel toolSplit;
        private Button addToolButton;
        private ListBox toolList;
        private TableLayoutPanel toolListLayout;
        private TableLayoutPanel toolListGroup;
        private Label toolListGroupTitle;
        private TableLayoutPanel toolDetails;
        private Button deleteToolButton;
        private ComboBox toolName;
        private TableLayoutPanel toolNameField;
        private Label toolNameLabel;
        private TableLayoutPanel toolNameLayout;
        private TableLayoutPanel toolDetailGroup;
        private Label toolDetailGroupTitle;
        private TableLayoutPanel columnRows;
        private Panel columnScroll;
        private Button addColumnButton;
        private TableLayoutPanel columnsLayout;
        private TableLayoutPanel columnsGroup;
        private Label columnsGroupTitle;
        private TableLayoutPanel settingsFooter;
        private Label settingsStatus;
        private Button closeButton;
        private Button saveButton;

        private static TableLayoutPanel CreateColumnRow(out TextBox order, out TextBox name, out ComboBox output, out Button delete)
        {
            var row = CreateLayout(4, 1);
            row.Height = 54;
            row.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            order = Input("columnOrder", 10);
            name = Input("columnName");
            output = new ComboBox
            {
                Name = "columnOutput", DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(18, 26, 38), ForeColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat
            };
            row.Controls.Add(Field("No.", order), 0, 0);
            row.Controls.Add(Field("Column Name", name), 1, 0);
            row.Controls.Add(Field("Vm Output (Full Name)", output), 2, 0);
            delete = ActionButton("Delete", danger: true);
            delete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            delete.Margin = new Padding(3, 20, 3, 3);
            row.Controls.Add(delete, 3, 0);
            return row;
        }

        private static Label CreateColumnHint(string text) => new Label
        {
            AutoSize = true, ForeColor = Color.FromArgb(160, 181, 202), Padding = new Padding(4, 8, 0, 0), Text = text
        };

        private static TableLayoutPanel CreateLayout(int columns, int rows) => new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = columns, RowCount = rows, Margin = Padding.Empty
        };

        private static Control Field(string title, Control input)
        {
            var box = CreateLayout(1, 2);
            box.Margin = new Padding(3, 3, 7, 3);
            box.RowStyles.Add(new RowStyle(SizeType.Absolute, 21));
            box.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            box.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty }, 0, 0);
            input.AccessibleName = title;
            input.Margin = Padding.Empty;
            input.Dock = DockStyle.Top;
            box.Controls.Add(input, 0, 1);
            return box;
        }

        private static TextBox Input(string name, int maxLength = 32767) => new TextBox
        {
            Name = name, MaxLength = maxLength, BackColor = Color.FromArgb(18, 26, 38), ForeColor = Color.WhiteSmoke
        };
        private static Button ActionButton(string caption, bool primary = false, bool danger = false)
        {
            var button = new Button
            {
                Text = caption, AutoSize = true, MinimumSize = new Size(82, 31), Anchor = AnchorStyles.Right,
                Padding = new Padding(6, 0, 6, 0), FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Color.FromArgb(45, 188, 180) : Color.FromArgb(24, 33, 46),
                ForeColor = primary ? Color.FromArgb(8, 23, 28) : danger ? Color.FromArgb(255, 166, 161) : Color.WhiteSmoke
            };
            button.FlatAppearance.BorderColor = primary ? Color.FromArgb(45, 188, 180) : Color.FromArgb(58, 76, 96);
            return button;
        }

    }
}
