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

        public VisionView()
        {
            InitializeComponent();
            WireFocusGesture(this);
        }

        public event EventHandler ToggleFocusRequested;
        public event EventHandler RunCompleted;
        public event Func<int, IList<ResultValue>, System.Threading.Tasks.Task<string>> ResultWriteRequested;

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

        private async void btnTrigger_Click(object sender, EventArgs e) => await RunOneAsync();

        public async System.Threading.Tasks.Task PollPlcTriggerAsync(IPlcClient plc)
        {
            var address = Info?.PLCTriggerAddress;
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
            try
            {
                await RunOneAsync();
                await System.Threading.Tasks.Task.Run(() => plc.ResetTrigger(address));
            }
            catch (Exception ex)
            {
                VisionRuntime.Log(ex);
                SetStatus("Lỗi reset PLC trigger " + address + ": " + ex.Message);
            }
            finally { _plcTriggerInProgress = false; }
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

        private System.Threading.Tasks.Task<string> RequestResultWriteAsync(IList<ResultValue> values)
        {
            var handler = ResultWriteRequested;
            if (handler == null) return System.Threading.Tasks.Task.FromResult<string>(null);
            if (!InvokeRequired) return handler(Info.Id, values);
            var completion = new System.Threading.Tasks.TaskCompletionSource<string>();
            try
            {
                BeginInvoke(new Action(async () =>
                {
                    try { completion.TrySetResult(await handler(Info.Id, values)); }
                    catch (Exception ex) { completion.TrySetException(ex); }
                }));
            }
            catch (Exception ex) { completion.TrySetException(ex); }
            return completion.Task;
        }
        private void RefreshControls()
        {
            btnTrigger.Enabled = !_busy && _procedure != null;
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

        internal void SetFocusedLayout(bool focused)
        {
            string action = focused ? "Thu nhỏ view" : "Phóng to view";
            btnToggleView.Text = focused ? "\uE923" : "\uE922";
            btnToggleView.AccessibleName = action;
            viewToolTip.SetToolTip(btnToggleView, action);
        }

        private void WireFocusGesture(Control control)
        {
            if (control is ButtonBase || control is ComboBox) return;
            control.DoubleClick += (sender, e) => ToggleFocusRequested?.Invoke(this, EventArgs.Empty);
            foreach (Control child in control.Controls) WireFocusGesture(child);
        }
    }
}
