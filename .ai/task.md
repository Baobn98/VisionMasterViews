# Task hiện tại

### Task 3: Sửa marshal UI khi ghi kết quả từ VisionView
- Trạng thái: **APPROVED**
- Branch triển khai ban đầu: `ai/fix-result-write-marshalling`; hoàn tất/tích hợp: `ai/finish-claude-review`
- Commit: `83cba88` (kèm `d7cb09f`)
- Diff để review: `git diff ReviewAllCode...ai/fix-result-write-marshalling` — 1 file, `UserControlls/VisionView.cs`.
- Mục tiêu: Đảm bảo callback `ResultWriteRequested` luôn chạy trên UI thread; không dựa riêng vào `InvokeRequired` khi handle chưa được tạo.
- Bối cảnh / lý do: Trong `UserControlls/VisionView.cs`, `RequestResultWriteAsync` hiện gọi thẳng handler khi `!InvokeRequired`. Nếu handle chưa được tạo, `InvokeRequired` có thể trả `false` kể cả khi caller là thread nền, dẫn tới `frmMain.WriteMappedResultsAsync` truy cập control từ sai thread.
- Nhánh gốc để so sánh: `ReviewAllCode`
- Trong phạm vi: `UserControlls/VisionView.cs`, phương thức `RequestResultWriteAsync`; xác định rõ cách xử lý khi handle chưa tạo hoặc control đã dispose, và chuyển lỗi theo Task để caller xử lý/log.
- Ngoài phạm vi: sửa `frmMain.WriteMappedResultsAsync`, đổi kiến trúc callback, thay đổi luồng trigger hoặc PLC, refactor khác.
- Tiêu chí nghiệm thu:
  - Callback không được gọi trực tiếp trên thread nền chỉ vì `InvokeRequired` trả `false` khi handle chưa tồn tại.
  - Khi handle đã tạo và caller ở thread khác, callback được marshal về UI thread.
  - Khi không thể marshal do handle chưa tạo hoặc control đã dispose, trả lỗi có thể quan sát qua Task; không nuốt exception.
  - Giữ tương thích C# 7.3 / .NET Framework 4.7.2, không thêm dependency.
- Ràng buộc: Chỉ sửa trong phạm vi task; giữ `VisionRuntime.RunGate` tuần tự; chuỗi UI mới phải localize nếu được hiển thị trực tiếp.
- Verify: Build `msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m`; kiểm tra đường callback từ chạy Flow thread nền, trạng thái handle chưa tạo/đã dispose và marshal UI thread.
- Ưu tiên: Cao.

---

# Task đã hoàn tất: Bọc lỗi các handler `async void` + handler lỗi toàn cục

Trạng thái: **APPROVED** (review Codex vòng 2 PASS; chờ người dùng merge)
Branch: `ai/fix-async-void-handlers` (tách từ `ReviewAllCode`)
Commit: `6df3306` — fix: guard async void handlers and add global UI exception handler
Nguồn: finding M3 trong `.ai/review.md`

## Bàn giao cho Codex (§3)
- Review: `git diff ReviewAllCode...ai/fix-async-void-handlers`. Diff thật là 3 file, +82/−24 dòng (tính cả các dòng chỉ thụt lề lại vì nằm trong khối `try` mới). Với `--ignore-all-space` còn +60/−2.
- Tóm tắt thay đổi:
  - `Program.cs`: thêm handler lỗi toàn cục. Lỗi trên UI thread được ghi log và hiện thông báo localize; lỗi ở thread nền chỉ ghi log.
  - `frmMain.cs`: bọc try/catch cho `Load`, `OpenSettings` và nút Reconnect PLC; thêm helper `ReportActionFailure`.
  - `VisionView.cs`: bọc try/catch cho `btnTrigger_Click`.
- **Verify đã chạy:** chưa chạy được. Sandbox của Claude không có msbuild/.NET Framework/DLL VisionMaster. Người duyệt đồng ý chuyển IN_REVIEW trước khi build, nên **build + smoke test vẫn là điều kiện bắt buộc trước khi APPROVED**.
- Điểm chưa chắc:
  - `ReportUnhandled` gọi `AppSettingsService.Read()` để lấy ngôn ngữ. Nếu lỗi gốc chính là lỗi DB thì lần đọc này cũng lỗi; khi đó code ghi log rồi dùng tiếng Anh.
  - `CatchException` giữ app chạy sau lỗi UI thread. Cần xác nhận người dùng muốn app tiếp tục chạy chứ không tự đóng.
- Cố ý để ngoài phạm vi: `PlcTimerTickAsync` và hai nút Test trong FormSetting (đã tự bắt lỗi), `VisionView.cs:235` (thuộc Task 3), và việc localize các chuỗi cũ.

### Task: Bọc lỗi các handler `async void` + handler lỗi toàn cục
- Mục tiêu: Exception trong các handler `async void` không làm app bật hộp thoại lỗi mặc định của .NET hay bị tắt đột ngột. Mọi lỗi phải được ghi log bằng `VisionRuntime.Log` và hiện thông báo đã localize.
- Bối cảnh / lý do: `Load`, `OpenSettings`, nút Reconnect PLC và `btnTrigger_Click` đều là `async void` mà không có try/catch. `Program.cs` cũng không có `Application.ThreadException`.
- Nhánh gốc để so sánh: `ReviewAllCode`
- Trong phạm vi:
  1. `Program.cs`: thêm `SetUnhandledExceptionMode(CatchException)`, `Application.ThreadException` (ghi log, hiện thông báo theo ngôn ngữ cài đặt) và `AppDomain.UnhandledException` (chỉ ghi log).
  2. `frmMain.cs`: bọc try/catch cho `Load`, `OpenSettings` và nút Reconnect PLC. Thêm helper `ReportActionFailure`.
  3. `UserControlls/VisionView.cs`: bọc try/catch cho `btnTrigger_Click`.
