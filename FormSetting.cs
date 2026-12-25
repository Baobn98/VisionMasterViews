using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using VisionViewers.Services;
using VisionViewers.Enum;
using static VisionViewers.Services.SettingsEditorService;
using System.Windows.Forms;

namespace VisionViewers
{
    public sealed partial class FormSetting : Form
    {
        private Action RefreshToolChoices;
        private TextBox toolResultNameEditor;
        private ComboBox okNgOutputPicker;
        private TextBox okNgAddressEditor;
        public bool RestartRequested { get; private set; }

        private void BindAppSettings()
        {
            var prefs = AppSettingsService.Read();
            var language = prefs.Language;
            var pendingRestart = false;
            string Localize(string en, string vi, string ko) =>
                language == LanguageType.Vietnamese ? vi : language == LanguageType.Korean ? ko : en;

            var fieldBackground = VisionViewers.StudioTheme.Input;
            var page = new TabPage { BackColor = visionViewPage.BackColor, ForeColor = visionViewPage.ForeColor };
            var sig300Page = new TabPage { BackColor = visionViewPage.BackColor, ForeColor = visionViewPage.ForeColor };
            var sig300Layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(16), AutoScroll = true,
                FlowDirection = FlowDirection.TopDown, WrapContents = false
            };
            var layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(16), AutoScroll = true,
                FlowDirection = FlowDirection.TopDown, WrapContents = false
            };
            var machineIdLabel = new Label { AutoSize = true, Margin = new Padding(3, 3, 3, 3) };
            var machineIdText = new TextBox
            {
                Name = "machineId",
                ReadOnly = true,
                Width = 620,
                TabStop = false,
                BackColor = fieldBackground,
                ForeColor = page.ForeColor
            };
            var copyMachineId = new Button { AutoSize = true, MinimumSize = new Size(130, 31), Padding = new Padding(8, 0, 8, 0) };
            StudioTheme.Button(copyMachineId);
            try { machineIdText.Text = LicenseService.GetMachineId(); }
            catch (Exception ex)
            {
                machineIdText.Text = "Unavailable";
                machineIdText.ForeColor = VisionViewers.StudioTheme.Danger;
                machineIdText.AccessibleDescription = ex.Message;
            }
            var solutionLabel = new Label { AutoSize = true };
            var path = new TextBox
            {
                ReadOnly = true, Width = 620, Text = prefs.SolutionPath, TabStop = false,
                BackColor = fieldBackground, ForeColor = page.ForeColor, Name = "sharedSolutionPath"
            };
            var browse = new Button
            {
                AutoSize = true, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false,
                BackColor = VisionViewers.StudioTheme.Surface, ForeColor = page.ForeColor
            };
            StudioIcons.Set(browse, "folder-open", 14);
            browse.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            var runtime = new Label { AutoSize = true, ForeColor = VisionViewers.StudioTheme.Muted };
            var languageLabel = new Label { AutoSize = true, Margin = new Padding(3, 16, 3, 3) };
            var languages = new[]
            {
                new { Value = LanguageType.English, Label = "English" },
                new { Value = LanguageType.Vietnamese, Label = "Tiếng Việt" },
                new { Value = LanguageType.Korean, Label = "한국어" }
            };
            var languagePicker = new ComboBox
            {
                Name = "appLanguage", DropDownStyle = ComboBoxStyle.DropDownList, Width = 230,
                BackColor = fieldBackground, ForeColor = page.ForeColor, FlatStyle = FlatStyle.Flat,
                DisplayMember = "Label", ValueMember = "Value", DataSource = languages
            };
            var languageStatus = new Label { AutoSize = true, ForeColor = runtime.ForeColor };
            var triggerIntervalLabel = new Label { AutoSize = true, Margin = new Padding(3, 16, 3, 3) };
            var triggerInterval = new NumericUpDown
            {
                Name = "triggerReadIntervalMs", Minimum = 50, Maximum = 600000, Increment = 50,
                Value = Math.Max(50, Math.Min(600000, prefs.TriggerReadIntervalMs)), Width = 230,
                BackColor = fieldBackground, ForeColor = page.ForeColor, ThousandsSeparator = true
            };
            var connectIntervalLabel = new Label { AutoSize = true, Margin = new Padding(3, 16, 3, 3) };
            var connectInterval = new NumericUpDown
            {
                Name = "connectReadIntervalMs", Minimum = 50, Maximum = 600000, Increment = 500,
                Value = Math.Max(50, Math.Min(600000, prefs.ConnectReadIntervalMs)), Width = 230,
                BackColor = fieldBackground, ForeColor = page.ForeColor, ThousandsSeparator = true
            };
            var intervalStatus = new Label { AutoSize = true, ForeColor = runtime.ForeColor };
            var gatewayTitle = new Label { AutoSize = true, Margin = new Padding(3, 18, 3, 3), Font = new Font(Font, FontStyle.Bold) };
            var gatewayEnabled = new CheckBox { AutoSize = true, Checked = _session.Gateway.Enabled };
            var gatewayFields = new Dictionary<string, TextBox>();
            var gatewayFieldLabels = new Dictionary<string, Label>();
            TextBox GatewayInput(string key, string value, bool secret = false)
            {
                var input = new TextBox { Name = "sig300" + key, Width = 620, Text = value ?? "", BackColor = fieldBackground, ForeColor = page.ForeColor, UseSystemPasswordChar = secret, MaxLength = 2048 };
                gatewayFields.Add(key, input);
                var fieldLabel = new Label { AutoSize = true, Margin = new Padding(3, 8, 3, 2) };
                gatewayFieldLabels.Add(key, fieldLabel);
                sig300Layout.Controls.Add(fieldLabel);
                sig300Layout.Controls.Add(input);
                return input;
            }
            var restBase = GatewayInput("RestBaseUrl", _session.Gateway.RestBaseUrl);
            var restPath = GatewayInput("RestPath", _session.Gateway.RestPath);
            var restMethod = GatewayInput("RestMethod", _session.Gateway.RestMethod);
            var restTimeout = GatewayInput("RestTimeoutMs", _session.Gateway.RestTimeoutMs.ToString());
            var restUser = GatewayInput("RestUsername", _session.Gateway.RestUsername);
            var restPass = GatewayInput("RestPassword", _session.Gateway.RestPassword, true);
            var mqttHost = GatewayInput("MqttHost", _session.Gateway.MqttHost);
            var mqttPort = GatewayInput("MqttPort", _session.Gateway.MqttPort.ToString());
            var mqttClient = GatewayInput("MqttClientId", _session.Gateway.MqttClientId);
            var mqttTopic = GatewayInput("MqttTopic", _session.Gateway.MqttTopic);
            var mqttQos = GatewayInput("MqttQos", _session.Gateway.MqttQos.ToString());
            var mqttKeepAlive = GatewayInput("MqttKeepAliveSeconds", _session.Gateway.MqttKeepAliveSeconds.ToString());
            var mqttUser = GatewayInput("MqttUsername", _session.Gateway.MqttUsername);
            var mqttPass = GatewayInput("MqttPassword", _session.Gateway.MqttPassword, true);
            sig300Layout.Controls.AddRange(new Control[] { gatewayTitle, gatewayEnabled });
            sig300Layout.Controls.SetChildIndex(gatewayEnabled, 0);
            sig300Layout.Controls.SetChildIndex(gatewayTitle, 0);
            gatewayTitle.Text = Localize("SIG300 gateway configuration", "Cấu hình gateway SIG300", "SIG300 게이트웨이 설정");
            gatewayEnabled.Text = Localize("Enable gateway configuration", "Bật cấu hình gateway", "게이트웨이 설정 사용");
            gatewayEnabled.CheckedChanged += (_, __) => { _session.Gateway.Enabled = gatewayEnabled.Checked; UpdateDirty(); };
            foreach (var field in gatewayFields)
                field.Value.TextChanged += (_, __) => { UpdateGatewayDraft(gatewayFields); };
            // Inputs are appended in REST then MQTT order; localized accessible labels describe each setting.
            var gatewayLabels = new[]
            {
                new[] { "REST base URL", "URL gốc REST", "REST 기본 URL" }, new[] { "REST path", "Đường dẫn REST", "REST 경로" },
                new[] { "REST method", "Phương thức REST", "REST 메서드" }, new[] { "REST timeout (ms)", "Timeout REST (ms)", "REST 시간 제한 (ms)" },
                new[] { "REST username", "Tên đăng nhập REST", "REST 사용자 이름" }, new[] { "REST password", "Mật khẩu REST", "REST 비밀번호" },
                new[] { "MQTT broker host", "Máy chủ broker MQTT", "MQTT 브로커 호스트" }, new[] { "MQTT port", "Cổng MQTT", "MQTT 포트" },
                new[] { "MQTT client ID", "Client ID MQTT", "MQTT 클라이언트 ID" }, new[] { "MQTT topic", "Topic MQTT", "MQTT 토픽" },
                new[] { "MQTT QoS (0–2)", "MQTT QoS (0–2)", "MQTT QoS (0–2)" }, new[] { "MQTT keep alive (seconds)", "Keep alive MQTT (giây)", "MQTT keep alive (초)" },
                new[] { "MQTT username", "Tên đăng nhập MQTT", "MQTT 사용자 이름" }, new[] { "MQTT password", "Mật khẩu MQTT", "MQTT 비밀번호" }
            };
            for (int i = 0; i < gatewayFields.Count; i++)
            {
                var languageIndex = language == LanguageType.Vietnamese ? 1 : language == LanguageType.Korean ? 2 : 0;
                gatewayFields.ElementAt(i).Value.AccessibleName = gatewayLabels[i][languageIndex];
                gatewayFieldLabels[gatewayFields.ElementAt(i).Key].Text = gatewayLabels[i][languageIndex];
            }
            var logHistoryButton = new Button { AutoSize = true, MinimumSize = new Size(150, 31), Padding = new Padding(8, 0, 8, 0) };
            layout.Controls.AddRange(new Control[] { machineIdLabel, machineIdText, copyMachineId, solutionLabel, path, browse, runtime, languageLabel, languagePicker, languageStatus,
                triggerIntervalLabel, triggerInterval, connectIntervalLabel, connectInterval, intervalStatus, logHistoryButton });
            InitializePlcMultiplierControls(layout);
            plcMultiplierEditor.Value = prefs.PlcResultMultiplier;
            plcMultiplierEditor.ValueChanged += (_, __) =>
            {
                try { AppSettingsService.SavePlcResultMultiplier(plcMultiplierEditor.Value); }
                catch (Exception ex) { ReportFailure("Could not save PLC result multiplier.", ex); }
            };
            page.Controls.Add(layout);
            sig300Page.Controls.Add(sig300Layout);
            settingsTabs.TabPages.Insert(0, page);
            settingsTabs.TabPages.Add(sig300Page);
            languagePicker.SelectedValue = language;

