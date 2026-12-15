using System;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VisionViewers.Data;
using VisionViewers.Enum;
using VisionViewers.Services;

namespace VisionViewers
{
    internal sealed class LogHistoryForm : Form
    {
        private readonly LanguageType _language;
        private readonly DateTimePicker _fromPicker = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", Width = 140 };
        private readonly DateTimePicker _toPicker = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", Width = 140 };
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _status = new Label { AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };

        internal LogHistoryForm(LanguageType language)
        {
            _language = language;
            Text = L("System log history", "Lịch sử log hệ thống", "시스템 로그 이력");
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(760, 420);
            Size = new Size(1000, 620);
            BackColor = StudioTheme.Background;
            ForeColor = StudioTheme.Text;
            BuildLayout();
            LoadLogs();
        }

        private string L(string en, string vi, string ko)
        {
            if (_language == LanguageType.English) return en;
            if (_language == LanguageType.Korean) return ko;
            return vi;
        }

        private void BuildLayout()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(14), BackColor = StudioTheme.Background };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

            var filters = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 7, 0, 0), BackColor = StudioTheme.Background };
            filters.Controls.Add(MakeLabel(L("From", "Từ ngày", "시작일")));
            filters.Controls.Add(_fromPicker);
            filters.Controls.Add(MakeLabel(L("To", "Đến ngày", "종료일")));
            filters.Controls.Add(_toPicker);
            var search = new Button { Text = L("Search", "Tìm kiếm", "검색"), Width = 100, Height = 30 };
            StudioTheme.Button(search, true);
            search.Click += (sender, e) => LoadLogs();
            filters.Controls.Add(search);

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.RowHeadersVisible = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            StudioTheme.Grid(_grid);
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Time", HeaderText = L("Time", "Thời gian", "시간"), FillWeight = 24 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", HeaderText = L("Type", "Loại", "종류"), FillWeight = 16 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Value", HeaderText = L("Message", "Nội dung", "내용"), FillWeight = 60 });
            _status.ForeColor = StudioTheme.Muted;
            layout.Controls.Add(filters, 0, 0);
            layout.Controls.Add(_grid, 0, 1);
            layout.Controls.Add(_status, 0, 2);
            Controls.Add(layout);
        }

        private Label MakeLabel(string text)
        {
            return new Label { Text = text, AutoSize = true, ForeColor = StudioTheme.Text, Margin = new Padding(0, 6, 8, 0) };
        }

        private void LoadLogs()
        {
            _grid.Rows.Clear();
            if (_fromPicker.Value.Date > _toPicker.Value.Date)
            {
                _status.Text = L("Start date must be on or before end date.", "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.", "시작일은 종료일보다 늦을 수 없습니다.");
                return;
            }

            try
            {
                var fromUtc = _fromPicker.Value.Date.ToUniversalTime();
                var toUtc = _toPicker.Value.Date.AddDays(1).ToUniversalTime();
                using (var context = new VisionDbContext())
                {
                    var rows = context.LogApps.AsNoTracking()
                        .Where(log => log.CreateDateTime >= fromUtc && log.CreateDateTime < toUtc)
                        .OrderByDescending(log => log.CreateDateTime)
                        .ThenByDescending(log => log.Id)
                        .Take(5000)
                        .ToList();
                    foreach (var row in rows)
                    {
                        var localTime = DateTime.SpecifyKind(row.CreateDateTime, DateTimeKind.Utc).ToLocalTime();
                        _grid.Rows.Add(localTime.ToString("yyyy-MM-dd HH:mm:ss"), GetTypeName(row.LogType), row.Value);
                    }
                    _status.Text = rows.Count == 5000
                        ? L("Showing the latest 5,000 matching logs.", "Đang hiển thị 5.000 log phù hợp gần nhất.", "조건에 맞는 최신 로그 5,000개를 표시합니다.")
                        : L("Logs: ", "Số log: ", "로그 수: ") + rows.Count;
                }
            }
            catch (Exception ex)
            {
                VisionRuntime.Log(ex);
                _status.Text = L("Could not load logs: ", "Không thể tải log: ", "로그를 불러올 수 없습니다: ") + ex.Message;
            }
        }

        private string GetTypeName(int type)
        {
            switch ((LoggingTypeEnum)type)
            {
                case LoggingTypeEnum.System: return L("System", "Hệ thống", "시스템");
                case LoggingTypeEnum.PLC: return "PLC";
                case LoggingTypeEnum.VisionView: return "VisionView";
                case LoggingTypeEnum.LightController: return L("Light controller", "Bộ điều khiển đèn", "조명 컨트롤러");
                default: return L("Other", "Khác", "기타") + " (" + type + ")";
            }
        }
    }
}