- Ngoài phạm vi: Timer tick (`PlcTimerTickAsync` đã có try/catch). Hai nút Test trong `FormSetting` (đã tự bắt lỗi bên trong). `BeginInvoke(async …)` ở `VisionView.cs:235` (đã có try/catch, thuộc Task 3). Localize các chuỗi cũ.
- Tiêu chí nghiệm thu:
  - Build sạch.
  - Đổi tên hoặc khoá file DB rồi mở app: hiện thông báo "Khởi động chưa hoàn tất…", không có hộp thoại lỗi mặc định.
  - Bấm Reconnect khi PLC tắt: chỉ có đèn trạng thái báo lỗi như trước, không có hộp thoại nào.
  - Mở và đóng Settings, trigger bằng tay, xem lịch sử, export Excel: hoạt động như cũ.
- Ràng buộc: C# 7.3 / .NET 4.7.2, không thêm NuGet, không nuốt exception (mọi catch đều ghi log và báo người dùng).
- Verify: `msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` + smoke test §5.
- Ưu tiên: Cao.

## Ghi chú triển khai
- Diff thật (`git diff --ignore-all-space --stat`): 3 file, +60/−2.
- **Line ending:** HEAD lưu LF, working tree là CRLF (nhiễu có sẵn). Commit đã dùng `git -c core.autocrlf=input add`, nên trong commit các file vẫn giữ LF, không đổi line ending.
- Commit ký tên tạm `Claude (AI developer) <claude-ai@localhost>` (chỉ đặt cho riêng lệnh commit) vì repo chưa cấu hình `user.name`/`user.email`. Chưa push.
- Task 1 cũ (DB busy) tạm hoãn. Lý do: System.Data.SQLite mặc định đã retry khi DB bị khoá trong 30 giây, nên B2 cần hạ mức và viết lại phạm vi.

## Phản hồi review vòng 1 (Codex)
- [MINOR] Verify — chưa build/smoke test: **Đang chờ người chạy.** Sửa code không xử lý được finding này vì sandbox của Claude không có msbuild/.NET Framework/DLL VisionMaster. Không có finding nào về code nên không cần commit fixup.
- Việc người cần làm, rồi điền kết quả vào đây:
  - [x] `msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` → build sạch, không có warning mới
  - [x] Đổi tên tạm file DB rồi mở app → hiện "Khởi động chưa hoàn tất…", không có hộp thoại lỗi mặc định của .NET
  - [x] Tắt PLC rồi bấm Reconnect → chỉ đèn trạng thái báo lỗi
  - [x] Mở/đóng Settings (Save và Cancel), trigger tay, xem lịch sử, export Excel → hoạt động như trước

## Kết quả verify (2026-12-15)
- Người chạy build và smoke test trên máy VS2022 ngày 2026-12-15 và báo lại: "đã chạy bình thường". Các ô ở trên được đánh dấu dựa theo báo cáo đó. Claude không tự chạy được bước nào.
- Không thay đổi code so với vòng 1, commit vẫn là `6df3306`.
- Đề nghị Codex review vòng 2: đóng finding [MINOR] Verify và kết luận verdict.

## Kết quả hoàn tất Task 3 (2026-12-15)
- Codex hoàn thiện guard trong RequestResultWriteAsync: chưa tạo handle hoặc view dispose thì Task faulted; view còn handle tiếp tục marshal bằng BeginInvoke khi caller ở thread khác.
- Build Debug bằng MSBuild 18 thành công, không có warning trong output. Chưa mở app vì ứng dụng có thể kết nối PLC thật.
- Chi tiết task mới: .ai/task_finish_claude_work.md; review cuối trong .ai/review.md.

## Kết quả hoàn tất Task 3 (2026-12-15)
- Codex hoàn thiện guard trong RequestResultWriteAsync: chưa tạo handle hoặc view dispose thì Task faulted; view còn handle tiếp tục marshal bằng BeginInvoke khi caller ở thread khác.
- Build Debug bằng MSBuild 18 thành công, không có warning trong output. Chưa mở app vì ứng dụng có thể kết nối PLC thật.
- Chi tiết task mới: .ai/task_finish_claude_work.md; review cuối trong .ai/review.md.


---

### Task: Thay logo và tên hiển thị thành HANTEC
- Trạng thái: **IN_REVIEW**
- Branch: `Add_logo`
- Commit: `7554ad3` (`feat: apply HANTEC branding`)
- Tóm tắt: Nhúng logo HANTEC nền trong suốt; hiển thị logo trong vùng nền trắng trên cửa sổ chính; đổi tên ứng dụng/các tiêu đề sản phẩm thành HANTEC; giữ các thuật ngữ và định danh chức năng VisionView.
- Verify: `MSBuild.exe VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` — PASS; xác nhận executable có manifest resource `VisionViewers.Brand.hantec_logo.png` (6357×1300).
- Chưa kiểm: Chưa mở giao diện chạy thực tế hoặc thực hiện smoke test vì khởi động ứng dụng tự kết nối PLC theo cấu hình hiện hành.
