using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json;
using VisionViewers.Models;
using VisionViewers.Services;

namespace VisionViewers
{
    public partial class frmMain : Form
    {
        private static readonly Color Background = VisionViewers.StudioTheme.Background;
        private static readonly Color Surface = VisionViewers.StudioTheme.Surface;
        private static readonly Color Inset = VisionViewers.StudioTheme.Surface;
        private static readonly Color Ink = VisionViewers.StudioTheme.Text;
        private static readonly Color Muted = VisionViewers.StudioTheme.Muted;

        private readonly Dictionary<int, Control> _views = new Dictionary<int, Control>();
        private readonly HashSet<int> _hiddenVisionViewIds = new HashSet<int>();
        private Button _showHiddenViewsButton;
        private ContextMenuStrip _hiddenViewsMenu;
        private readonly ToolTip _hiddenViewsToolTip = new ToolTip();
        private IList<VisionViewModel> _visionViewModels = new List<VisionViewModel>();
        private Control _focusedView;
        private const int StationPanelWidth = 294;
        private bool _stationPanelVisible = true;
        private bool _footerVisible = true;
        private bool _plcConnecting;
        private bool _plcConnected;
        private bool _plcTimerTickBusy;
        private bool _hasPlcConfiguration;
        private string _plcConnectionError;
        private VisionViewers.Enum.LanguageType _language = VisionViewers.Enum.LanguageType.Vietnamese;
        private IPlcClient _plcClient;
        private int _triggerReadIntervalMs = 100;
        private int _connectReadIntervalMs = 10000;
        private DateTime _lastTriggerRead = DateTime.MinValue;
        private DateTime _lastConnectRead = DateTime.MinValue;
        private readonly System.Windows.Forms.Timer _timerPlc = new System.Windows.Forms.Timer();
        private readonly NumericUpDown _historyRowCount = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = 100, Width = 90, BackColor = Inset, ForeColor = Ink, ThousandsSeparator = true };
        private Button _resetAllLogsButton;
        private bool _resetInProgress;

        internal bool RestartRequested { get; private set; }

