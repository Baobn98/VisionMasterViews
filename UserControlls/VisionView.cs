using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using VisionViewers.Models;
using VisionViewers.Services;
using VM.Core;

namespace VisionViewers.UserControlls
{
    public partial class VisionView : UserControl
    {
        private VisionViewModel _info;
        private VmProcedure _procedure;
        private IList<VisionRuntime.Tool> _tools;
        private bool _started, _binding, _busy;
        private bool _plcTriggerInProgress;
        private bool _plcTriggerLatched;
        private string _plcTriggerLatchAddress;
        private Button _hideViewButton;

        public VisionView()
        {
            InitializeComponent();
            ApplyStudioAppearance();
            WireFocusGesture(this);
        }

        private void ApplyStudioAppearance()
        {
            SuspendLayout();
            Font = new System.Drawing.Font("Segoe UI", 9F);
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            toolbarLayout.SuspendLayout();
            toolbarLayout.Controls.Remove(cmbTool);
            toolbarLayout.Controls.Remove(btnTrigger);
            toolbarLayout.ColumnStyles.Clear();
            toolbarLayout.ColumnCount = 4;
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 7));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30));
            toolbarLayout.SetCellPosition(btnToggleView, new TableLayoutPanelCellPosition(2, 0));
            _hideViewButton = new Button { Name = "btnHideView", Dock = DockStyle.Fill, Margin = new Padding(2, 0, 0, 0) };
            StudioTheme.Button(_hideViewButton);
            StudioIcons.Set(_hideViewButton, "x", 14);
            _hideViewButton.Click += (sender, e) => HideViewRequested?.Invoke(this, EventArgs.Empty);
            toolbarLayout.Controls.Add(_hideViewButton, 3, 0);
            toolbarLayout.BackColor = StudioTheme.Raised;
            toolbarLayout.Padding = new Padding(8, 4, 8, 4);
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            pnlAccent.Margin = new Padding(0, 7, 4, 7);
            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
                Margin = Padding.Empty, Padding = new Padding(8, 5, 8, 5), BackColor = StudioTheme.Surface
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            footer.Controls.Add(new Label { Text = "Tool", Dock = DockStyle.Fill,
                ForeColor = StudioTheme.Muted, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            cmbTool.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbTool.BackColor = StudioTheme.Input;
            cmbTool.ForeColor = StudioTheme.Text;
            cmbTool.FlatStyle = FlatStyle.Flat;
            cmbTool.Margin = new Padding(0, 0, 8, 0);
            footer.Controls.Add(cmbTool, 1, 0);
            footer.Controls.Add(btnTrigger, 2, 0);
            btnTrigger.Margin = Padding.Empty;
            StudioTheme.Button(btnTrigger, true);
            StudioTheme.Button(btnToggleView);
            StudioIcons.Set(btnTrigger, "zap", 16);
            btnTrigger.Text = string.Empty;
            btnTrigger.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btnTrigger.AccessibleName = "Trigger";
            viewToolTip.SetToolTip(btnTrigger, "Trigger inspection");
            btnToggleView.Text = string.Empty;
            StudioIcons.Set(btnToggleView, "maximize-2", 14);
            viewToolTip.SetToolTip(btnToggleView, "Phóng to view");
            btnToggleView.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            pnlViewport.Padding = Padding.Empty;
            tableLayoutPanel1.Controls.Add(footer, 0, 2);
            toolbarLayout.ResumeLayout(true);
            ResumeLayout(true);
        }

        public event EventHandler ToggleFocusRequested;
        public event EventHandler HideViewRequested;
        public event EventHandler RunCompleted;
        public event Func<int, IList<ResultValue>, bool?, string, System.Threading.Tasks.Task<string>> ResultWriteRequested;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VisionViewModel Info
        {
            get => _info;
            set
            {
                bool changed = _info?.Id != value?.Id || _info?.Flow != value?.Flow;
                _info = value;
                lblTitle.Text = value?.Name ?? "Vision View";
                if (_started && changed) BindFlow();
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_started || DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            _started = true;
            BindFlow();
        }

        private void BindFlow()
        {
            _binding = true;
            _procedure = null;
            try
            {
                cmbTool.Items.Clear();
                renderControl.vmRenderControl1.ModuleSource = null;
                if (!VisionRuntime.TryGetFlow(Info?.Flow, out _procedure))
                {
                    SetStatus(VisionRuntime.Status ?? "Không tìm thấy Flow: " + Info?.Flow);
                    return;
                }
                _tools = VisionRuntime.GetTools(Info.Flow);
                cmbTool.Items.AddRange(_tools.Cast<object>().ToArray());
                cmbTool.SelectedItem = _tools.FirstOrDefault(t => t.Key == Info.SelectedTool) ?? _tools.FirstOrDefault();
                ApplyRenderer();
                SetStatus(Info.Flow);
                SaveToolSelection();
            }
            catch (Exception ex)
            {
                VisionRuntime.Log(ex);
                SetStatus("Lỗi gắn Flow/Tool: " + ex.Message);
            }
            finally { _binding = false; RefreshControls(); }
        }

        private void cmbTool_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_binding || _procedure == null) return;
            try { ApplyRenderer(); SaveToolSelection(); SetStatus(Info.Flow); }
            catch (Exception ex) { VisionRuntime.Log(ex); SetStatus("Lỗi hiển thị Tool: " + ex.Message); }
        }

        private void ReleaseRenderer()
        {
            if (_procedure == null || renderControl == null || renderControl.IsDisposed) return;
            try { renderControl.vmRenderControl1.ModuleSource = null; }
            catch (Exception ex) { VisionRuntime.Log(ex); }
        }

        private void ApplyRenderer() => renderControl.vmRenderControl1.ModuleSource =
            (cmbTool.SelectedItem as VisionRuntime.Tool)?.Module ?? _procedure;

        private void SaveToolSelection()
        {
            var key = (cmbTool.SelectedItem as VisionRuntime.Tool)?.Key;
            if (key == Info.SelectedTool) return;
            VisionViewService.SaveSelectedTool(Info.Id, Info.Flow, key);
            Info.SelectedTool = key;
        }

        private async void btnTrigger_Click(object sender, EventArgs e)
        {
            if (_plcTriggerInProgress) return;
            try { await RunOneAsync(); }
            catch (Exception ex) { VisionRuntime.Log(ex); SetStatus("Lỗi chạy/đọc kết quả: " + ex.Message); }
        }

        public async System.Threading.Tasks.Task PollPlcTriggerAsync(IPlcClient plc)
        {
            var address = Info?.PLCTriggerAddress;
            var resetTrigger = Info?.PLCTriggerAccessType == Enum.PlcAccessTypeEnum.ReadWrite;
            if (!string.Equals(address, _plcTriggerLatchAddress, StringComparison.OrdinalIgnoreCase))
            {
                _plcTriggerLatchAddress = address;
                _plcTriggerLatched = false;
            }
            if (plc == null || !plc.IsConnected || string.IsNullOrWhiteSpace(address) || _binding || _procedure == null) return;

            bool active;
            try { active = await System.Threading.Tasks.Task.Run(() => plc.ReadTrigger(address)); }
            catch (Exception ex)
            {
                VisionRuntime.Log(ex);
                SetStatus("Lỗi đọc PLC trigger " + address + ": " + ex.Message);
                return;
            }

            if (!active)
            {
                _plcTriggerLatched = false;
                return;
            }
            if (_plcTriggerLatched || _plcTriggerInProgress || _busy) return;

            _plcTriggerLatched = true;
            _plcTriggerInProgress = true;
            RefreshControls();
            try
            {
                if (resetTrigger)
                {
                    await System.Threading.Tasks.Task.Run(() => plc.ResetTrigger(address));
                    // The successful reset acknowledges this trigger; the next ON is a new request.
                    _plcTriggerLatched = false;
                }
                await RunOneAsync();
            }
            catch (Exception ex)
            {
                VisionRuntime.Log(ex);
                SetStatus("Lỗi reset PLC trigger " + address + ": " + ex.Message);
            }
            finally { _plcTriggerInProgress = false; RefreshControls(); }
        }

        private async System.Threading.Tasks.Task RunOneAsync()
        {
            if (_busy || _procedure == null) return;
            _busy = true;
            SetStatus("Đang chờ chạy: " + Info.Flow);
            RefreshControls();
            try
            {
                var status = await VisionRuntime.RunOnceAsync(Info.Id, Info.Flow, _procedure, _tools,
                    () => SetStatus("Đang chạy: " + Info.Flow),
                    RequestResultWriteAsync);
                SetStatus(status);
                RunCompleted?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex) { VisionRuntime.Log(ex); SetStatus("Lỗi chạy/đọc kết quả: " + ex.Message); }
            finally { _busy = false; RefreshControls(); }
        }

        private System.Threading.Tasks.Task<string> RequestResultWriteAsync(IList<ResultValue> values, bool? verdict, string verdictAddress)
        {
            var handler = ResultWriteRequested;
            if (handler == null) return System.Threading.Tasks.Task.FromResult<string>(null);
            if (IsDisposed || Disposing || !IsHandleCreated)
                return System.Threading.Tasks.Task.FromException<string>(new InvalidOperationException(
                    "VisionView is unavailable for result writing."));
            if (!InvokeRequired) return handler(Info.Id, values, verdict, verdictAddress);
            var completion = new System.Threading.Tasks.TaskCompletionSource<string>();
            try
            {
                BeginInvoke(new Action(async () =>
                {
                    try { completion.TrySetResult(await handler(Info.Id, values, verdict, verdictAddress)); }
                    catch (Exception ex) { completion.TrySetException(ex); }
                }));
            }
            catch (Exception ex) { completion.TrySetException(ex); }
            return completion.Task;
        }
        private void RefreshControls()
        {
            btnTrigger.Enabled = !_busy && !_plcTriggerInProgress && _procedure != null;
            cmbTool.Enabled = !_busy && cmbTool.Items.Count > 0;
        }

        private void SetStatus(string text)
        {
            if (!IsDisposed && !Disposing)
                viewToolTip.SetToolTip(lblTitle, text);
        }

        private void btnToggleView_Click(object sender, EventArgs e)
        {
            ToggleFocusRequested?.Invoke(this, EventArgs.Empty);
        }

        internal void SetFocusedLayout(bool focused, string expandText, string restoreText, string hideText)
        {
            string action = focused ? restoreText : expandText;
            btnToggleView.Text = string.Empty;
            StudioIcons.Set(btnToggleView, focused ? "minimize-2" : "maximize-2", 14);
            btnToggleView.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btnToggleView.AccessibleName = action;
            viewToolTip.SetToolTip(btnToggleView, action);
            _hideViewButton.AccessibleName = hideText;
            viewToolTip.SetToolTip(_hideViewButton, hideText);
        }

        private void WireFocusGesture(Control control)
        {
            if (control is ButtonBase || control is ComboBox) return;
            control.DoubleClick += (sender, e) => ToggleFocusRequested?.Invoke(this, EventArgs.Empty);
            foreach (Control child in control.Controls) WireFocusGesture(child);
        }
    }
}
