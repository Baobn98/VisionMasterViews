### Task: Kích hoạt VisionViewers theo định danh máy và app GetLicense

- Trạng thái IN_REVIEW — triển khai và review code PASS; còn thiếu interactive smoke test trên máy đích.
- Mục tiêu — Bản chính và bản Debug chỉ cho sử dụng sau khi nhập một key vĩnh viễn, offline, được cấp riêng cho máy. Thêm WinForms project nội bộ GetLicense trong solution hiện tại, nhập định danh máy để tạo key dạng chuỗi.
- Bối cảnh / lý do — Hạn chế người dùng sao chép phần mềm sang máy khác. Key được lưu ở AppSettings. Nếu database bị xóa thì cần nhập key lại. Nếu database còn nguyên, key đã lưu tiếp tục được dùng.
- Nhánh gốc để so sánh — dev tại a0d4aa13815663830da99204515b454eed43fbf2.
- Trong phạm vi — Tạo định danh máy đơn nhất và hiển thị trong Settings; tạo form nhập key bắt buộc khi chưa kích hoạt; lưu key vào AppSettings; mở màn hình chính rồi hiển thị form nhập key modal bắt buộc trước khi cho thao tác hoặc khởi chạy runtime/PLC; tạo project WinForms GetLicense với ô nhập định danh, kết quả key và nút tạo/sao chép; cập nhật schema idempotent cho DB cũ; review và verify.
- Ngoài phạm vi — Kết nối Internet, thu hồi key, thời hạn license, trial, lịch sử cấp key, mật khẩu cho GetLicense, ràng buộc tên khách hàng/đơn hàng/tính năng.
- Tiêu chí nghiệm thu — Cấp key offline cho đúng định danh thì app chấp nhận và lưu, mở lần sau không hỏi lại; key thiếu/sai khiến form kích hoạt modal chặn mọi thao tác trên màn hình chính; app GetLicense tạo đúng định dạng key app chính kiểm tra được; định danh hiện ở Settings; schema DB cũ được nâng cấp an toàn.
- Ràng buộc — C# 7.3, .NET Framework 4.7.2, không thêm dependency NuGet. Chỉ dùng nội bộ GetLicense. Dùng UUID SMBIOS làm Machine ID. UUID không hợp lệ/không đọc được thì báo lỗi, không phát key. License trong AppSettings được giữ khi DB còn nguyên; xóa DB thì yêu cầu nhập key lại. Bảo vệ mục tiêu là hạn chế sao chép thông thường, không chống được chủ máy giả mạo định danh hay sửa executable có chủ đích. Cơ chế ký số cần giữ private key trong app cấp key nội bộ, public key trong app chính. Thay đổi source trên branch ai/mac-license.
- Verify — Build solution Debug/Release; kiểm chữ ký đúng/sai, nhập/lưu key, migration DB cũ, UI Settings/activation, rồi smoke test trigger, lịch sử và export Excel trong giới hạn SDK/PLC.
- Ưu tiên — Đã xác nhận; triển khai.

## Đã chốt

- Offline, không thu hồi, vĩnh viễn, lưu sau nhập.
- Khi chưa kích hoạt, mở frmMain và hiển thị form nhập key modal bắt buộc, chặn thao tác sử dụng; Debug cũng kiểm tra.
- App cấp key project riêng trong solution hiện tại, WinForms đơn giản, tên GetLicense; nhập định danh → tạo key dạng chuỗi để sao chép.
- Hiển thị định danh máy trong Settings. License lưu trong AppSettings. Nếu DB bị xóa thì cần nhập key lại; nếu DB còn nguyên thì license đã lưu vẫn dùng được.
- License gắn với máy tính, giao diện English. Mục tiêu là hạn chế sao chép phần mềm thông thường.

## Quyết định đã chốt

1. Machine ID lấy từ UUID SMBIOS. Nếu UUID trống/toàn 0/toàn F hoặc không đọc được, app báo không nhận diện được máy và không cấp key.
2. Đã chốt: chỉ yêu cầu nhập key lại khi DB bị xóa/mất. Khi DB còn nguyên, key trong AppSettings tiếp tục được sử dụng.

## Kết quả triển khai