        public frmMain()
        {
            InitializeComponent();
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            ConfigureHistoryGrid();
            InitializeHistoryRowCount();
            ApplyStudioAppearance();
            InitializeResetControls();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            _timerPlc.Tick += async (sender, e) => await PlcTimerTickAsync();
            resultsFilterComboBox.SelectedIndex = 0;
            Shown += async (sender, e) =>
            {
                try
                {
                    var prefs = AppSettingsService.Read();
                    _language = prefs.Language;
                    ApplyMainLanguage();
                    var machineId = LicenseService.GetMachineId();
                    if (!LicenseService.IsLicensed(prefs.LicenseKey, machineId))
                    {
                        using (var activation = new LicenseActivationForm(machineId))
                        {
                            if (activation.ShowDialog(this) != DialogResult.OK ||
                                !LicenseService.IsLicensed(AppSettingsService.Read().LicenseKey, machineId))
                            {
                                Close();
                                return;
                            }
                        }
                        prefs = AppSettingsService.Read();
                    }

                    VisionRuntime.Initialize(prefs.SolutionPath);
                    SetRightPanel(!prefs.IsHiddenRightPanel);
                    SetFooter(!prefs.IsHiddenFooter);
                    ReloadVisionViews();
                    await ConnectPlcAsync();
                    ConfigurePlcTimer();
                }
                catch (Exception ex)
                {
                    VisionRuntime.Log(ex);
                    if (IsDisposed || Disposing) return;
                    MessageBox.Show(this,
                        Localize("Startup did not complete. Check Settings, then restart the app.",
                            "Khởi động chưa hoàn tất. Kiểm tra Cài đặt rồi khởi động lại ứng dụng.",
                            "시작이 완료되지 않았습니다. 설정을 확인한 후 앱을 다시 시작하세요.") + "\r\n\r\n" + ex.Message,
                        "HANTEC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                }
            };
            _toggleFooter.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            _toggleFooter.Click += (sender, e) => SaveLayout(() =>
            {
                bool show = !_footerVisible;
                AppSettingsService.SaveFooter(!show);
                SetFooter(show);
            });
            FormClosing += (sender, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing && VisionRuntime.PendingRuns != 0)
                {
                    e.Cancel = true;
                    MessageBox.Show(this, Localize("Wait for all triggers to finish.", "Vui lòng đợi các lượt Trigger hoàn tất.", "모든 트리거가 완료될 때까지 기다려 주세요."));
                }
            };
            visionViewComboBox.SelectedIndexChanged += (sender, e) =>
            {
                RefreshHistory();
                exportButton.Enabled = visionViewComboBox.SelectedItem is VisionViewModel;
            };
            resultsDatePicker.ValueChanged += (sender, e) => RefreshHistory();
            _historyRowCount.ValueChanged += (sender, e) => RefreshHistory();
            reconnectPlcButton.Click += async (sender, e) =>
            {
                try { await ConnectPlcAsync(); }
                catch (Exception ex) { ReportActionFailure(ex); }
            };
            settingsButton.Click += OpenSettings;
            editVisionJobButton.Click += OpenVisionJobEditor;
            exportButton.Click += ExportHistory;
            exportButton.Enabled = false;
            togglePanelButton.Click += ToggleStationPanel;
            restoreGridButton.Click += (sender, e) => FocusView(null);
            _showHiddenViewsButton.Click += ShowHiddenViewsMenu;
            resultsFilterComboBox.SelectedIndexChanged += (sender, e) =>
            {
                dateFilterPanel.Visible = resultsFilterComboBox.SelectedIndex == 1;
                RefreshHistory();
            };
            cameraArea.SizeChanged += (sender, e) => LayoutVisionViews();
            FormClosed += (sender, e) =>
            {
                _timerPlc.Stop();
                _timerPlc.Dispose();
                if (_hiddenViewsMenu != null)
                {
                    _hiddenViewsMenu.Dispose();
                    _hiddenViewsMenu = null;
                }
                _hiddenViewsToolTip.Dispose();
                foreach (var view in _views.Values.ToArray()) view.Dispose();
                _views.Clear();
                DisposePlcClient();
            };

        }

        private string Localize(string english, string vietnamese, string korean)
        {
            switch (_language)
            {
                case VisionViewers.Enum.LanguageType.English: return english;
                case VisionViewers.Enum.LanguageType.Korean: return korean;
                default: return vietnamese;
            }
        }

        private void ApplyMainLanguage()
        {
            Text = "HANTEC";
            _historyTitle.Text = Localize("Result history", "Lịch sử kết quả", "결과 이력");
            verdictHeading.Text = Localize("Station results", "Kết quả theo trạm", "스테이션 결과");
            if (_resetAllLogsButton != null)
                _resetAllLogsButton.Text = Localize("Reset all", "Reset tất cả", "전체 초기화");
            verdictSubheading.Text = Localize("Latest run result", "Kết quả lần chạy gần nhất", "최근 실행 결과");
            connectionTitle.Text = Localize("Device connections", "Kết nối thiết bị", "장치 연결");
            reconnectPlcButton.Text = Localize("Reconnect", "Kết nối lại", "다시 연결");
            reconnectControllerButton.Text = Localize("Reconnect", "Kết nối lại", "다시 연결");
            settingsButton.Text = Localize("Settings", "Cài đặt", "설정");
            editVisionJobButton.Text = Localize("Edit job", "Sửa job", "작업 편집");
            solutionFieldLabel.Text = "VisionView";
            filterFieldLabel.Text = Localize("Filter", "Kiểu lọc", "필터");
            dateFilterPanelLabel.Text = Localize("Date", "Ngày kiểm tra", "검사 날짜");
            exportButton.Text = Localize("Export Excel", "Xuất Excel", "Excel 내보내기");
            timeColumn.HeaderText = Localize("Time", "Thời gian", "시간");
            verdictColumn.HeaderText = Localize("Verdict", "Kết quả", "판정");
            valueColumn.HeaderText = Localize("Value", "Giá trị", "값");
            resultsFilterComboBox.Items.Clear();
            resultsFilterComboBox.Items.Add(Localize("Latest", "Mới nhất", "최신"));
            resultsFilterComboBox.Items.Add(Localize("By date", "Theo ngày", "날짜별"));
            resultsFilterComboBox.SelectedIndex = Math.Max(0, Math.Min(1, resultsFilterComboBox.SelectedIndex));
            _toggleFooter.Text = _footerVisible ? Localize("Hide history", "Ẩn lịch sử", "이력 숨기기") : Localize("Show history", "Hiện lịch sử", "이력 표시");
            togglePanelButton.Text = _stationPanelVisible ? Localize("Hide panel", "Ẩn thông số", "패널 숨기기") : Localize("Show panel", "Hiện thông số", "패널 표시");
            restoreGridButton.Text = Localize("Restore grid", "Về lưới", "그리드로 돌아가기");
            SetHiddenViewsButtonState();
            setPlcStatus();
        }

        private void InitializeResetControls()
        {
            _resetAllLogsButton = new Button
            {
                Name = "resetAllLogsButton",
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 1, 0, 1),
                FlatStyle = FlatStyle.Flat,
                BackColor = VisionViewers.StudioTheme.Raised,
                ForeColor = VisionViewers.StudioTheme.Text,
                Font = new Font("Segoe UI", 8F),
                Text = Localize("Reset all", "Reset tất cả", "전체 초기화")
            };
            _resetAllLogsButton.FlatAppearance.BorderColor = VisionViewers.StudioTheme.Border;
            _resetAllLogsButton.Click += async (sender, e) => await ResetAllLogsAsync();

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                ColumnCount = 2,
                RowCount = 1
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            header.Controls.Add(verdictHeading, 0, 0);
            header.Controls.Add(_resetAllLogsButton, 1, 0);
            stationLayout.Controls.Remove(verdictHeading);
            stationLayout.Controls.Add(header, 0, 0);
        }