            void RefreshText()
            {
                Text = Localize("HANTEC \u2014 Settings", "HANTEC \u2014 C\u00e0i \u0111\u1eb7t", "HANTEC \u2014 \uc124\uc815");
                page.Text = Localize("General settings", "Cài đặt chung", "일반 설정");
                sig300Page.Text = Localize("SIG300", "SIG300", "SIG300");
                machineIdLabel.Text = "Machine ID";
                machineIdText.AccessibleName = machineIdLabel.Text;
                copyMachineId.Text = Localize("Copy Machine ID", "Sao chép Machine ID", "Machine ID 복사");
                visionViewResetTrigger.Text = Localize("Reset register", "Reset thanh ghi", "레지스터 리셋");
                logHistoryButton.Text = Localize("View system logs", "Xem log hệ thống", "시스템 로그 보기");
                solutionLabel.Text = Localize("Shared Solution for all VisionViews", "Solution dùng chung cho tất cả VisionView", "모든 VisionView에서 공유하는 솔루션");
                path.AccessibleName = solutionLabel.Text;
                browse.Text = Localize("Choose and save Solution (.solw)…", "Chọn và lưu Solution (.solw)…", "솔루션 선택 및 저장 (.solw)…");
                languageLabel.Text = Localize("Language", "Ngôn ngữ", "언어");
                languagePicker.AccessibleName = languageLabel.Text;
                languageStatus.Text = Localize("Language is saved immediately.", "Ngôn ngữ được lưu ngay.", "언어 설정은 즉시 저장됩니다.");
                gatewayTitle.Text = Localize("SIG300 gateway configuration", "Cấu hình gateway SIG300", "SIG300 게이트웨이 설정");
                gatewayEnabled.Text = Localize("Enable gateway configuration", "Bật cấu hình gateway", "게이트웨이 설정 사용");
                var languageIndex = language == LanguageType.Vietnamese ? 1 : language == LanguageType.Korean ? 2 : 0;
                for (int i = 0; i < gatewayFields.Count; i++)
                {
                    var key = gatewayFields.ElementAt(i).Key;
                    gatewayFields[key].AccessibleName = gatewayLabels[i][languageIndex];
                    gatewayFieldLabels[key].Text = gatewayLabels[i][languageIndex];
                }
                triggerIntervalLabel.Text = Localize("PLC trigger polling interval (ms)", "Chu kỳ đọc trigger PLC (ms)", "PLC 트리거 읽기 주기 (ms)");
                connectIntervalLabel.Text = Localize("PLC connection check interval (ms)", "Chu kỳ kiểm tra kết nối PLC (ms)", "PLC 연결 확인 주기 (ms)");
                intervalStatus.Text = Localize("Intervals are saved immediately; trigger timer reads the configured trigger register.",
                    "Chu kỳ được lưu ngay; timer trigger đọc thanh ghi trigger đã cấu hình.", "주기는 즉시 저장되며 트리거 타이머는 설정된 레지스터를 읽습니다.");
                plcMultiplierLabel.Text = Localize("PLC result multiplier (×)", "Hệ số nhân kết quả PLC (×)", "PLC 결과 배율 (×)");
                plcMultiplierEditor.AccessibleName = plcMultiplierLabel.Text;
                plcMultiplierHint.Text = Localize("Saved immediately. All views: result × multiplier → integer part (no rounding). Default: 100.",
                    "Lưu ngay, áp dụng cho tất cả view: kết quả × hệ số → lấy phần nguyên, không làm tròn. Mặc định: 100.",
                    "즉시 저장. 모든 뷰: 결과 × 배율 → 정수 부분 (반올림 없음). 기본값: 100.");
                runtime.Text = pendingRestart
                    ? Localize("Path saved. Restart to apply.", "Đã lưu đường dẫn. Cần khởi động lại để áp dụng.", "경로를 저장했습니다. 적용하려면 앱을 다시 시작하세요.")
                    : VisionRuntime.LoadError != null
                        ? Localize("Could not load Solution: ", "Không thể nạp Solution: ", "솔루션을 불러올 수 없습니다: ") + VisionRuntime.LoadError
                        : string.IsNullOrEmpty(VisionRuntime.ActivePath)
                            ? Localize("No shared Solution is configured.", "Chưa cấu hình Solution chung.", "공유 솔루션이 설정되지 않았습니다.")
                            : VisionRuntime.FlowNames.Length == 0
                                ? Localize("The Solution has no flows.", "Solution không có Flow.", "솔루션에 플로우가 없습니다.")
                                : Localize("Active Solution: ", "Solution đang chạy: ", "사용 중인 솔루션: ") + VisionRuntime.ActivePath;
                settingsTabs.Invalidate();
            }