- Branch: `ai/mac-license`. Commit triển khai: `baf359d` (Add offline machine-bound license activation).
- Thêm LicenseKey vào AppSettings và migration `ALTER TABLE` idempotent cho DB cũ.
- Ký key offline bằng RSA/SHA-256; GetLicense WinForms phát key ký cho UUID SMBIOS, sao chép vào clipboard. App chính chỉ chứa public key.
- Machine ID hiển thị/copy trong General Settings. Khi chưa có license hợp lệ, frmMain hiện trước và mở form kích hoạt modal; chưa khởi tạo VisionRuntime hoặc PLC cho đến khi key hợp lệ. Exit đóng app.
- Chưa chạy interactive UI/PLC smoke test trong môi trường này.

## Khảo sát baseline

- Solution hiện tại chỉ có VisionViewers.csproj. `Program.Main` khởi tạo SQLite, rồi VisionRuntime, rồi mới mở frmMain. Cần tách thời điểm khởi tạo VisionRuntime và kết nối PLC để main có thể hiện phía sau form modal mà chưa chạy các chức năng vận hành khi chưa kích hoạt.
- `AppSettingsService` đọc/ghi bảng AppSettings. `VisionDbContext.InitializeDatabase` tạo bảng và nâng cấp cột theo cách idempotent.
- Settings hiện là FormSetting và có theme StudioTheme. Giao diện app chính hỗ trợ EN/VI/KO; form license mới sẽ theo yêu cầu English.
- Working tree có thay đổi sẵn của người dùng ở AGENTS.md, được giữ nguyên.
- Đã kiểm tra `git status`, `git diff --ignore-all-space --stat`, Program.cs, frmMain.cs, FormSetting.cs, AppSettingsService.cs, VisionDbContext.cs, solution và project file.
- Baseline review CHANGES_REQUESTED đã được xử lý. Branch ai/mac-license và commit triển khai đã tạo.
- Hash hiện tại khi bắt đầu task card: a0d4aa13815663830da99204515b454eed43fbf2.

## Kết quả verify và review cuối

- Branch: `ai/mac-license`; commit triển khai: `baf359d`.
- Debug: `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` — PASS, không warning.
- Release: `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Release /v:m` — build thành công, có MSB3245 không resolve được System.Numerics.Vectors.
- Debug chạy lại sau review — PASS, không warning.
- Kiểm tra chữ ký RSA: key đúng payload được xác minh, payload khác bị từ chối — PASS.
- XML project/solution và `git diff --check` — PASS.
- Machine ID thực tế đọc được trên máy dev qua WMI: `7D17EABF-A3AA-4348-9D8A-EC10FE56C8E4`.
- Chưa kiểm: interactive UI, migration trên DB legacy thực, activation UI end-to-end, PLC/SDK và trigger/lịch sử/export Excel.
- Finding MINOR: private signing key nằm trong executable GetLicense; giới hạn phân phối app này cho người cấp phép nội bộ. Review cuối PASS, không còn BLOCKER/MAJOR.

## Нэмэлт шаардлага — 12 тэмдэгт key

- Хэрэглэгч key-г 12 тэмдэгт орчим болгох хүсэлт өгсөн. Шинэ формат яг 12 Crockford Base32 тэмдэгт (60 бит), Machine ID-д HMAC-SHA256.
- 12 тэмдэгтэд шилжсэнээр өмнөх RSA Base64 key хүчинтэй биш болно; шинэ GetLicense-ээр дахин key үүсгэж оруулна.
- Shared secret app болон GetLicense хоёрт хоёуланд нь байна. Энэ нь хялбар хуулалтыг тогтоох зорилготой; анализ хийсэн хэрэглэгч secret-ийг гаргаж авч болно.
- Verify: зөв машин/буруу машин, буруу key, урт ба тэмдэгтийн шалгалт; Debug/Release build.

### Нэмэлт өөрчлөлтийн verify

- Debug: `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` — PASS, warning алга.
- Release: `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Release /v:m` — PASS, MSB3245 `System.Numerics.Vectors` warning.
- Runtime sanity check: үүсгэсэн key 12 тэмдэгт; зөв Machine ID хүлээн авсан; өөр Machine ID болон буруу key татгалзсан.
- `git diff --check` — PASS. Review: `.ai/review.md`, 12 тэмдэгтийн key өөрчлөлтийн review PASS.
- Кодын commit: `f437392` (`Shorten offline license keys to 12 characters`).