        private async System.Threading.Tasks.Task ResetLogAsync(int viewId)
        {
            if (_resetInProgress) return;
            var confirm = MessageBox.Show(this,
                Localize("Start a new log for this VisionView? Existing history will be kept.",
                    "Bắt đầu log mới cho VisionView này? Lịch sử cũ vẫn được giữ.",
                    "이 VisionView의 로그를 새로 시작할까요? 기존 이력은 보존됩니다."),
                Localize("Reset log", "Reset log", "로그 초기화"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            _resetInProgress = true;
            SetResetButtonsEnabled(false);
            try
            {
                if (!await VisionRuntime.ResetDataAsync(viewId))
                    throw new InvalidOperationException(Localize("The VisionView no longer exists.",
                        "VisionView không còn tồn tại.", "VisionView가 더 이상 존재하지 않습니다."));
                RefreshResults();
            }
            catch (Exception ex) { ReportResetFailure(ex); }
            finally
            {
                _resetInProgress = false;
                SetResetButtonsEnabled(true);
            }
        }

        private async System.Threading.Tasks.Task ResetAllLogsAsync()
        {
            if (_resetInProgress) return;
            var confirm = MessageBox.Show(this,
                Localize("Start new logs for all VisionViews? Existing history will be kept.",
                    "Bắt đầu log mới cho tất cả VisionView? Lịch sử cũ vẫn được giữ.",
                    "모든 VisionView의 로그를 새로 시작할까요? 기존 이력은 보존됩니다."),
                Localize("Reset all logs", "Reset toàn bộ log", "모든 로그 초기화"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            _resetInProgress = true;
            SetResetButtonsEnabled(false);
            try
            {
                await VisionRuntime.ResetAllDataAsync();
                RefreshResults();
            }
            catch (Exception ex) { ReportResetFailure(ex); }
            finally
            {
                _resetInProgress = false;
                SetResetButtonsEnabled(true);
            }
        }

        private void SetResetButtonsEnabled(bool enabled)
        {
            if (_resetAllLogsButton != null) _resetAllLogsButton.Enabled = enabled;
            foreach (Control card in verdictList.Controls)
                foreach (Control control in card.Controls)
                    if (control is Button button && button.Name == "resetLogButton") button.Enabled = enabled;
        }

        private void ReportResetFailure(Exception ex)
        {
            VisionRuntime.Log(ex);
            MessageBox.Show(this,
                Localize("Could not reset the log. Details were written to the application log.",
                    "Không thể reset log. Chi tiết lỗi đã được ghi vào log ứng dụng.",
                    "로그를 초기화하지 못했습니다. 자세한 내용은 앱 로그에 기록되었습니다.") + "\r\n\r\n" + ex.Message,
                "VisionViewers", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ConfigurePlcTimer()
        {
            var settings = AppSettingsService.Read();
            _triggerReadIntervalMs = settings.TriggerReadIntervalMs;
            _connectReadIntervalMs = settings.ConnectReadIntervalMs;
            _timerPlc.Interval = Math.Max(20, Math.Min(_triggerReadIntervalMs, _connectReadIntervalMs));
            _lastTriggerRead = DateTime.MinValue;
            _lastConnectRead = DateTime.MinValue;
            _timerPlc.Start();
        }

        private async System.Threading.Tasks.Task PlcTimerTickAsync()
        {
            if (_plcTimerTickBusy || IsDisposed || Disposing) return;
            _plcTimerTickBusy = true;
            reconnectPlcButton.Enabled = false;
            try
            {
                var now = DateTime.UtcNow;
                if ((now - _lastConnectRead).TotalMilliseconds >= _connectReadIntervalMs)
                {
                    _lastConnectRead = now;
                    await CheckPlcConnectionAsync();
                }

                now = DateTime.UtcNow;
                if ((now - _lastTriggerRead).TotalMilliseconds >= _triggerReadIntervalMs)
                {
                    _lastTriggerRead = now;
                    var client = _plcClient;
                    if (_plcConnected && client != null && client.IsConnected)
                    {
                        foreach (var view in _views.Values.OfType<VisionViewers.UserControlls.VisionView>().ToArray())
                        {
                            if (IsDisposed || !ReferenceEquals(client, _plcClient)) break;
                            await view.PollPlcTriggerAsync(client);
                            if (!client.IsConnected)
                            {
                                _plcConnectionError = "Kết nối MC Protocol 3E đã bị ngắt khi đọc trigger.";
                                DisposePlcClient();
                                setPlcStatus();
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _plcConnectionError = ex.Message;
                _plcConnected = false;
                VisionRuntime.Log(ex);
                setPlcStatus();
            }
            finally
            {
                _plcTimerTickBusy = false;
                if (!IsDisposed && !Disposing)
                    reconnectPlcButton.Enabled = _hasPlcConfiguration;
            }
        }

        private string GetPlcProbeAddress() =>
            _visionViewModels.Select(x => x.PLCTriggerAddress).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "D0";

        private async System.Threading.Tasks.Task CheckPlcConnectionAsync()
        {
            if (_plcConnecting) return;
            var client = _plcClient;
            if (client == null || !client.IsConnected)
            {
                await ConnectPlcAsync();
                return;
            }

            try
            {
                await System.Threading.Tasks.Task.Run(() => client.ReadTrigger(GetPlcProbeAddress()));
                if (ReferenceEquals(client, _plcClient))
                {
                    _plcConnected = client.IsConnected;
                    _plcConnectionError = null;
                    setPlcStatus();
                }
            }
            catch (Exception ex)
            {
                if (!ReferenceEquals(client, _plcClient)) return;
                _plcConnectionError = ex.Message;
                DisposePlcClient();
                setPlcStatus();
            }
        }

        private sealed class PlcConnectionAttempt
        {
            public IPlcClient Client { get; set; }
            public string Error { get; set; }
            public bool Success { get { return Client != null && Client.IsConnected && string.IsNullOrEmpty(Error); } }
        }

        private void setPlcStatus()
        {
            if (_plcConnecting)
            {
                plcStatusLabel.Text = Localize("PLC · Connecting MC 3E…", "PLC · Đang kết nối MC 3E…", "PLC · MC 3E 연결 중…");
                plcStatusLabel.ForeColor = Muted;
            }
            else if (_plcConnected)
            {
                plcStatusLabel.Text = Localize("PLC · Connected MC 3E", "PLC · Đã kết nối MC 3E", "PLC · MC 3E 연결됨");
                plcStatusLabel.ForeColor = StudioTheme.Success;
            }
            else
            {
                plcStatusLabel.Text = string.IsNullOrWhiteSpace(_plcConnectionError)
                    ? Localize("PLC · Disconnected", "PLC · Chưa kết nối", "PLC · 연결 안 됨")
                    : Localize("PLC · Connection error: ", "PLC · Kết nối lỗi: ", "PLC · 연결 오류: ") + _plcConnectionError;
                plcStatusLabel.ForeColor = Color.IndianRed;
            }
        }

        private async System.Threading.Tasks.Task ConnectPlcAsync()
        {
            if (_plcConnecting || IsDisposed || Disposing) return;
            _plcConnecting = true;
            _plcConnected = false;
            _plcConnectionError = null;
            bool canReconnect = false;
            reconnectPlcButton.Enabled = false;
            setPlcStatus();

            try
            {
                Models.PLCModel plc = null;
                try { plc = PLCService.GetAll().FirstOrDefault(); }
                catch (Exception ex)
                {
                    VisionRuntime.Log(ex);
                    _plcConnectionError = "Không đọc được cấu hình PLC: " + ex.Message;
                    return;
                }

                canReconnect = plc != null;
                _hasPlcConfiguration = canReconnect;
                if (plc == null)
                {
                    DisposePlcClient();
                    _plcConnectionError = "Chưa cấu hình";
                    return;
                }

                var attempt = await System.Threading.Tasks.Task.Run(() =>
                {
                    IPlcClient client = new Mc3EClient(plc.IP, plc.Port);
                    try
                    {
                        client.Connect();
                        if (!client.IsConnected)
                            throw new InvalidOperationException("Không mở được kết nối TCP tới PLC.");
                        // Confirm MC 3E against a configured trigger register, or D0 if none exists.
                        client.ReadTrigger(GetPlcProbeAddress());
                        return new PlcConnectionAttempt { Client = client };
                    }
                    catch (Exception ex)
                    {
                        client.Dispose();
                        return new PlcConnectionAttempt { Error = ex.Message };
                    }
                });

                if (IsDisposed || Disposing)
                {
                    attempt.Client?.Dispose();
                    return;
                }

                DisposePlcClient();
                if (attempt.Success)
                {
                    _plcClient = attempt.Client;
                    _plcConnected = true;
                }
                else _plcConnectionError = attempt.Error;
            }
            finally
            {
                _plcConnecting = false;
                if (!IsDisposed && !Disposing)
                {
                    reconnectPlcButton.Enabled = canReconnect && !_plcTimerTickBusy;
                    setPlcStatus();
                }
            }
        }

        private void DisposePlcClient()
        {
            var client = _plcClient;
            _plcClient = null;
            _plcConnected = false;
            try { client?.Dispose(); }
            catch (Exception ex) { VisionRuntime.Log(ex); }
        }

        private async void OpenVisionJobEditor(object sender, EventArgs e)
        {
            if (VisionRuntime.PendingRuns != 0 || _plcTimerTickBusy || _plcConnecting)
            {
                MessageBox.Show(this, Localize("Wait for the current runtime and PLC operation to finish before editing the job.", "Vui lòng đợi lượt runtime và thao tác PLC hiện tại hoàn tất trước khi sửa job.", "작업을 편집하기 전에 현재 런타임 및 PLC 작업이 완료될 때까지 기다려 주세요."));
                return;
            }

            var selectedView = visionViewComboBox.SelectedItem as VisionViewModel;
            var flowName = selectedView == null ? null : selectedView.Flow;
            if (string.IsNullOrWhiteSpace(flowName) || !VisionRuntime.FlowNames.Contains(flowName))
                flowName = VisionRuntime.FlowNames.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(flowName) || VM.Core.VmSolution.Instance == null)
            {
                MessageBox.Show(this, Localize("No loaded VisionMaster Flow is available.", "Không có Flow VisionMaster đang được nạp.", "로드된 VisionMaster Flow가 없습니다."));
                return;
            }

            _timerPlc.Stop();
            DisposePlcClient();
            editVisionJobButton.Enabled = false;
            DisposeVisionViews();
            try
            {
                using (var editor = new VisionJobEditorForm(flowName, _language))
                    editor.ShowDialog(this);
            }
            catch (Exception ex) { ReportActionFailure(ex); }
            finally
            {
                if (!VisionRuntime.RefreshFlows())
                    ReportActionFailure(new InvalidOperationException(VisionRuntime.LoadError ?? VisionRuntime.Status ?? "Không thể làm mới Flow."));
                ReloadVisionViews();
                try { await ConnectPlcAsync(); }
                catch (Exception ex) { ReportActionFailure(ex); }
                ConfigurePlcTimer();
                editVisionJobButton.Enabled = true;
            }
        }

        private async void OpenSettings(object sender, EventArgs e)
        {
            if (VisionRuntime.PendingRuns != 0)
            {
                MessageBox.Show(this, Localize("Wait for all triggers to finish before opening Settings.", "Vui lòng đợi các lượt Trigger hoàn tất trước khi mở Settings.", "설정을 열기 전에 모든 트리거가 완료될 때까지 기다려 주세요."));
                return;
            }
            using (var settings = new FormSetting())
            {
                try
                {
                    settings.ShowDialog(this);
                    if (settings.RestartRequested)
                    {
                        RestartRequested = true;
                        Close();
                        return;
                    }
                    var languageSettings = AppSettingsService.Read();
                    _language = languageSettings.Language;
                    ApplyMainLanguage();
                    if (settings.SettingsSaved)
                    {
                        ReloadVisionViews();
                        await ConnectPlcAsync();
                    }
                    ConfigurePlcTimer();
                }
                catch (Exception ex) { ReportActionFailure(ex); }
            }
        }

        private void ReportActionFailure(Exception ex)
        {
            VisionRuntime.Log(ex);
            if (IsDisposed || Disposing) return;
            MessageBox.Show(this,
                Localize("The action failed. Details were written to the log.",
                    "Thao tác không thành công. Chi tiết đã được ghi vào log.",
                    "작업에 실패했습니다. 자세한 내용은 로그에 기록되었습니다.") + "\r\n\r\n" + ex.Message,
                "VisionViewers", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void DisposeVisionViews()
        {
            _focusedView = null;
            foreach (var view in _views.Values.ToArray())
            {
                renderGrid.Controls.Remove(view);
                view.Dispose();
            }
            _views.Clear();
        }

        private void ReloadVisionViews()
        {
            var selectedId = (visionViewComboBox.SelectedItem as VisionViewModel)?.Id;
            _visionViewModels = VisionViewService.GetVisionViewModels();
            var ids = new HashSet<int>(_visionViewModels.Select(solution => solution.Id));
            _hiddenVisionViewIds.RemoveWhere(id => !ids.Contains(id));
            renderGrid.SuspendLayout();
            try
            {
                foreach (var id in _views.Keys.Where(id => !ids.Contains(id)).ToList())
                {
                    var view = _views[id];
                    if (_focusedView == view) _focusedView = null;
                    renderGrid.Controls.Remove(view);
                    view.Dispose();
                    _views.Remove(id);
                }

                foreach (var solution in _visionViewModels)
                {
                    if (!_views.TryGetValue(solution.Id, out var view))
                    {
                        view = CreateVisionViewControl(solution);
                        WireFocusGesture(view);
                        _views.Add(solution.Id, view);
                    }
                    UpdateViewInfo(view, solution);
                }

                LayoutVisionViews();
            }
            finally
            {
                renderGrid.ResumeLayout(true);
            }

            visionViewComboBox.DisplayMember = nameof(VisionViewModel.Name);
            visionViewComboBox.ValueMember = nameof(VisionViewModel.Id);
            visionViewComboBox.DataSource = _visionViewModels;
            if (selectedId.HasValue && ids.Contains(selectedId.Value))
                visionViewComboBox.SelectedValue = selectedId.Value;
            RefreshResults();
        }

        private void FocusView(Control view)
        {
            _focusedView = view;
            LayoutVisionViews();
        }

        private void ToggleStationPanel(object sender, EventArgs e) => SaveLayout(() =>
        {
            AppSettingsService.SaveRightPanel(_stationPanelVisible);
            SetRightPanel(!_stationPanelVisible);
        });

        private void SaveLayout(Action change)
        {
            try { change(); }
            catch (Exception ex) { VisionRuntime.Log(ex); MessageBox.Show(this, "Không lưu được bố cục: " + ex.Message); }
        }

        private void SetFooter(bool visible)
        {
            _footerVisible = visible;
            rootLayout.RowStyles[2].Height = visible ? 230 : 0;
            historyLayout.Visible = visible;
            _toggleFooter.Text = visible ? Localize("Hide history", "Ẩn lịch sử", "이력 숨기기") : Localize("Show history", "Hiện lịch sử", "이력 표시");
        }
        private void SetRightPanel(bool visible)
        {
            _stationPanelVisible = visible;
            rootLayout.SuspendLayout();
            stationPanel.Visible = _stationPanelVisible;
            rootLayout.ColumnStyles[1].Width = _stationPanelVisible ? StationPanelWidth : 0;
            togglePanelButton.Text = _stationPanelVisible ? Localize("Hide panel", "Ẩn thông số", "패널 숨기기") : Localize("Show panel", "Hiện thông số", "패널 표시");
            rootLayout.ResumeLayout(true);
        }

        private Control CreateVisionViewControl(VisionViewModel solution)
        {
            var view = new VisionViewers.UserControlls.VisionView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 10)
            };
            view.Info = solution;
            view.RunCompleted += (sender, e) => RefreshResults();
            view.ResultWriteRequested += WriteMappedResultsAsync;
            return view;
        }

        private static void UpdateViewInfo(Control control, VisionViewModel solution)
        {
            var view = control as VisionViewers.UserControlls.VisionView;
            if (view != null) view.Info = solution;
        }

        private async System.Threading.Tasks.Task<string> WriteMappedResultsAsync(int viewId, IList<ResultValue> values, bool? verdict, string verdictAddress)
        {
            var mappings = MapPLCService.GetByVisionViewId(viewId)
                .Where(mapping => !mapping.IsTrigger && (mapping.AccessType & VisionViewers.Enum.PlcAccessTypeEnum.Write) == VisionViewers.Enum.PlcAccessTypeEnum.Write &&
                    !string.IsNullOrWhiteSpace(mapping.ColumnName)).ToList();
            if (mappings.Count == 0 && (!verdict.HasValue || string.IsNullOrWhiteSpace(verdictAddress)))
                return LogPlcResultWrite(viewId, "Không có mapping Write hoặc OK/NG address; không ghi PLC.");

            var client = _plcClient;
            if (!_plcConnected || client == null || !client.IsConnected)
                return LogPlcResultWrite(viewId, "PLC chưa kết nối; không ghi kết quả.");

            var multiplier = AppSettingsService.Read().PlcResultMultiplier;
            var byName = (values ?? Array.Empty<ResultValue>()).Where(value => value != null)
                .GroupBy(value => value.ColumnName ?? string.Empty, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.First().Value, StringComparer.Ordinal);
            var messages = new List<string>();
            foreach (var mapping in mappings)
            {
                if (!byName.TryGetValue(mapping.ColumnName, out var text) || string.IsNullOrWhiteSpace(text))
                {
                    messages.Add(mapping.ColumnName + " không có giá trị; bỏ qua " + mapping.AddressRegister + ".");
                    continue;
                }
                if (!decimal.TryParse(text, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var numericValue))
                {
                    messages.Add(mapping.ColumnName + " = '" + text + "' không phải số hợp lệ; bỏ qua " + mapping.AddressRegister + ".");
                    continue;
                }
                try
                {
                    var value = ScalePlcResult(numericValue, multiplier);
                    var address = Mc3EClient.ParseRegisterAddress(mapping.AddressRegister);
                    await System.Threading.Tasks.Task.Run(() =>
                    {
                        if (Mc3EClient.IsBitDevice(address.Device))
                        {
                            if (numericValue * multiplier != 0 && numericValue * multiplier != 1)
                                throw new InvalidOperationException("Giá trị bit sau nhân chỉ nhận chính xác 0 hoặc 1.");
                            client.WriteBits(address.Device, address.Address, new[] { value == 1 });
                        }
                        else client.WriteWords(address.Device, address.Address, new[] { unchecked((ushort)value) });
                    });
                    messages.Add(mapping.ColumnName + " = " + text + " × " + multiplier.ToString(System.Globalization.CultureInfo.InvariantCulture) + " → đã ghi Int16 " + value.ToString(System.Globalization.CultureInfo.InvariantCulture) + " vào " + mapping.AddressRegister + ".");
                }
                catch (Exception ex)
                {
                    VisionRuntime.Log(ex);
                    messages.Add("Ghi " + mapping.AddressRegister + " thất bại: " + ex.Message);
                    if (!client.IsConnected)
                    {
                        _plcConnectionError = ex.Message;
                        _plcConnected = false;
                        setPlcStatus();
                        break;
                    }
                }
            }
            if (verdict.HasValue && !string.IsNullOrWhiteSpace(verdictAddress))
            {
                try
                {
                    var address = Mc3EClient.ParseRegisterAddress(verdictAddress);
                    await System.Threading.Tasks.Task.Run(() =>
                    {
                        if (Mc3EClient.IsBitDevice(address.Device))
                            client.WriteBits(address.Device, address.Address, new[] { verdict.Value });
                        else
                            client.WriteWords(address.Device, address.Address, new ushort[] { verdict.Value ? (ushort)1 : (ushort)0 });
                    });
                    messages.Add("Tool Boolean OK/NG = " + (verdict.Value ? "OK (1)" : "NG (0)") + " → đã ghi " + verdictAddress + ".");
                }
                catch (Exception ex)
                {
                    VisionRuntime.Log(ex);
                    messages.Add("Ghi OK/NG vào " + verdictAddress + " thất bại: " + ex.Message);
                    if (!client.IsConnected)
                    {
                        _plcConnectionError = ex.Message;
                        _plcConnected = false;
                        setPlcStatus();
                    }
                }
            }
            return LogPlcResultWrite(viewId, string.Join(" ", messages));
        }
        // Truncate toward zero only after scaling. Never round, clamp, or wrap on overflow.
        internal static short ScalePlcResult(decimal result, decimal multiplier)
        {
            var integerValue = decimal.Truncate(checked(result * multiplier));
            if (integerValue < short.MinValue || integerValue > short.MaxValue)
                throw new OverflowException("Kết quả × hệ số vượt giới hạn Int16 (-32768 đến 32767); không ghi PLC.");
            return (short)integerValue;
        }

        private static string LogPlcResultWrite(int viewId, string message)
        {
            try { LoggingService.Add("VisionView #" + viewId + " — " + message, VisionViewers.Enum.LoggingTypeEnum.PLC); }
            catch (Exception ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); }
            return message;
        }

        private void WireFocusGesture(Control control)
        {
            var visionView = control as VisionViewers.UserControlls.VisionView;
            if (visionView == null) return;

            // Focus the VisionView container, never one of its internal controls.
            // Its own gesture forwards double-clicks from the renderer to this event.
            visionView.ToggleFocusRequested += (sender, e) =>
                FocusView(_focusedView == visionView ? null : visionView);
            visionView.HideViewRequested += (sender, e) => HideVisionView(visionView);
        }

        private void HideVisionView(UserControlls.VisionView view)
        {
            if (view?.Info == null) return;
            _hiddenVisionViewIds.Add(view.Info.Id);
            if (ReferenceEquals(_focusedView, view)) _focusedView = null;
            LayoutVisionViews();
        }

        private void ShowHiddenViewsMenu(object sender, EventArgs e)
        {
            var hidden = _visionViewModels.Where(solution => _hiddenVisionViewIds.Contains(solution.Id)).ToList();
            if (hidden.Count == 0) return;

            if (_hiddenViewsMenu != null)
            {
                _hiddenViewsMenu.Dispose();
                _hiddenViewsMenu = null;
            }

            var menu = new ContextMenuStrip();
            _hiddenViewsMenu = menu;
            foreach (var solution in hidden)
            {
                int viewId = solution.Id;
                var item = new ToolStripMenuItem(solution.Name + " — " + Localize("Show", "Hiện", "표시"));
                item.Click += (menuSender, menuEvent) => ShowVisionView(viewId);
                menu.Items.Add(item);
            }
            if (hidden.Count > 1)
            {
                menu.Items.Add(new ToolStripSeparator());
                var showAll = new ToolStripMenuItem(Localize("Show all", "Hiện tất cả", "모두 표시"));
                showAll.Click += (menuSender, menuEvent) => ShowAllVisionViews();
                menu.Items.Add(showAll);
            }
            menu.Show(_showHiddenViewsButton, new Point(0, _showHiddenViewsButton.Height));
        }

        private void ShowVisionView(int viewId)
        {
            if (!_hiddenVisionViewIds.Remove(viewId)) return;
            _focusedView = null;
            LayoutVisionViews();
        }

        private void ShowAllVisionViews()
        {
            if (_hiddenVisionViewIds.Count == 0) return;
            _hiddenVisionViewIds.Clear();
            _focusedView = null;
            LayoutVisionViews();
        }

        private void SetHiddenViewsButtonState()
        {
            if (_showHiddenViewsButton == null) return;
            int hiddenCount = _hiddenVisionViewIds.Count;
            _showHiddenViewsButton.Enabled = hiddenCount != 0;
            string accessibleName = Localize("Show hidden VisionViews", "Hiện VisionView đã ẩn", "숨긴 VisionView 표시") + " (" + hiddenCount + ")";
            _showHiddenViewsButton.AccessibleName = accessibleName;
            _hiddenViewsToolTip.SetToolTip(_showHiddenViewsButton, accessibleName);
        }

        private void LayoutVisionViews()
        {
            var available = _visionViewModels
                .Where(solution => !_hiddenVisionViewIds.Contains(solution.Id) && _views.ContainsKey(solution.Id))
                .Select(solution => _views[solution.Id]).ToList();
            if (_focusedView != null && !available.Contains(_focusedView)) _focusedView = null;
            var visible = _focusedView == null ? available : new List<Control> { _focusedView };
            noViewsLabel.Text = _visionViewModels.Count == 0
                ? Localize("No VisionView. Add a view in Settings.", "Chưa có VisionView. Thêm view trong Cài đặt.", "VisionView가 없습니다. 설정에서 뷰를 추가하세요.")
                : Localize("All VisionViews are hidden. Use the grid button to show one.", "Tất cả VisionView đang ẩn. Dùng nút lưới để hiện lại.", "모든 VisionView가 숨겨져 있습니다. 그리드 버튼으로 다시 표시하세요.");
            restoreGridButton.Visible = _focusedView != null;
            restoreGridButton.Text = Localize("Restore grid", "Về lưới", "그리드로 돌아가기");
            SetHiddenViewsButtonState();

            renderGrid.SuspendLayout();
            try
            {
                // Detach all controls before rebuilding the grid, including when all views are hidden.
                foreach (var view in _views.Values)
                {
                    view.Visible = false;
                    if (ReferenceEquals(view.Parent, renderGrid)) renderGrid.Controls.Remove(view);
                }

                noViewsLabel.Visible = visible.Count == 0;
                renderGrid.Visible = visible.Count != 0;
                renderGrid.Height = Math.Max(cameraArea.ClientSize.Height, 164);
                if (visible.Count == 0) return;

                int columns = visible.Count <= 4
                    ? Math.Min(visible.Count, 2)
                    : Math.Min(visible.Count, Math.Max(1, Math.Min(3, (cameraArea.Width - 18) / 315)));
                int rows = (visible.Count + columns - 1) / columns;
                renderGrid.ColumnCount = columns;
                renderGrid.RowCount = rows;
                renderGrid.ColumnStyles.Clear();
                renderGrid.RowStyles.Clear();
                for (int i = 0; i < columns; i++) renderGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
                for (int i = 0; i < rows; i++) renderGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
                for (int i = 0; i < visible.Count; i++)
                {
                    var view = visible[i];
                    if (view is UserControlls.VisionView visionView)
                        visionView.SetFocusedLayout(ReferenceEquals(_focusedView, visionView),
                            Localize("Expand view", "Phóng to view", "뷰 확대"),
                            Localize("Restore view", "Thu nhỏ view", "뷰 복원"),
                            Localize("Hide VisionView", "Ẩn VisionView", "VisionView 숨기기"));
                    renderGrid.Controls.Add(view, i % columns, i / columns);
                    view.Visible = true;
                }
                renderGrid.Height = Math.Max(cameraArea.ClientSize.Height, rows * 164);
            }
            finally
            {
                renderGrid.ResumeLayout(true);
            }
        }

        private void RebuildVerdictCards()
        {
            verdictList.SuspendLayout();
            try
            {
                foreach (Control card in verdictList.Controls.Cast<Control>().ToArray()) card.Dispose();
                verdictList.RowStyles.Clear();
                verdictList.RowCount = Math.Max(1, _visionViewModels.Count);
                for (int i = 0; i < _visionViewModels.Count; i++)
                {
                    verdictList.RowStyles.Add(new RowStyle(SizeType.Absolute, 94));
                    verdictList.Controls.Add(CreateVerdictCard(_visionViewModels[i]), 0, i);
                }
            }
            finally
            {
                verdictList.ResumeLayout(true);
            }
        }

        private static TableLayoutPanel CreateLayout(int columns, int rows)
        {
            return new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = columns, RowCount = rows };
        }

        private static Label TextLabel(string text, float points = 10, bool bold = false, Color? color = null)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                ForeColor = color ?? Ink,
                Font = new Font("Segoe UI", points, bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        private void RefreshResults()
        {
            RefreshHistory();
            try { RebuildVerdictCards(); }
            catch (Exception ex) { VisionRuntime.Log(ex); }
        }

        private void InitializeHistoryRowCount()
        {
            var countLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(0) };
            countLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19));
            countLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            countLayout.Controls.Add(TextLabel("Số dòng hiển thị", 9, false, Muted), 0, 0);
            _historyRowCount.Dock = DockStyle.Left;
            countLayout.Controls.Add(_historyRowCount, 0, 1);
            historyFilters.Controls.Add(countLayout, 3, 0);
        }

        private void ConfigureHistoryGrid()
        {
            resultsGrid.Dock = DockStyle.Fill;
            resultsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            resultsGrid.AutoGenerateColumns = false;
            resultsGrid.Columns.Clear();
            AddHistoryColumn("Date", "Ngày", 105);
            AddHistoryColumn("Time", "Giờ", 85);
            AddHistoryColumn("IsOk", "OK/NG", 75);
        }

        private void AddHistoryColumn(string name, string header, int width)
        {
            resultsGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = width
            });
        }

        private void ExportHistory(object sender, EventArgs e)
        {
            if (!(visionViewComboBox.SelectedItem is VisionViewModel view)) return;
            using (var dialog = new SaveFileDialog
            {
                Title = "Xuất lịch sử ra Excel",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = "LichSu_" + MakeSafeFileName(view.Name) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx",
                DefaultExt = "xlsx",
                AddExtension = true,
                OverwritePrompt = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var columns = GetConfiguredHistoryColumns(view.Id);
                    var day = resultsDatePicker.Value.Date;
                    var maxRows = Decimal.ToInt32(_historyRowCount.Value);
                    var rows = resultsFilterComboBox.SelectedIndex == 1
                        ? ResultService.GetByDate(view.Id, day.ToUniversalTime(), day.AddDays(1).ToUniversalTime()).Take(maxRows).ToList()
                        : ResultService.GetLatest(view.Id, maxRows);
                    var headers = new List<string> { "Ngày", "Giờ" };
                    headers.AddRange(columns.Select(column => column.Name));
                    headers.Add("OK/NG");
                    var data = rows.Select(row =>
                    {
                        var localTime = DateTimeOffset.FromUnixTimeMilliseconds(row.CreateDateTime).ToLocalTime();
                        var valuesByName = (row.Value ?? Array.Empty<ResultValue>())
                            .GroupBy(value => value.ColumnName ?? string.Empty)
                            .ToDictionary(group => group.Key, group => group.First().Value);
                        var cells = new List<string> { localTime.ToString("dd/MM/yyyy"), localTime.ToString("HH:mm:ss") };
                        foreach (var column in columns)
                            cells.Add(valuesByName.TryGetValue(column.Name, out var value) ? value ?? string.Empty : string.Empty);
                        cells.Add(row.IsOk ? "OK" : "NG");
                        return (IList<string>)cells;
                    }).ToList();
                    ExcelExportService.Write(dialog.FileName, headers, data);
                    MessageBox.Show(this, "Đã xuất " + rows.Count + " dòng ra Excel.", "Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    VisionRuntime.Log(ex);
                    MessageBox.Show(this, "Không thể xuất Excel: " + ex.Message, "Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string MakeSafeFileName(string name)
        {
            foreach (var invalid in System.IO.Path.GetInvalidFileNameChars()) name = name.Replace(invalid, '_');
            return string.IsNullOrWhiteSpace(name) ? "VisionView" : name;
        }

        private static List<GridColumnSetting> GetConfiguredHistoryColumns(int visionViewId)
        {
            var setting = VisionViewSettingService.GetByVisionViewId(visionViewId).FirstOrDefault();
            var columns = setting == null || string.IsNullOrWhiteSpace(setting.ColumnsJson)
                ? new List<GridColumnSetting>()
                : JsonConvert.DeserializeObject<List<GridColumnSetting>>(setting.ColumnsJson) ?? new List<GridColumnSetting>();
            return columns.OrderBy(column => column.Order).ToList();
        }
        private void RefreshHistory()
        {
            resultsGrid.Rows.Clear();
            if (!(visionViewComboBox.SelectedItem is VisionViewModel view)) return;
            try
            {
                var configuredColumns = GetConfiguredHistoryColumns(view.Id);

                // Rebuild only dynamic result columns, retaining the fixed date/time/verdict columns.
                while (resultsGrid.Columns.Count > 3) resultsGrid.Columns.RemoveAt(2);
                foreach (var column in configuredColumns)
                    resultsGrid.Columns.Insert(resultsGrid.Columns.Count - 1, new DataGridViewTextBoxColumn
                    {
                        Name = "Result_" + column.Order,
                        HeaderText = column.Name,
                        ReadOnly = true,
                        SortMode = DataGridViewColumnSortMode.NotSortable,
                        MinimumWidth = 80,
                        Width = 120
                    });

                var maxRows = Decimal.ToInt32(_historyRowCount.Value);
                var day = resultsDatePicker.Value.Date;
                var rows = resultsFilterComboBox.SelectedIndex == 1
                    ? ResultService.GetByDate(view.Id, day.ToUniversalTime(), day.AddDays(1).ToUniversalTime()).Take(maxRows).ToList()
                    : ResultService.GetLatest(view.Id, maxRows);
                foreach (var row in rows)
                {
                    var localTime = DateTimeOffset.FromUnixTimeMilliseconds(row.CreateDateTime).ToLocalTime();
                    var valuesByName = (row.Value ?? Array.Empty<ResultValue>())
                        .GroupBy(x => x.ColumnName ?? string.Empty)
                        .ToDictionary(g => g.Key, g => g.First().Value);
                    var cells = new List<object> { localTime.ToString("dd/MM/yyyy"), localTime.ToString("HH:mm:ss") };
                    foreach (var column in configuredColumns)
                        cells.Add(valuesByName.TryGetValue(column.Name, out var value) ? value : string.Empty);
                    cells.Add(row.IsOk ? "OK" : "NG");
                    resultsGrid.Rows.Add(cells.ToArray());
                }
            }
            catch (Exception ex) { VisionRuntime.Log(ex); }
        }
        private Control CreateVerdictCard(VisionViewModel solution)
        {
            var card = CreateLayout(2, 3);
            card.Margin = new Padding(0, 0, 0, 7);
            card.Padding = new Padding(9, 7, 9, 5);
            card.BackColor = StudioTheme.Raised;
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            var title = TextLabel(solution.Name, 9, true);
            card.Controls.Add(title, 0, 0);
            card.SetColumnSpan(title, 2);

            var verdict = TextLabel("—", 11, true, Muted);
            verdict.TextAlign = ContentAlignment.MiddleCenter;
            verdict.Margin = new Padding(0, 2, 0, 3);
            var results = ResultService.GetCurrentVersion(solution.Id);
            StyleVerdict(verdict, results.FirstOrDefault()?.IsOk);
            card.Controls.Add(verdict, 0, 1);

            var resetButton = new Button
            {
                Name = "resetLogButton",
                Dock = DockStyle.Fill,
                Margin = new Padding(3, 2, 0, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = StudioTheme.Surface,
                ForeColor = StudioTheme.Text,
                Font = new Font("Segoe UI", 8F),
                Tag = solution.Id,
                Text = Localize("Reset log", "Reset log", "로그 초기화")
            };
            resetButton.FlatAppearance.BorderColor = StudioTheme.Border;
            resetButton.Click += async (sender, e) => await ResetLogAsync(solution.Id);
            resetButton.Enabled = !_resetInProgress;
            card.Controls.Add(resetButton, 1, 1);

            var counts = CreateLayout(3, 1);
            var captions = new[]
            {
                Localize("Total", "Tổng", "전체"),
                Localize("OK", "OK", "OK"),
                Localize("NG", "NG", "NG")
            };
            for (int i = 0; i < captions.Length; i++)
            {
                counts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
                int count = i == 0 ? results.Count : results.Count(r => r.IsOk == (i == 1));
                counts.Controls.Add(TextLabel(captions[i] + "  " + count.ToString("N0"), 8, false, Muted), i, 0);
            }
            card.Controls.Add(counts, 0, 2);
            card.SetColumnSpan(counts, 2);
            return card;
        }
        // Presentation only: null means there is no result to display yet.
        private static void StyleVerdict(Label verdict, bool? isOk)
        {
            verdict.Text = !isOk.HasValue ? "—" : isOk.Value ? "OK" : "NG";
            verdict.AccessibleName = !isOk.HasValue ? "Chưa có kết quả" : verdict.Text;
            verdict.ForeColor = !isOk.HasValue ? Muted : isOk.Value ? VisionViewers.StudioTheme.Success : VisionViewers.StudioTheme.Danger;
            verdict.BackColor = !isOk.HasValue ? Surface : isOk.Value ? VisionViewers.StudioTheme.SuccessBackground : VisionViewers.StudioTheme.DangerBackground;
        }

    }
}