            RefreshText();
            copyMachineId.Click += (_, __) =>
            {
                if (string.IsNullOrWhiteSpace(machineIdText.Text) || machineIdText.Text == "Unavailable") return;
                try { Clipboard.SetText(machineIdText.Text); }
                catch (Exception ex) { ReportFailure("Could not copy the Machine ID.", ex); }
            };
            logHistoryButton.Click += (_, __) =>
            {
                using (var form = new LogHistoryForm(language)) form.ShowDialog(this);
            };

            triggerInterval.ValueChanged += (_, __) =>
            {
                try { AppSettingsService.SaveTriggerReadInterval((int)triggerInterval.Value); }
                catch (Exception ex) { ReportFailure(Localize("Could not save the trigger interval.", "Không thể lưu chu kỳ trigger.", "트리거 주기를 저장하지 못했습니다."), ex); }
            };
            connectInterval.ValueChanged += (_, __) =>
            {
                try { AppSettingsService.SaveConnectReadInterval((int)connectInterval.Value); }
                catch (Exception ex) { ReportFailure(Localize("Could not save the connection interval.", "Không thể lưu chu kỳ kiểm tra kết nối.", "연결 확인 주기를 저장하지 못했습니다."), ex); }
            };
            languagePicker.SelectionChangeCommitted += (_, __) =>
            {
                if (languagePicker.SelectedValue is LanguageType selected && selected != language)
                {
                    try
                    {
                        AppSettingsService.SaveLanguage(selected);
                        language = selected;
                        RefreshText();

                    }
                    catch (Exception ex)
                    {
                        languagePicker.SelectedValue = language;
                        ReportFailure(Localize("Could not save the language.", "Không thể lưu ngôn ngữ.", "언어 설정을 저장할 수 없습니다."), ex);
                    }
                }
            };
            browse.Click += (_, __) =>
            {
                using (var dialog = new OpenFileDialog { Filter = "VisionMaster Solution (*.solw)|*.solw", CheckFileExists = true, FileName = path.Text })
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    var title = Localize("Shared Solution", "Solution chung", "공유 솔루션");
                    try
                    {
                        var chosen = AppSettingsService.ValidateSolutionPath(dialog.FileName);
                        if (string.Equals(chosen, path.Text, StringComparison.OrdinalIgnoreCase)) return;
                        if (MessageBox.Show(this, Localize("The app must restart to apply the new Solution. Save it?",
                            "Cần khởi động lại App để áp dụng Solution mới. Tiếp tục lưu?", "새 솔루션을 적용하려면 앱을 다시 시작해야 합니다. 저장하시겠습니까?"), title,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                        AppSettingsService.SaveSolutionPath(chosen);
                        path.Text = chosen;
                        pendingRestart = true;
                        RefreshText();

                        if (MessageBox.Show(this, Localize("Saved. Restart the app now?", "Đã lưu. Khởi động lại App ngay?", "저장했습니다. 지금 앱을 다시 시작하시겠습니까?"), title,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                        RestartRequested = true;
                        Close();
                    }
                    catch (Exception ex) { MessageBox.Show(this, ex.Message, Localize("Could not save Solution", "Không thể lưu Solution", "솔루션을 저장할 수 없습니다"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            };
        }

        private readonly Container _bindings = new Container();
        private Session _session;
        private BindingSource _toolVisionViews;
        private ErrorProvider _errors;
        private string _cleanSnapshot;
        private bool _disposing;
        private BindingList<VisionViewDraft> _solutions => _session.VisionViews;
        private DeviceDraft[] _plcs => _session.Plcs;
        private DeviceDraft[] _controllers => _session.Controllers;
        public bool SettingsSaved { get; private set; }

        public FormSetting()
        {
            InitializeComponent();
            ApplyStudioAppearance();
            closeButton.Click += CloseButton_Click;
            saveButton.Click += SaveButton_Click;
        }

        private void CloseButton_Click(object sender, EventArgs e) => Close();

        private void SaveButton_Click(object sender, EventArgs e) => SaveSettings();

        private DeviceEditor controllerEditor => new DeviceEditor(controllerDevice, controllerIpAddress, controllerPort, controllerStatus, controllerTestButton);

        private sealed class DeviceEditor
        {
            public DeviceEditor(ComboBox picker, TextBox ip, NumericUpDown port, Label status, Button test)
            { Picker = picker; Ip = ip; Port = port; Status = status; Test = test; }

            public ComboBox Picker { get; }
            public TextBox Ip { get; }
            public NumericUpDown Port { get; }
            public Label Status { get; }
            public Button Test { get; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || _session != null) return;
            _errors = new ErrorProvider(_bindings) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            try
            {
                _session = SettingsEditorService.Load();
                BindVisionViewTab();
                BindPlcTab();
                BindDeviceTab(controllerEditor, _controllers);
                BindToolTab();
                BindAppSettings();
                StyleSettingsControls(this);
                _cleanSnapshot = Snapshot(_session);
                UpdateDirty();
            }
            catch (ValidationError ex)
            {
                settingsTabs.Enabled = false;
                settingsStatus.Text = ex.Message;
                MessageBox.Show(this, ex.Message, "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                settingsTabs.Enabled = false;
                settingsStatus.Text = "Settings could not be loaded.";
                ReportFailure("Settings could not be loaded.", ex);
            }
        }

        private void UpdateDirty()
        {
            if (_disposing || _cleanSnapshot == null) return;
            saveButton.Enabled = Snapshot(_session) != _cleanSnapshot;
            settingsStatus.Text = saveButton.Enabled ? "Unsaved changes" : "No unsaved changes";
            _errors.Clear();
        }

        private bool SaveSettings()
        {
            if (!plcMappings.EndEdit()) return false;
            UpdateDirty();
            if (!saveButton.Enabled) return true;
            _errors.Clear();
            try
            {
                SettingsEditorService.Save(_session);
                RefreshPlcOption();
                _cleanSnapshot = Snapshot(_session);
                SettingsSaved = true;
                UpdateDirty();
                settingsStatus.Text = "Settings saved. PLC connection will refresh on the main screen.";
                return true;
            }
            catch (ValidationError ex)
            {
                ShowValidationError(ex);
                return false;
            }
            catch (Exception ex)
            {
                ReportFailure("Settings could not be saved. Your edits were kept.", ex);
                return false;
            }
        }

        private void ShowValidationError(ValidationError error)
        {
            Control target = null;
            if (error.Device != null)
            {
                var isPlc = _plcs.Contains(error.Device);
                settingsTabs.SelectedTab = isPlc ? plcPage : controllerPage;
                if (isPlc)
                    target = error.Field == "plcDevice" ? plcDevice :
                        IPAddress.TryParse(error.Device.Ip, out _) ? (Control)plcPort : plcIpAddress;
                else
                {
                    controllerDevice.SelectedItem = error.Device;
                    target = IPAddress.TryParse(error.Device.Ip, out _) ? (Control)controllerPort : controllerIpAddress;
                }
            }
            else if (error.Tool != null)
            {
                settingsTabs.SelectedTab = toolResultPage;
                toolVisionView.SelectedItem = error.VisionView;
                toolList.SelectedItem = error.Tool;
                target = error.Field == "columns" ? (Control)columnRows : error.Field == "toolResultName" ? (Control)toolResultNameEditor : toolName;
            }
            else if (error.VisionView != null)
            {
                settingsTabs.SelectedIndex = 0;
                visionViewList.SelectedItem = error.VisionView;
                target = Controls.Find(error.Field, true).FirstOrDefault();
            }
            if (target != null) { _errors.SetError(target, error.Message); target.Focus(); }
            settingsStatus.Text = "Settings were not saved.";
            MessageBox.Show(this, error.Message, "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ReportFailure(string message, Exception exception)
        {
            Trace.TraceError(exception.ToString());
            MessageBox.Show(this, message, "Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel || _cleanSnapshot == null || e.CloseReason != CloseReason.UserClosing) return;
            if (!plcMappings.EndEdit()) { e.Cancel = true; return; }
            UpdateDirty();
            if (!saveButton.Enabled) return;
            var choice = MessageBox.Show(this, "Save your changes before closing?\r\nYes: Save   No: Discard   Cancel: Keep editing",
                "Unsaved changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
            e.Cancel = choice == DialogResult.Cancel || (choice == DialogResult.Yes && !SaveSettings());
            if (e.Cancel) RestartRequested = false;
        }

        private bool ConfirmDelete(string item) => MessageBox.Show(this,
            "Delete " + item + " when settings are saved?", "Confirm deletion", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && !_disposing)
            {
                _disposing = true;
                toolVisionView.DataSource = null;
                toolList.DataSource = null;
                visionViewList.DataSource = null;
                plcMappings.DataSource = null;
                _bindings.Dispose();
            }
            base.Dispose(disposing);
        }

        private void BindVisionViewTab()
        {
            visionViewPlc.Items.Add("None");
            visionViewPlc.Items.AddRange(_plcs);
            visionViewController.Items.Add("None");
            visionViewController.Items.AddRange(_controllers);
            foreach (var draft in _solutions)
            {
                if (draft.Plc != null && !_plcs.Contains(draft.Plc)) visionViewPlc.Items.Add(draft.Plc);
                if (draft.Controller != null && !_controllers.Contains(draft.Controller)) visionViewController.Items.Add(draft.Controller);
            }
            plcMappings.AutoGenerateColumns = false;
            plcMappings.Columns[0].DataPropertyName = nameof(PlcMappingDraft.Address);
            var sigTagColumn = new DataGridViewTextBoxColumn { Name = "sig300TagColumn", HeaderText = "SIG300 key / tag", DataPropertyName = nameof(PlcMappingDraft.Sig300Tag), MaxInputLength = 512, FillWeight = 100 };
            plcMappings.Columns.Insert(2, sigTagColumn);
            var accessColumn = (DataGridViewComboBoxColumn)plcMappings.Columns[1];
            accessColumn.DataPropertyName = nameof(PlcMappingDraft.Access);
            columnNameColumn.DataPropertyName = nameof(PlcMappingDraft.ColumnName);
            accessColumn.Items.AddRange("Read", "Write");
            foreach (var access in _solutions.SelectMany(x => x.Mappings).Select(x => x.Access).Distinct())
                if (!accessColumn.Items.Contains(access)) accessColumn.Items.Add(access);
            plcMappings.CellValueChanged += (_, __) => UpdateDirty();
            plcMappings.CellEndEdit += (_, __) => UpdateDirty();
            plcMappings.CurrentCellDirtyStateChanged += (_, __) =>
            {
                if (!plcMappings.IsCurrentCellDirty) return;
                if (plcMappings.CurrentCell is DataGridViewComboBoxCell)
                    plcMappings.CommitEdit(DataGridViewDataErrorContexts.Commit);
                else if (_cleanSnapshot != null)
                {
                    saveButton.Enabled = true;
                    settingsStatus.Text = "Unsaved changes";
                }
            };
            plcMappings.CellContentClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == mappingDeleteColumn.Index && visionViewList.SelectedItem is VisionViewDraft draft
                    && plcMappings.Rows[e.RowIndex].DataBoundItem is PlcMappingDraft row && (row.Id == 0 || ConfirmDelete("this PLC mapping")))
                { draft.Mappings.Remove(row); UpdateDirty(); }
            };
            addRegisterButton.Click += (_, __) =>
            {
                if (plcMappings.EndEdit() && visionViewList.SelectedItem is VisionViewDraft draft)
                {
                    draft.Mappings.Add(new PlcMappingDraft());
                    plcMappings.CurrentCell = plcMappings.Rows[plcMappings.Rows.Count - 1].Cells[0];
                    plcMappings.BeginEdit(true);
                    UpdateDirty();
                }
            };
            var source = new BindingSource(_bindings) { DataSource = _solutions };
            VisionViewDraft selected = null;
            bool loading = false;
            Action showLight = () =>
            {
                lightMappingCom.Enabled = lightMappingValue.Enabled = deleteLightMappingButton.Enabled = selected != null && selected.HasLightMapping;
                editLightMappingButton.Enabled = selected != null;
                editLightMappingButton.Text = lightMappingCom.Enabled ? "Edit mapping" : "Add mapping";
                lightMappingCom.Text = lightMappingCom.Enabled ? selected.Com : "";
                lightMappingValue.Value = lightMappingValue.Enabled ? Math.Max(0, Math.Min(255, selected.LightValue)) : 0;
            };
            void ShowVisionView()
            {
                if (loading || _disposing) return;
                loading = true;
                selected = visionViewList.SelectedItem as VisionViewDraft;
                // Keep cards and headings enabled so they retain their readable theme.
                // Disable only editable controls when no solution is selected.
                visionViewDetails.Enabled = true;
                bool hasVisionView = selected != null;
                deleteVisionViewButton.Enabled = hasVisionView;
                visionViewName.Enabled = hasVisionView;
                visionViewFlow.Enabled = hasVisionView && visionViewFlow.Items.Count > 0;
                visionViewTriggerAddress.Enabled = hasVisionView;
                visionViewResetTrigger.Enabled = hasVisionView;
                visionViewPlc.Enabled = hasVisionView;
                visionViewController.Enabled = hasVisionView;
                plcMappings.Enabled = hasVisionView;
                addRegisterButton.Enabled = hasVisionView;
                visionViewName.Text = selected?.Name ?? "";
                visionViewFlow.SelectedItem = selected?.Flow;
                _errors.SetError(visionViewFlow, selected != null && visionViewFlow.SelectedIndex < 0
                    ? (string.IsNullOrEmpty(selected.Flow) ? "Chọn Flow cho VisionView." : "Không tìm thấy Flow: " + selected.Flow) : "");
                visionViewTriggerAddress.Text = selected?.TriggerAddress ?? "";
                visionViewResetTrigger.Checked = selected?.ResetTrigger ?? false;
                visionViewPlc.SelectedItem = (object)selected?.Plc ?? "None";
                visionViewController.SelectedItem = (object)selected?.Controller ?? "None";
                columnNameColumn.Items.Clear();
                columnNameColumn.Items.Add("");
                var resultNames = (selected?.Tools ?? new BindingList<ToolDraft>()).SelectMany(tool => tool.Columns)
                    .Select(column => column.Name).Where(name => !string.IsNullOrWhiteSpace(name)).Distinct(StringComparer.Ordinal).ToList();
                foreach (var name in resultNames) columnNameColumn.Items.Add(name);
                foreach (var name in selected?.Mappings.Select(mapping => mapping.ColumnName).Where(name => !string.IsNullOrWhiteSpace(name)) ?? Enumerable.Empty<string>())
                    if (!columnNameColumn.Items.Contains(name)) columnNameColumn.Items.Add(name);
                plcMappings.DataSource = selected?.Mappings;
                showLight();
                loading = false;
            }
            addVisionViewButton.Enabled = VisionRuntime.FlowNames.Length != 0;
            addVisionViewButton.Click += (_, __) =>
            {
                var draft = new VisionViewDraft { Plc = _plcs.FirstOrDefault(x => x.Id != 0), Controller = _controllers.FirstOrDefault() };
                _solutions.Add(draft);
                visionViewList.SelectedIndex = _solutions.IndexOf(draft);
                ShowVisionView();
                UpdateDirty();
            };
            deleteVisionViewButton.Click += (_, __) =>
            {
                if (visionViewList.SelectedItem is VisionViewDraft draft && (draft.Id == 0 || ConfirmDelete("this VisionView (keep settings and result history)")))
                { _solutions.Remove(draft); ShowVisionView(); UpdateDirty(); }
            };
            visionViewList.SelectedIndexChanged += (_, __) => ShowVisionView();
            visionViewName.TextChanged += (_, __) =>
            {
                if (loading || selected == null) return;
                selected.Name = visionViewName.Text;
                loading = true;
                source.ResetItem(_solutions.IndexOf(selected));
                _toolVisionViews?.ResetItem(_solutions.IndexOf(selected));
                loading = false;
                UpdateDirty();
            };
            visionViewFlow.Items.AddRange(VisionRuntime.FlowNames.Cast<object>().ToArray());
            visionViewFlow.SelectedIndexChanged += (_, __) =>
            {
                if (loading || selected == null || !(visionViewFlow.SelectedItem is string flow)) return;
                selected.Flow = flow;
                _errors.SetError(visionViewFlow, "");
                RefreshToolChoices?.Invoke();
                UpdateDirty();
            };
            visionViewTriggerAddress.TextChanged += (_, __) =>
            {
                if (loading || selected == null) return;
                selected.TriggerAddress = visionViewTriggerAddress.Text;
                UpdateDirty();
            };
            visionViewResetTrigger.CheckedChanged += (_, __) =>
            {
                if (loading || selected == null) return;
                selected.ResetTrigger = visionViewResetTrigger.Checked;
                UpdateDirty();
            };
            visionViewPlc.SelectionChangeCommitted += (_, __) => { if (!loading && selected != null) { selected.Plc = visionViewPlc.SelectedItem as DeviceDraft; UpdateDirty(); } };
            visionViewController.SelectedIndexChanged += (_, __) => { if (!loading && selected != null) { selected.Controller = visionViewController.SelectedItem as DeviceDraft; UpdateDirty(); } };
            lightMappingCom.TextChanged += (_, __) => { if (!loading && selected?.HasLightMapping == true) { selected.Com = lightMappingCom.Text; UpdateDirty(); } };
            lightMappingValue.ValueChanged += (_, __) => { if (!loading && selected?.HasLightMapping == true) { selected.LightValue = (int)lightMappingValue.Value; UpdateDirty(); } };
            editLightMappingButton.Click += (_, __) =>
            {
                if (selected == null) return;
                selected.HasLightMapping = true;
                showLight();
                lightMappingCom.Focus();
                UpdateDirty();
            };
            deleteLightMappingButton.Click += (_, __) =>
            {
                if (selected == null || (selected.LightMappingId != 0 && !ConfirmDelete("this light mapping"))) return;
                selected.HasLightMapping = false;
                selected.Com = "";
                selected.LightValue = 0;
                showLight();
                UpdateDirty();
            };
            visionViewList.DisplayMember = nameof(VisionViewDraft.DisplayName);
            visionViewList.DataSource = source;
            ShowVisionView();
        }

        private void UpdateGatewayDraft(Dictionary<string, TextBox> fields)
        {
            if (_session == null) return;
            var g = _session.Gateway;
            g.RestBaseUrl = fields["RestBaseUrl"].Text; g.RestPath = fields["RestPath"].Text; g.RestMethod = fields["RestMethod"].Text;
            int.TryParse(fields["RestTimeoutMs"].Text, out var timeout); g.RestTimeoutMs = timeout;
            g.RestUsername = fields["RestUsername"].Text; g.RestPassword = fields["RestPassword"].Text; g.MqttHost = fields["MqttHost"].Text;
            int.TryParse(fields["MqttPort"].Text, out var port); g.MqttPort = port;
            g.MqttClientId = fields["MqttClientId"].Text; g.MqttTopic = fields["MqttTopic"].Text;
            int.TryParse(fields["MqttQos"].Text, out var qos); g.MqttQos = qos;
            int.TryParse(fields["MqttKeepAliveSeconds"].Text, out var keepAlive); g.MqttKeepAliveSeconds = keepAlive;
            g.MqttUsername = fields["MqttUsername"].Text; g.MqttPassword = fields["MqttPassword"].Text; UpdateDirty();
        }

        private void BindPlcTab()
        {
            var draft = _plcs.FirstOrDefault() ?? new DeviceDraft { Name = "", Ip = "", Port = (int)plcPort.Value };
            var initialPort = (int)plcPort.Value;
            plcDevice.Text = draft.Name ?? "";
            plcIpAddress.Text = draft.Ip ?? "";
            plcPort.Value = Math.Max(1, Math.Min(65535, draft.Port));
            plcStatus.Text = "Not tested (MC Protocol 3E).";
            int revision = 0;

            void PlcChanged(object sender, EventArgs e)
            {
                if (_disposing) return;
                revision++;
                draft.Name = plcDevice.Text.Trim();
                draft.Ip = plcIpAddress.Text.Trim();
                draft.Port = (int)plcPort.Value;
                if (draft.Id == 0)
                {
                    bool hasInput = draft.Name.Length != 0 || draft.Ip.Length != 0 || draft.Port != initialPort;
                    _session.Plcs = hasInput ? new[] { draft } : Array.Empty<DeviceDraft>();
                }
                plcStatus.Text = "Not tested";
                UpdateDirty();
            }

            plcDevice.TextChanged += PlcChanged;
            plcIpAddress.TextChanged += PlcChanged;
            plcPort.ValueChanged += PlcChanged;
            plcTestButton.Click += async (_, __) =>
            {
                var ip = plcIpAddress.Text.Trim();
                var port = (int)plcPort.Value;
                if (!ValidEndpoint(ip, port))
                {
                    plcStatus.Text = "Enter a valid IP address and port.";
                    return;
                }
                var attempt = revision;
                plcTestButton.Enabled = false;
                plcStatus.Text = "Connecting MC Protocol 3E…";
                var result = await Task.Run(() =>
                {
                    try
                    {
                        using (IPlcClient client = new Mc3EClient(ip, port))
                        {
                            client.Connect();
                            if (!client.IsConnected) return "MC Protocol 3E TCP connection failed.";
                            var value = client.ReadWords("D", 0, 1)[0];
                            return "MC Protocol 3E verified. D0 = " + value + ". No data written.";
                        }
                    }
                    catch (Exception ex) { return "MC Protocol 3E connection failed: " + ex.Message; }
                });
                if (_disposing || IsDisposed) return;
                plcTestButton.Enabled = true;
                if (revision == attempt) plcStatus.Text = result;
            };
        }

        private void RefreshPlcOption()
        {
            var draft = _plcs.FirstOrDefault();
            if (draft == null) return;
            var index = visionViewPlc.Items.IndexOf(draft);
            if (index < 0) visionViewPlc.Items.Add(draft);
            else visionViewPlc.Items[index] = draft;
        }

        private void BindDeviceTab(DeviceEditor editor, DeviceDraft[] devices)
        {
            editor.Picker.Items.AddRange(devices);
            bool loading = false, testing = false;
            int revision = 0;
            Action show = () =>
            {
                loading = true;
                revision++;
                var device = editor.Picker.SelectedItem as DeviceDraft;
                editor.Ip.Text = device?.Ip ?? "";
                editor.Port.Value = Math.Max(1, Math.Min(65535, device?.Port ?? 1));
                editor.Ip.Enabled = editor.Port.Enabled = device != null;
                editor.Test.Enabled = device != null && !testing;
                editor.Status.Text = device == null ? "No device configured" : "Not tested";
                loading = false;
            };
            Action changed = () =>
            {
                if (loading || !(editor.Picker.SelectedItem is DeviceDraft device)) return;
                revision++;
                device.Ip = editor.Ip.Text;
                device.Port = (int)editor.Port.Value;
                editor.Status.Text = "Not tested";
                UpdateDirty();
            };
            editor.Picker.SelectedIndexChanged += (_, __) => show();
            editor.Ip.TextChanged += (_, __) => changed();
            editor.Port.ValueChanged += (_, __) => changed();
            editor.Test.Click += async (_, __) =>
            {
                if (testing || !(editor.Picker.SelectedItem is DeviceDraft)) return;
                if (!ValidEndpoint(editor.Ip.Text, (int)editor.Port.Value))
                { editor.Status.Text = "Enter a valid IP address and port."; return; }
                var address = IPAddress.Parse(editor.Ip.Text.Trim());
                var port = (int)editor.Port.Value;
                var attempt = revision;
                testing = true;
                editor.Test.Enabled = false;
                editor.Status.Text = "Testing…";
                var result = await TestTcpAsync(address, port);
                testing = false;
                if (_disposing || IsDisposed) return;
                editor.Test.Enabled = editor.Picker.SelectedItem != null;
                if (revision == attempt) editor.Status.Text = result;
            };
            if (devices.Length > 0) editor.Picker.SelectedIndex = 0;
            show();
        }

        internal static async Task<string> TestTcpAsync(IPAddress address, int port)
        {
            try
            {
                using (var client = new TcpClient(address.AddressFamily))
                {
                    var connect = client.ConnectAsync(address, port);
                    using (var timeout = new System.Threading.CancellationTokenSource())
                    {
                        if (await Task.WhenAny(connect, Task.Delay(3000, timeout.Token)).ConfigureAwait(false) != connect)
                        {
                            // Observe the socket task after closing it, even if it completes with an error later.
                            _ = connect.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
                            return "Connection timed out. Check the IP, port, and network.";
                        }
                        timeout.Cancel();
                        await connect.ConfigureAwait(false);
                        return "TCP reachable (device protocol not verified).";
                    }
                }
            }
            catch (Exception ex) when (ex is SocketException || ex is InvalidOperationException)
            {
                Trace.TraceWarning(ex.ToString());
                return "TCP connection failed. Check the device, IP, port, and network.";
            }
        }

        private static string LocalizeCurrent(string en, string vi, string ko)
        {
            var language = AppSettingsService.Read().Language;
            return language == LanguageType.Vietnamese ? vi : language == LanguageType.Korean ? ko : en;
        }

        private void BindToolTab()
        {
            toolVisionView.DisplayMember = nameof(VisionViewDraft.DisplayName);
            _toolVisionViews = new BindingSource(_bindings) { DataSource = _solutions };
            toolVisionView.DataSource = _toolVisionViews;
            var toolSource = new BindingSource(_bindings);
            toolList.DataSource = toolSource;
            ToolDraft selected = null;
            bool loading = false;
            toolResultNameEditor = new TextBox
            {
                Name = "toolResultName",
                AccessibleName = "Tool Result Name",
                MaxLength = 256,
                Dock = DockStyle.Fill,
                BackColor = VisionViewers.StudioTheme.Input,
                ForeColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0)
            };
            okNgOutputPicker = new ComboBox
            {
                Name = "okNgOutput", AccessibleName = "Boolean OK/NG output", Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList, BackColor = VisionViewers.StudioTheme.Input,
                ForeColor = Color.WhiteSmoke, FlatStyle = FlatStyle.Flat, Margin = new Padding(0)
            };
            okNgAddressEditor = new TextBox
            {
                Name = "okNgAddress", AccessibleName = "OK/NG PLC address", Dock = DockStyle.Fill,
                MaxLength = 256, BackColor = VisionViewers.StudioTheme.Input, ForeColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0)
            };
            toolNameField.Controls.Clear();
            toolNameField.ColumnCount = 2;
            toolNameField.ColumnStyles.Clear();
            toolNameField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            toolNameField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            toolNameField.RowStyles.Clear();
            toolNameField.RowCount = 2;
            toolNameField.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            toolNameField.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            TableLayoutPanel BuildSettingField(string labelText, Control editor)
            {
                var field = new TableLayoutPanel { ColumnCount = 1, RowCount = 2, Dock = DockStyle.Fill, Margin = new Padding(3, 1, 7, 1) };
                field.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
                field.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                field.Controls.Add(new Label { Text = labelText, Dock = DockStyle.Fill, ForeColor = Color.WhiteSmoke, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty }, 0, 0);
                field.Controls.Add(editor, 0, 1);
                return field;
            }
            toolNameField.Controls.Add(BuildSettingField(LocalizeCurrent("Tool Result Name", "Tên Tool Result", "Tool Result 이름"), toolResultNameEditor), 0, 0);
            toolNameField.Controls.Add(BuildSettingField(LocalizeCurrent("Tool Result", "Tool Result", "Tool Result"), toolName), 1, 0);
            toolNameField.Controls.Add(BuildSettingField(LocalizeCurrent("Boolean OK/NG output", "Output Boolean OK/NG", "Boolean OK/NG 출력"), okNgOutputPicker), 0, 1);
            toolNameField.Controls.Add(BuildSettingField(LocalizeCurrent("PLC address (OK=1, NG=0)", "Địa chỉ PLC (OK=1, NG=0)", "PLC 주소 (OK=1, NG=0)"), okNgAddressEditor), 1, 1);
            toolDetails.RowStyles[0].Height = 176F;
            toolName.FlatStyle = FlatStyle.Flat;

            void RenderColumns()
            {
                columnRows.SuspendLayout();
                foreach (Control child in columnRows.Controls.Cast<Control>().ToArray()) child.Dispose();
                columnRows.RowStyles.Clear();
                bool hasColumns = selected != null && selected.InvalidJson == null && selected.Columns.Count > 0;
                columnRows.RowCount = hasColumns ? selected.Columns.Count : 1;
                int rowIndex = 0;
                if (selected?.InvalidJson != null)
                {
                    columnRows.Controls.Add(CreateColumnHint("Stored column data is invalid. Delete and recreate this tool to replace it."), 0, rowIndex++);
                }
                else if (selected == null || selected.Columns.Count == 0)
                {
                    columnRows.Controls.Add(CreateColumnHint(selected == null ? "Select or add a tool to edit its columns." : "No columns added."), 0, rowIndex++);
                }
                else
                    foreach (var column in selected.Columns)
                        columnRows.Controls.Add(BuildColumnRow(column, () =>
                        {
                            selected.Columns.Remove(column);
                            RenderColumns();
                            UpdateDirty();
                            addColumnButton.Focus();
                        }), 0, rowIndex++);
                columnRows.ResumeLayout(true);
            }
            bool shownViewHasCapacity() => toolVisionView.SelectedItem is VisionViewDraft view &&
                view.Tools.Count == 0 && VisionRuntime.GetTools(view.Flow).Count > 0;
            Action showSelected = () =>
            {
                if (loading || _disposing) return;
                loading = true;
                selected = toolList.SelectedItem as ToolDraft;
                var choices = VisionRuntime.GetTools((toolVisionView.SelectedItem as VisionViewDraft)?.Flow);
                toolName.Items.Clear();
                toolName.Items.AddRange(choices.Cast<object>().ToArray());
                toolResultNameEditor.Text = selected?.ToolResultName ?? "";
                toolName.SelectedItem = choices.FirstOrDefault(x => x.Key == selected?.Name);
                var currentView = toolVisionView.SelectedItem as VisionViewDraft;
                var booleanOutputs = VisionRuntime.GetBooleanOutputs(currentView?.Flow).ToList();
                booleanOutputs.Insert(0, new VisionRuntime.OutputChoice { Key = "", Label = LocalizeCurrent("(Not configured)", "(Chưa cấu hình)", "(설정 안 됨)") });
                if (currentView != null && !string.IsNullOrWhiteSpace(currentView.OkNgOutputKey) && !booleanOutputs.Any(x => x.Key == currentView.OkNgOutputKey))
                    booleanOutputs.Add(new VisionRuntime.OutputChoice { Key = currentView.OkNgOutputKey, Label = LocalizeCurrent("Unavailable output: ", "Output không khả dụng: ", "사용할 수 없는 출력: ") + currentView.OkNgOutputKey });
                okNgOutputPicker.Items.Clear();
                okNgOutputPicker.Items.AddRange(booleanOutputs.Cast<object>().ToArray());
                okNgOutputPicker.SelectedItem = booleanOutputs.FirstOrDefault(x => x.Key == (currentView?.OkNgOutputKey ?? ""));
                okNgAddressEditor.Text = currentView?.OkNgPlcAddress ?? "";
                okNgOutputPicker.Enabled = okNgAddressEditor.Enabled = currentView != null;
                addToolButton.Enabled = shownViewHasCapacity();
                deleteToolButton.Enabled = selected != null;
                toolResultNameEditor.Enabled = toolName.Enabled = addColumnButton.Enabled = selected != null && selected.InvalidJson == null;
                RenderColumns();
                loading = false;
            };
            VisionViewDraft shownVisionView = null;
            Action showTools = () =>
            {
                if (_disposing) return;
                var solution = toolVisionView.SelectedItem as VisionViewDraft;
                if (ReferenceEquals(shownVisionView, solution) && toolSource.DataSource != null) return;
                shownVisionView = solution;
                loading = true;
                addToolButton.Enabled = solution != null;
                toolSource.DataSource = solution?.Tools;
                if (toolList.Items.Count != 0) toolList.SelectedIndex = 0;
                loading = false;
                showSelected();
            };
            RefreshToolChoices = showSelected;
            toolList.SelectedIndexChanged += (_, __) => showSelected();
            toolVisionView.SelectedIndexChanged += (_, __) => showTools();
            toolResultPage.Enter += (_, __) =>
            {
                if (toolVisionView.SelectedIndex < 0 && toolVisionView.Items.Count > 0) toolVisionView.SelectedIndex = 0;
                showTools();
            };
            toolResultNameEditor.TextChanged += (_, __) =>
            {
                if (loading || selected == null) return;
                selected.ToolResultName = toolResultNameEditor.Text;
                loading = true;
                toolSource.ResetItem(toolList.SelectedIndex);
                loading = false;
                UpdateDirty();
            };
            okNgOutputPicker.SelectedIndexChanged += (_, __) =>
            {
                if (loading || !(toolVisionView.SelectedItem is VisionViewDraft view)) return;
                view.OkNgOutputKey = (okNgOutputPicker.SelectedItem as VisionRuntime.OutputChoice)?.Key ?? "";
                UpdateDirty();
            };
            okNgAddressEditor.TextChanged += (_, __) =>
            {
                if (loading || !(toolVisionView.SelectedItem is VisionViewDraft view)) return;
                view.OkNgPlcAddress = okNgAddressEditor.Text;
                UpdateDirty();
            };
            toolName.SelectedIndexChanged += (_, __) =>
            {
                if (loading || selected == null || !(toolName.SelectedItem is VisionRuntime.Tool tool)) return;
                selected.Name = tool.Key;
                var outputs = VisionRuntime.GetOutputs(tool.Module);
                foreach (var column in selected.Columns)
                    if (!outputs.Any(x => x.Key == column.Output))
                        column.Output = outputs.FirstOrDefault()?.Key ?? "";
                loading = true;
                toolSource.ResetItem(toolList.SelectedIndex);
                loading = false;
                RenderColumns();
                UpdateDirty();
            };
            addToolButton.Click += (_, __) =>
            {
                if (!(toolVisionView.SelectedItem is VisionViewDraft solution)) return;
                if (!shownViewHasCapacity()) return;
                var tool = new ToolDraft { Name = VisionRuntime.GetTools(solution.Flow)[0].Key, ToolResultName = "Tool Result" };
                solution.Tools.Add(tool);
                toolList.SelectedIndex = solution.Tools.IndexOf(tool);
                showSelected();
                toolName.Focus();
                UpdateDirty();
            };
            deleteToolButton.Click += (_, __) =>
            {
                if (selected != null && toolVisionView.SelectedItem is VisionViewDraft solution && (selected.Id == 0 || ConfirmDelete("this tool")))
                { solution.Tools.Remove(selected); UpdateDirty(); }
                showSelected();
                addToolButton.Focus();
            };
            addColumnButton.Click += (_, __) =>
            {
                if (selected == null) return;
                long max = selected.Columns.Select(x => long.TryParse(x.Number, out var n) ? n : 0).DefaultIfEmpty().Max();
                var view = toolVisionView.SelectedItem as VisionViewDraft;
                var module = view == null ? null : VisionRuntime.GetTools(view.Flow).FirstOrDefault(x => x.Key == selected.Name)?.Module;
                var column = new ColumnDraft
                {
                    Number = max < int.MaxValue ? (max + 1).ToString() : "",
                    Output = VisionRuntime.GetOutputs(module).FirstOrDefault()?.Key ?? ""
                };
                selected.Columns.Add(column);
                RenderColumns();
                UpdateDirty();
                var newRow = columnRows.GetControlFromPosition(0, columnRows.RowCount - 1);
                newRow?.Controls.Find("columnName", true).FirstOrDefault()?.Focus();
            };
            showTools();
        }

        private TableLayoutPanel BuildColumnRow(ColumnDraft column, Action remove)
        {
            var row = CreateColumnRow(out var order, out var name, out var output, out var delete);
            order.Text = column.Number;
            order.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9');
            order.TextChanged += (_, __) =>
            {
                var digits = new string(order.Text.Where(c => c >= '0' && c <= '9').ToArray());
                if (digits != order.Text)
                {
                    var caret = order.Text.Take(order.SelectionStart).Count(c => c >= '0' && c <= '9');
                    order.Text = digits;
                    order.SelectionStart = caret;
                }
                column.Number = digits;
                UpdateDirty();
            };
            name.Text = column.Name;
            name.TextChanged += (_, __) => { column.Name = name.Text; UpdateDirty(); };
            var view = toolVisionView.SelectedItem as VisionViewDraft;
            var module = view == null ? null : VisionRuntime.GetTools(view.Flow).FirstOrDefault(x => x.Key == (toolList.SelectedItem as ToolDraft)?.Name)?.Module;
            var outputs = VisionRuntime.GetOutputs(module);
            output.DisplayMember = nameof(VisionRuntime.OutputChoice.Label);
            output.Items.AddRange(outputs.Cast<object>().ToArray());
            output.SelectedItem = outputs.FirstOrDefault(x => x.Key == column.Output) ?? outputs.FirstOrDefault();
            output.SelectedIndexChanged += (_, __) =>
            {
                if (output.SelectedItem is VisionRuntime.OutputChoice choice)
                { column.Output = choice.Key; UpdateDirty(); }
            };
            output.Enabled = outputs.Count != 0;
            if (outputs.Count == 0) output.Items.Add("No VM outputs available");
            delete.Click += (_, __) => remove();
            return row;
        }

    }
}
