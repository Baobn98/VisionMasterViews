using System;
using System.Drawing;
using System.Windows.Forms;
using VM.Core;
using VMControls.Winform.Release;
using VisionViewers.Enum;
using VisionViewers.Services;

namespace VisionViewers
{
    internal sealed class VisionJobEditorForm : Form
    {
        private readonly string _flowName;
        private readonly LanguageType _language;
        private VmMainViewConfigControl _mainViewControl;
        private Label _statusLabel;
        private bool _bindFailed;

        internal VisionJobEditorForm(string flowName, LanguageType language)
        {
            _flowName = flowName;
            _language = language;
            InitializeEditor();
        }

        private string Localize(string english, string vietnamese, string korean)
        {
            return _language == LanguageType.Korean ? korean : _language == LanguageType.Vietnamese ? vietnamese : english;
        }

        private void InitializeEditor()
        {
            Text = Localize("Edit VisionMaster job", "Sửa job VisionMaster", "VisionMaster 작업 편집");
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(960, 640);
            ClientSize = new Size(1280, 820);
            BackColor = StudioTheme.Background;
            ForeColor = StudioTheme.Text;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = StudioTheme.Background,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(12)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = StudioTheme.Surface,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(10, 7, 10, 7)
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));

            var flowLabel = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Text = Localize("Flow", "Flow", "Flow"),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = StudioTheme.Muted
            };
            var flowValue = new Label
            {
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                Text = _flowName,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = StudioTheme.Text
            };
            var actions = new FlowLayoutPanel
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            var closeButton = new Button { AutoSize = false, Size = new Size(96, 32), Text = Localize("Close", "Đóng", "닫기") };
            var saveButton = new Button { AutoSize = false, Size = new Size(112, 32), Text = Localize("Save job", "Lưu job", "작업 저장") };
            StudioTheme.Button(closeButton);
            StudioTheme.Button(saveButton, true);
            closeButton.Click += (sender, e) =>
            {
                Close();
            };
            saveButton.Click += (sender, e) => SaveJob();
            actions.Controls.Add(closeButton);
            actions.Controls.Add(saveButton);
            header.Controls.Add(flowLabel, 0, 0);
            header.Controls.Add(flowValue, 1, 0);
            header.Controls.Add(actions, 2, 0);

            _statusLabel = new Label
            {
                AutoEllipsis = true,
                Dock = DockStyle.Bottom,
                Height = 22,
                Padding = new Padding(4, 2, 4, 0),
                Text = Localize("PLC polling is paused until this window closes.", "Đã tạm dừng polling PLC đến khi đóng cửa sổ này.", "이 창을 닫을 때까지 PLC 폴링이 일시 중지됩니다."),
                ForeColor = StudioTheme.Muted
            };

            _mainViewControl = new VmMainViewConfigControl { Dock = DockStyle.Fill };
            var content = new Panel { Dock = DockStyle.Fill, BackColor = StudioTheme.Surface, Padding = new Padding(8) };
            content.Controls.Add(_mainViewControl);
            content.Controls.Add(_statusLabel);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(content, 0, 1);
            Controls.Add(root);
            FormClosed += (sender, e) => _mainViewControl?.Dispose();
            FormClosing += EditorFormClosing;
            Load += BindControl;
        }

        private void BindControl(object sender, EventArgs e)
        {
            try
            {
                if (VmSolution.Instance == null) throw new InvalidOperationException(Localize("The VisionMaster Solution is not loaded.", "Solution VisionMaster chưa được nạp.", "VisionMaster 솔루션이 로드되지 않았습니다."));
                _mainViewControl.BindSingleProcedure(_flowName);
                _mainViewControl.SetParamTabEditable(true);
                _statusLabel.Text = Localize("Editing Flow: ", "Đang sửa Flow: ", "편집 중인 Flow: ") + _flowName;
            }
            catch (Exception ex)
            {
                VisionRuntime.Log(ex);
                _statusLabel.Text = Localize("Could not bind the selected Flow: ", "Không thể bind Flow đã chọn: ", "선택한 Flow를 바인딩하지 못했습니다: ") + ex.Message;
                _bindFailed = true;
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(new Action(Close));
            }
        }

        private bool SaveJob()
        {
            try
            {
                VmSolution.Save();
                _statusLabel.Text = Localize("Job saved. Close this window to reload the runtime.", "Đã lưu job. Đóng cửa sổ để nạp lại runtime.", "작업을 저장했습니다. 런타임을 다시 로드하려면 창을 닫으세요.");
                return true;
            }
            catch (Exception ex)
            {
                VisionRuntime.Log(ex);
                MessageBox.Show(this, Localize("Could not save the job: ", "Không thể lưu job: ", "작업을 저장하지 못했습니다: ") + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void EditorFormClosing(object sender, FormClosingEventArgs e)
        {
            if (_bindFailed || e.CloseReason != CloseReason.UserClosing) return;
            var result = MessageBox.Show(this,
                Localize("Save the job before closing?", "Lưu job trước khi đóng?", "닫기 전에 작업을 저장하시겠습니까?"),
                Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }
            if (result == DialogResult.Yes && !SaveJob()) e.Cancel = true;
        }
    }
}
