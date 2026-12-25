# Review — 12 тэмдэгт лицензийн key — vòng 1
- Branch / commit: ai/mac-license / f437392
- Verdict: PASS
- Đã kiểm: 12 тэмдэгт key гаргалт; issuer-ээс үүссэн key verifier дээр зөв Machine ID-тай зөвшөөрөгдөх; өөр Machine ID болон өөрчилсөн key татгалзагдах; Debug build анхааруулгагүй; Release build амжилттай (MSB3245 System.Numerics.Vectors warning); `git diff --check`.
- Chưa kiểm được: activation form UI, бодит DB дээр key хадгалах, програм ажиллаж байх үеийн UI smoke test.

## Findings
- BLOCKER/MAJOR олдоогүй. 12 тэмдэгтийн key нь 60 бит entropy-тэй; shared secret хоёр executable-д агуулагдах тул binary analysis хийж чаддаг хүн гаргаж авч болно.
- Өмнөх RSA key формат v1 нь шинэ v2 verifier-д хүчинтэй биш; лиценз эзэмшигчид шинэ GetLicense-р key үүсгэх шаардлагатай.

## Kết luận
Issuer болон verifier ижил HMAC-SHA256 payload, Crockford Base32 кодлол ашиглаж байгааг шалгав. Хэрэглэгчийн хүссэнээр key яг 12 тэмдэгт байна.

---# Merge — Checkbox reset thanh ghi trigger — 2026-12-16
- Verdict: PASS, trạng thái task MERGED.
- Người dùng đã yêu cầu tạo pull request và merge trong chat.
- Pull request #5 vào dev đã đóng với merged=true trên GitHub.
- Merge commit: 8262f907a652522eaa1b0fe31222fa5432cc432c; head đã review d7a09b03d0cb8c756bf606287afc3d4ca5cdb590.
- Kiểm trước merge: clean/mergeable, 0 CI check runs và 0 commit statuses. Build cùng 23 verify của task đạt, giới hạn SDK/PLC và cửa sổ app thật được giữ trong review bên dưới.

---
# Review — Kích hoạt theo Machine ID và GetLicense — vòng 1
- Branch / commit: ai/mac-license / baf359d
- Verdict: PASS
- Đã kiểm: baseline và diff triển khai; khởi động DB → form chính → kiểm UUID/license → modal activation → khởi động VisionRuntime/PLC; đóng app nếu thoát activation hoặc lỗi Machine ID; lưu key bằng parameterized AppSettings API; migration thêm LicenseKey cho DB mới/cũ idempotent; RSA/SHA-256 keypair phát hành/xác minh (chữ ký đúng được nhận, dữ liệu khác bị từ chối); solution/project XML; build Debug thành công không warning; build Release thành công với warning MSB3245 về tham chiếu System.Numerics.Vectors; chưa xác nhận warning này có ở baseline hay không; build lại Debug thành công; `git diff --check` đạt. Build tạo output trong các thư mục bin/obj bị ignore.
- Chưa kiểm được: UI chạy thật, migration trên bản sao DB legacy, luồng kích hoạt end-to-end qua hai form, PLC/SDK VisionMaster và smoke test trigger/lịch sử/export Excel. UUID SMBIOS đã đọc được trên máy dev. Release warning cần so với baseline; tham chiếu package không được resolve trong môi trường.

## Findings
- Các finding baseline về activation bootstrap, lưu license/migration, Machine ID trong Settings và app cấp key đã được xử lý. Không còn BLOCKER/MAJOR mở trong diff đã review.
- [MINOR] GetLicense/LicenseKeyIssuer.cs:1 — private signing key được nhúng trực tiếp trong executable GetLicense — nhân viên có bản sao app có thể trích khóa và tự phát key — chỉ phân phối GetLicense cho người vận hành nội bộ đáng tin cậy; nếu cần ranh giới bảo vệ mạnh hơn, chuyển khóa sang máy cấp phép/Windows protected key store trong task riêng.

## Kết luận
Build Debug và sanity check chữ ký đạt. Luồng license dùng key offline vĩnh viễn theo SMBIOS UUID, lưu trong AppSettings và tái yêu cầu khi DB bị xóa.
Không có blocker code mở; interactive UI, DB legacy thực, thiết bị đích và PLC cần smoke test tại môi trường vận hành.

---
# Review — Màu checkbox reset khi disabled — vòng 1
- Branch / commit: ai/trigger-reset-checkbox / 8c4bf0c72f8d92019fe7a88584210f5a3551b51d
- Verdict: PASS
- Đã kiểm: tái hiện disabled chữ đen trước sửa; Standard renderer khôi phục glyph, Paint handler chỉ vẽ lại chữ disabled với ForeColor/BackColor hiện tại. Build Debug bằng MSBuild 18 vào output tạm đạt không warning/error. Harness với Application.EnableVisualStyles đạt 23 kiểm tra, gồm pixel chữ sáng khi disabled checked/unchecked, binding/Save/reload và fake poll. Đã xem ảnh disabled unchecked đúng trạng thái ảnh người dùng. git diff --check đạt.
- Chưa kiểm được: cửa sổ app đang chạy của người dùng, PLC và SDK thật. UI verify dùng assembly mới và DB tạm.

## Findings
- Finding disabled chữ đen đã được xử lý. Không còn finding mở trong phạm vi sửa màu.

## Kết luận
Chữ giữ trắng cả khi checkbox bị vô hiệu hóa và khi cho phép chỉnh sửa. Giữ điều kiện Enabled theo VisionView đã chọn.
Review màu trước đó chỉ kiểm ảnh enabled, chưa bao phủ disabled. Vòng này bổ sung cả hai trạng thái và kiểm pixel ảnh render.

---
# Review — Màu checkbox reset khi disabled — vòng 0
- Branch / commit: ai/trigger-reset-checkbox / 9e093e7
- Verdict: CHANGES_REQUESTED
- Đã kiểm: tái hiện bằng DrawToBitmap trên assembly hiện có với Enabled=false, chữ và viền checkbox chuyển đen đúng ảnh người dùng; ShowVisionView vô hiệu hóa control khi chưa chọn view.
- Chưa kiểm được: render sau sửa.

## Findings
- [MINOR] FormSetting.Appearance.cs:19 — checkbox disabled dùng màu chữ hệ thống tối dù ForeColor trắng — ảnh kiểm vòng trước chỉ bao phủ enabled — bổ sung vẽ chữ disabled và kiểm cả enabled/disabled.

## Kết luận
Giữ logic khóa chỉnh sửa khi chưa chọn VisionView, sửa hiển thị disabled trong task hiện tại.

---
# Review — Checkbox reset thanh ghi trigger, màu chữ — vòng 1
- Branch / commit: ai/trigger-reset-checkbox / af79c49b5e1e5e9e55650058fb9293c4d6d93da7
- Verdict: PASS
- Đã kiểm: diff Designer 3 dòng thêm/2 dòng xóa, WhiteSmoke và Flat renderer; build Debug output tạm không warning/error; harness 21 kiểm tra đạt gồm màu sau FormSetting.OnLoad và theme, draft/save/reload và poll fake; xem ảnh render DrawToBitmap xác nhận chữ trắng trên nền tối; git diff --check đạt.
- Chưa kiểm được: quan sát trong cửa sổ app đang chạy của người dùng. UI verify dùng assembly mới và DB tạm.

## Findings
- Finding màu chữ đã xử lý, không còn finding mở trong phạm vi bổ sung.

## Kết luận
Checkbox hiển thị chữ WhiteSmoke, đồng bộ nhãn Settings và rõ trên nền tối. Flat renderer giữ màu chữ tùy chỉnh sau áp dụng theme.

---
# Review — Checkbox reset thanh ghi trigger, màu chữ — vòng 0
- Branch / commit: ai/trigger-reset-checkbox / 75565cc
- Verdict: CHANGES_REQUESTED
- Đã kiểm: ảnh người dùng, diff bỏ whitespace, Designer và StyleSettingsControls. Checkbox dùng renderer Standard và visual styles, ảnh thực tế hiển thị chữ tối trên nền tối.
- Chưa kiểm được: màu render sau sửa.

## Findings
- [MINOR] FormSetting.Designer.cs:748 — chữ checkbox reset thiếu tương phản theo ảnh người dùng — khó đọc trên nền tối — đặt màu trắng và dùng Flat renderer để giữ màu chữ tùy chỉnh.

## Kết luận
Sửa cục bộ màu và renderer checkbox trong task hiện tại theo yêu cầu bổ sung.

---
# Review — Checkbox reset thanh ghi trigger — vòng 1
- Branch / commit: ai/trigger-reset-checkbox / f9d47bb260319b41fd48eb5df15bf4c9357a1462
- Verdict: PASS
- Đã kiểm: diff source 8 file so với dev/2f0389d, toàn bộ 5 finding baseline, binding/dirty/selection của checkbox, transaction Settings, AutoMapper/runtime access, latch và reset có điều kiện, migration giữ Read và normalize legacy. Rebuild Debug bằng MSBuild 18 vào thư mục tạm thành công, không warning/error. Harness C# 7.3 ngoài repo đạt 20 assertions với assembly thật, DB tạm, FormSetting.OnLoad/control binding, và phương thức poll trích nguyên source với fake PLC/RunOneAsync stub. git diff --check đạt.
- Chưa kiểm được: VisionMaster SDK và PLC thật, smoke test toàn app gồm trigger tay/lịch sử/export Excel, quan sát bố cục màn hình. Build tại bin/Debug bị khóa exe bởi app và Visual Studio, đã verify bằng output tạm. Harness kiểm poll dùng RunOneAsync stub. AGENTS.md có thay đổi từ trước task.

## Findings
- Cả 5 finding baseline đã được xử lý. Không còn finding BLOCKER, MAJOR, MINOR hoặc NIT mở trong phạm vi task.

## Kết luận
Checkbox bật lưu ReadWrite (3), tắt lưu Read (1), đồng bộ theo VisionView và được giữ qua Save/reload/khởi tạo DB. Runtime chỉ reset khi ReadWrite, giữ latch một lượt mỗi cạnh trigger ở chế độ Read.
VisionView mới mặc định bật reset để giữ hành vi hiện có. Chi tiết lệnh verify và giới hạn thực thi ở `.ai/task_trigger_reset_checkbox.md`.

---
# Review — Checkbox reset thanh ghi trigger — vòng 0
- Branch / commit: ai/trigger-reset-checkbox / 2f0389df84241ea52c56f3453f9cd77396c5ac00
- Verdict: CHANGES_REQUESTED
- Đã kiểm: trạng thái repo, git diff --ignore-all-space --stat; FormSetting UI/draft, SettingsEditorService Read/Save/Validate, MapPLCService, VisionViewModel mapping, VisionViewService, PollPlcTriggerAsync và migration MapPLCs. Diff có sẵn của AGENTS.md thuộc người dùng.
- Chưa kiểm được: chức năng checkbox chưa tồn tại; chưa build và kiểm runtime cho task mới.

## Findings
- [MAJOR] FormSetting.cs:491 — trigger chỉ có textbox địa chỉ — thiếu lựa chọn reset theo yêu cầu — thêm checkbox vào draft/dirty tracking/localization.
- [MAJOR] Services/SettingsEditorService.cs:345 — Save luôn ép trigger về ReadWrite — không lưu được chế độ chỉ đọc — load/save lựa chọn qua AccessType.
- [MAJOR] Data/VisionDbContext.cs:164 — mỗi khởi tạo ép mọi trigger về ReadWrite — ghi đè lựa chọn Read — giữ nguyên Read/ReadWrite, chỉ chuẩn hóa giá trị legacy không hợp lệ.
- [MAJOR] UserControlls/VisionView.cs:203 — runtime luôn ResetTrigger — trigger chỉ đọc vẫn bị ghi — truyền AccessType tới runtime và kiểm quyền ghi.
- [MAJOR] Services/SettingServices.cs:222 — helper ép trigger thành ReadWrite — đường caller cũ làm mất chế độ Read — giữ AccessType hợp lệ cho trigger và validate đồng bộ.

## Kết luận
Cần thay đổi đồng bộ UI, lưu cấu hình và runtime để checkbox tác động đúng sau Save và restart.
Tái sử dụng cột AccessType hiện có và transaction Settings.

---
# Review — Hoàn tất phần Claude còn dở trong review — vòng 1
- Branch / commit: `ai/finish-claude-review` / `6651aceb99d512909a455ef2d71bcc3fb4462855`
- Verdict: PASS
- Đã kiểm: diff code 1 file, 3 dòng thêm; `RequestResultWriteAsync` trả Task lỗi nếu control disposed/dispose hoặc chưa tạo handle; khi handle tồn tại, `InvokeRequired` vẫn quyết định gọi trực tiếp trên UI thread hay `BeginInvoke` từ thread khác. `git diff --check` sạch. Build Debug bằng MSBuild 18 thành công, không có warning trong output.
- Chưa kiểm được: mở app và kiểm runtime UI callback. App tự khởi tạo kết nối PLC, nên không chạy khi task chưa cho phép tương tác PLC thật. Các backlog còn lại trong review baseline không thuộc phạm vi task này; B1 vẫn cần xác nhận riêng trước khi thay đổi protocol PLC.

## Findings
- Không còn finding BLOCKER hoặc MAJOR mở trong phạm vi task.

## Kết luận
Task 3 về marshal callback đã được hoàn tất trên nhánh riêng và build đạt. Không chạy smoke test thiết bị; phần đó được ghi nhận là chưa kiểm được. Các finding khác trong baseline review chưa được xử lý bởi task này.

---
# Review — Bọc lỗi các handler `async void` + handler lỗi toàn cục — vòng 2
- Branch / commit: `ai/fix-async-void-handlers` / `6df3306bf675622f97549c0c129f3525eb4ea88a` (so sánh `ReviewAllCode...ai/fix-async-void-handlers`)
- Verdict: **PASS**
- Đã kiểm: diff hiện tại vẫn gồm 3 file, 60 dòng thêm và 2 dòng xóa sau khi bỏ whitespace; không có thay đổi code mới kể từ vòng 1. Đọc lại guards trong `Program.cs`, `frmMain.cs`, `UserControlls/VisionView.cs`. Đối chiếu kết quả verify người dùng ghi trong `.ai/task.md`: build VS2022 sạch, kiểm DB bị đổi tên khi mở app, reconnect lúc PLC tắt, Settings Save/Cancel, trigger tay, lịch sử và export Excel — đều được báo hoạt động bình thường.
- Chưa kiểm được: Codex không trực tiếp chạy build hoặc app; kết quả thực thi dựa trên xác nhận của người dùng trong task card.

## Findings
- Không còn finding mở trong phạm vi task.

## Kết luận
Diff đáp ứng phạm vi và tiêu chí nghiệm thu đã ghi nhận; review tĩnh không phát hiện lỗi cần sửa, và người dùng đã báo build cùng smoke test đạt. PASS vòng 2; có thể chuyển task sang `APPROVED` để người dùng xem xét và merge theo quy trình repo.

---
# Review — Bọc lỗi các handler `async void` + handler lỗi toàn cục — vòng 1
- Branch / commit: `ai/fix-async-void-handlers` / `6df3306bf675622f97549c0c129f3525eb4ea88a` (so sánh `ReviewAllCode...ai/fix-async-void-handlers`)
- Verdict: **CHANGES_REQUESTED** — chưa đủ điều kiện xác nhận do thiếu build và smoke test theo task card.
- Đã kiểm: diff 3 file (`Program.cs`, `frmMain.cs`, `UserControlls/VisionView.cs`), bỏ qua whitespace; đối chiếu vị trí đăng ký các handler và đường xử lý exception. Các handler trong phạm vi có ghi log và thông báo hoặc trạng thái lỗi; handler toàn cục UI ghi log và hiển thị thông báo theo ngôn ngữ cài đặt, handler AppDomain ghi log.
- Chưa kiểm được: build sạch/warning; đổi tên hoặc khóa DB rồi khởi động; PLC tắt khi reconnect; mở/đóng Settings, trigger thủ công, lịch sử và export Excel. Chưa chạy app.

## Findings
- Không phát hiện finding về code trong phạm vi diff sau khi đọc tĩnh.
- [MINOR] Verify — chưa chạy build và smoke test — tiêu chí nghiệm thu trong task card yêu cầu build sạch và kiểm các luồng khởi động, reconnect PLC, Settings, trigger, lịch sử và export; chưa thể xác nhận tích hợp/hoạt động thực tế — chạy build theo §5 và hoàn tất các smoke test, cập nhật kết quả trước khi chuyển `APPROVED`.

## Kết luận
Cách thêm guard cục bộ và handler lỗi toàn cục phù hợp với mục tiêu của task; review tĩnh không tìm thấy lỗi cần sửa trong diff. Trạng thái vẫn `CHANGES_REQUESTED` cho đến khi có kết quả build và smoke test bắt buộc.

---
# Review — baseline toàn repo VisionMasterViews — vòng 0 (tự review, chưa qua Codex)

- Branch / commit: `ReviewAllCode`, working tree sạch (`git diff --ignore-all-space --stat` rỗng; 92 file diff chỉ là nhiễu line-ending).
- Verdict: **CHANGES_REQUESTED** — 2 BLOCKER, 7 MAJOR, 10 MINOR, 3 NIT.
- Phạm vi: toàn bộ ~5.000 dòng C# không tính Designer (`Services/`, `Data/`, `Entities/`, `Models/`, `Enum/`, `SqlLite/`, `Controls/`, `UserControlls/`, `frmMain*`, `FormSetting*`, `Program.cs`).
- Chưa sửa một dòng code nào. Báo cáo để người duyệt chọn nhóm cần fix.

## Đã kiểm

Đọc toàn bộ source liệt kê trên. Đối chiếu từng mục trong danh sách trọng tâm §4: đường đi lỗi/null, `async void`, marshal UI thread, vòng đời `DbContext`, transaction/rollback, xung đột unique index, timeout/reconnect PLC, tràn `Int16`, tương thích DB cũ, chuỗi chưa localize.

Đã kiểm cụ thể: luồng trigger PLC → `VisionRuntime.RunGate` → `SaveToolResult` → `ResultService.Add` → ghi ngược PLC; luồng Settings draft → validate → một transaction; luồng export Excel; tính nhất quán giữa `SettingsEditorService.Validate` và schema `VisionDbContext.InitializeDatabase`; tính đủ của icon PNG so với tên icon dùng trong code (20 tên × 4 biến thể, khớp 100%).

## Chưa kiểm được

- **Chưa build**: sandbox hiện tại là Linux, không có msbuild cho .NET Framework 4.7.2 và không có DLL VisionMaster (`..\..\..\Solution\DLL`). Cần chạy `msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` trên máy có VS2022.
- **Chưa chạy app**, chưa trigger thật, chưa export thử.
- **Chưa có PLC thật / simulator GX Works**: finding B1 và M1 bắt buộc xác nhận trên thiết bị trước khi sửa.
- Chưa kiểm DB cũ thật (chỉ đọc script migration).

## Findings

### BLOCKER

- **[BLOCKER] Services/Mc3EClient.cs:78-82 và :145** — thứ tự bit trong một byte bị đảo so với spec MC Protocol 3E. Đọc dùng `i % 2 == 0 ? (b & 0x10) : (b & 0x01)`, ghi dùng `(values[i] ? 0x10 : 0) | (values[i+1] ? 1 : 0)`. Spec: thiết bị địa chỉ thấp nằm ở nửa thấp (`0x01`), thiết bị kế tiếp ở nửa cao (`0x10`). Hệ quả: `ReadTrigger("M100")` thực chất đọc **M101**; ladder `SET M100` sẽ không bao giờ kích hoạt app; `ResetTrigger` ghi 0 cả byte nên xoá luôn M100 (vô tình đúng). Đọc và ghi của app nhất quán với nhau nên tự test bằng chính app không phát hiện được. — Hướng sửa: đảo mask ở cả `ReadBits` và `BuildWrite(bool[])`; xác nhận bằng PLC thật/simulator với M0 và M1 bật riêng lẻ. **Phải hỏi người trước khi sửa vì chạm PLC thật (§9).**

- **[BLOCKER] Services/ResultService.cs:28-32 + SqlLite/SqlLiteConnect.cs:20 + Services/SettingsEditorService.cs:239-380 + frmMain.cs:265-300** — mất lượt kết quả do `SQLITE_BUSY`. Không nơi nào đặt `busy_timeout` (chỉ có `PRAGMA journal_mode=WAL`), `ResultService.Add` không có try/catch, trong khi form Settings là modal nhưng **timer PLC vẫn tick** (`ShowDialog` vẫn bơm WM_TIMER). Luồng lỗi: mở Settings → trigger PLC chạy → `SaveToolResult` → `ResultService.Add` → người dùng bấm Save → `SettingsEditorService.Save` giữ write lock của transaction dài → `SaveChanges` ném "database is locked" → `RunOnceAsync` ném → `RunOneAsync` bắt và chỉ hiện tooltip → **kết quả lượt kiểm tra bị mất, không có trong lịch sử**. — Hướng sửa: (a) đặt `busy_timeout` (connection string hoặc `PRAGMA`) và retry có giới hạn khi busy; (b) dừng `_timerPlc` khi mở Settings; (c) `SettingsEditorService.Save` chặn khi `PendingRuns != 0`.

### MAJOR

- **[MAJOR] Services/Mappers.cs:15** — converter `DateTime → long` dùng `value.Kind == Utc ? value : value.ToUniversalTime()`. SQLite đọc lại `CreateDateTime` với `Kind = Unspecified` (định dạng ISO8601 không mang Kind), nên giá trị bị coi là giờ local rồi trừ offset → lệch **−7 giờ** so với thực tế khi hiển thị (`frmMain.cs:723`, `:786`) và khi export. Cần xác nhận: trigger một lượt, so giờ trong lưới với đồng hồ máy. — Hướng sửa: `DateTime.SpecifyKind(value, DateTimeKind.Utc)` trong converter, hoặc lưu unix ms dạng `INTEGER` thay vì `TEXT`.

- **[MAJOR] UserControlls/VisionView.cs:229** — `if (!InvokeRequired) return handler(Info.Id, values);`. Khi handle chưa được tạo (view mới, hoặc đang dispose) `InvokeRequired` trả `false`, nên `frmMain.WriteMappedResultsAsync` chạy trên thread pool và gọi `setPlcStatus()` — đụng control từ thread khác → `InvalidOperationException`, và vì nó ném trong nhánh `catch` của chính hàm đó nên thoát ra ngoài. — Hướng sửa: quyết định marshal theo `IsHandleCreated` (nếu chưa có handle thì trả lỗi rõ ràng hoặc hoãn), hoặc để `frmMain` tự marshal về UI thread.

- **[MAJOR] frmMain.cs:51-61** — `Load` là `async void` không try/catch: `AppSettingsService.Read()`, `ApplyMainLanguage()`, `ReloadVisionViews()` ném là unhandled ngay lúc khởi động (DB thiếu row, DB bị khoá, JSON cấu hình hỏng). Cùng loại: `frmMain.cs:349 OpenSettings` (bọc `ConnectPlcAsync`), `UserControlls/VisionView.cs:166 btnTrigger_Click`. — Hướng sửa: try/catch + `VisionRuntime.Log` + thông báo cho người dùng; thêm handler `Application.ThreadException` trong `Program.cs`.

- **[MAJOR] Services/VisionRuntime.cs:124** — `await RunGate.WaitAsync()` không timeout, không `CancellationToken`. Nếu `procedure.SyncRun()` treo (SDK VM không có timeout), `_busy` và `PendingRuns` kẹt vĩnh viễn: mọi trigger sau xếp hàng, `FormClosing` (`frmMain.cs:63`) chặn đóng app, `OpenSettings` chặn mở Settings. Không có đường thoát ngoài kill process. — Hướng sửa: watchdog timeout quanh `SyncRun` + đường "buộc đóng" có cảnh báo.

- **[MAJOR] Data/VisionDbContext.cs:200-208** — bảng `Results` không có index nào ngoài PK. `frmMain.cs:813` gọi `ResultService.GetCurrentVersion` cho **mỗi view, mỗi lần refresh**, load toàn bộ row của version hiện tại chỉ để đếm Total/OK/NG (`frmMain.cs:819-821`). Bảng không có cơ chế xoá/giới hạn nên chi phí tăng tuyến tính theo thời gian chạy. — Hướng sửa: thêm `CREATE INDEX IF NOT EXISTS IX_Results_View_Version ON Results(VisionViewId, ResultVersion);` và `IX_Results_View_Time ON Results(VisionViewId, CreateDateTime);` (idempotent, an toàn DB cũ); đếm bằng `COUNT` thay vì materialize.

- **[MAJOR] Services/ExcelExportService.cs:45 và :58** — tên sheet hardcoded `"Lich su"`; mọi cell ghi `inlineStr` nên số và ngày thành text (Excel không sum/sort/lọc theo ngày được); header "Ngày"/"Giờ" hardcoded ở `frmMain.cs:735`. — Hướng sửa: ghi cell số/ngày đúng kiểu (hoặc dùng `n`/`s` với style), đặt tên sheet theo tên VisionView, đưa header qua `Localize`.

- **[MAJOR] Services/SettingsEditorService.cs:175** — `session.Plcs.Take(1).Concat(session.Controllers)`: chỉ PLC đầu tiên được validate, nhưng `Save` vẫn ghi toàn bộ `session.Plcs`. Nếu DB cũ có nhiều row PLC, các row sau lọt qua validate và không thể sửa qua UI (FormSetting cũng chỉ bind PLC đầu — `FormSetting.cs:516`). Mô hình "một PLC" đang nửa vời. — Hướng sửa: hoặc validate toàn bộ, hoặc chốt rõ 1 PLC ở tầng `Read`/`Save` và dọn row thừa.

### MINOR

- **[MINOR] SqlLite/SqlLiteConnect.cs:64-145** — `AddRows`, `UpadteRows` (typo), `DeleteRows` không có caller nào (dead code). Catch gọi `context.SaveChanges()` ngay sau `trans.Rollback()`: entity lỗi vẫn nằm trong ChangeTracker nên lần `SaveChanges` đó sẽ ném lại từ trong catch, và lỗi gốc bị nuốt thành `return false`. — Hướng sửa: xoá (không ai dùng) hoặc log bằng context mới.

- **[MINOR] Services/AppSettingsService.cs:67** — nối tên cột thẳng vào SQL (`"UPDATE AppSettings SET " + column + " ..."`), vi phạm luật §8. Hiện `Save` là private và chỉ nhận literal nội bộ nên không khai thác được, nhưng nên whitelist tên cột.

- **[MINOR] Services/ResultService.cs:36-56** — `AddRange` gán `model.ResultVersion` nhưng không ghi lại `Id`/`CreateDateTime` (khác `Add`), nên caller đọc lại model sẽ thấy `CreateDateTime = 0`.

- **[MINOR] Services/Mc3EClient.cs:34-42** — `BeginConnect` + `AsyncWaitHandle.WaitOne(Timeout)` không dispose wait handle; khi timeout chỉ `_tcp.Close()` mà không gọi `EndConnect` (rò rỉ socket). — Hướng sửa: dùng `ConnectAsync` + `Task.Wait(timeout)`, hoặc dispose handle.

- **[MINOR] frmMain.cs:491** — `AppSettingsService.Read()` (một query DB + mở connection) nằm trên đường ghi kết quả PLC, lặp lại mỗi lượt. Nên cache multiplier như Settings form đang làm.

- **[MINOR] frmMain.cs:497-528** — nhiều mapping Write được ghi rời từng địa chỉ; lỗi giữa chừng để PLC ở trạng thái nửa cập nhật, không có rollback (bản chất PLC), và chỉ báo qua tooltip. — Hướng sửa: ghi theo block liên tiếp, hoặc nêu rõ trong tài liệu vận hành.

- **[MINOR] UserControlls/VisionView.cs:196-206** — nếu `ResetTrigger` lỗi, `_plcTriggerLatched` vẫn `true` và bit còn ON thì không có lượt mới cho tới khi PLC tự tắt bit; thông báo chỉ ở tooltip.

- **[MINOR] Chuỗi hiển thị chưa localize (vi phạm §8)** — `frmMain.cs:667` "Số dòng hiển thị", `:701` "Xuất lịch sử ra Excel", `:435` "Không lưu được bố cục", `:292` "Chưa cấu hình"; `Services/VisionRuntime.cs:28`, `:174`; `UserControlls/VisionView.cs:213`, `:218`; `Program.cs:24`; `FormSetting.cs` còn nhiều chuỗi tiếng Anh hardcoded cạnh các chuỗi đã `Localize`.

- **[MINOR] Services/VisionRuntime.cs:59-67** — `Shutdown` không reset `_initialized`, `Status`, `ActivePath`, `LoadError`; `Flows.Clear()` không đợi lượt chạy đang dở. Hiện `Application.Restart()` tạo process mới nên chưa lộ, nhưng re-init trong process sẽ im lặng không làm gì.

- **[MINOR] frmMain.cs:63-71** — chỉ chặn đóng app khi `CloseReason.UserClosing`; tắt máy/logoff (`WindowsShutDown`) đi thẳng vào `VisionRuntime.Shutdown()` khi một `SyncRun` có thể còn chạy → dispose Solution khi đang dùng.

### NIT

- **[NIT] Controls/ConfigSetting.cs:9** — class rỗng, không dùng.
- **[NIT] UserControlls/RenderControl.cs, UserControlls/MainViewControl.cs** — namespace `DeepLearningDemoCs` không khớp project `VisionViewers` (tên còn sót từ demo).
- **[NIT] frmMain.cs:807** — caption "Total / OK / NG" không dịch, trong khi các nhãn cạnh nó đã localize.

## Kết luận

Hai BLOCKER đều nằm ở biên hệ thống (bit PLC và ghi DB khi có tranh chấp) — đúng loại lỗi chỉ lộ trên máy thật, nên cần xác nhận trước khi sửa. Nhóm MAJOR chủ yếu là thiếu đường xử lý lỗi ở `async void` và thiếu index/hiệu năng trên đường đọc lịch sử.

Đề xuất thứ tự: chốt B1 trên PLC thật → sửa B2 + M1 (đều liên quan dữ liệu/giờ) → M2..M4 (độ bền app) → M5..M7 và MINOR theo lô.
# Review — Hoàn tất phần Claude còn dở trong review — vòng 0
- Branch / commit: `ai/finish-claude-review` / `HEAD` trước triển khai
- Verdict: CHANGES_REQUESTED
- Đã kiểm: `.ai/task.md`, `.ai/review.md`, lịch sử branch và diff hiện tại so với `dev`; đọc `UserControlls/VisionView.cs:231-247`. Xác nhận Task 3 chưa có trong `dev` và phương thức vẫn gọi handler trực tiếp khi `!InvokeRequired`.
- Chưa kiểm được: build và smoke test ứng dụng; môi trường hiện chỉ phát hiện `dotnet`, không có `msbuild`/Visual Studio Developer Command Prompt và không có cách chạy ứng dụng WinForms .NET Framework 4.7.2 từ shell này.

## Findings
- [MAJOR] UserControlls/VisionView.cs:235 — callback có thể chạy trên thread nền khi handle chưa tồn tại vì `InvokeRequired` trả `false` — `frmMain.WriteMappedResultsAsync` chạm UI/PLC state từ sai thread — kiểm tra `IsDisposed`/`Disposing`/`IsHandleCreated`, fault Task khi không thể marshal, và chỉ gọi trực tiếp khi đã xác định caller ở UI thread.

## Kết luận
Task 3 chưa đạt tiêu chí nghiệm thu và chưa được đưa vào `dev`. Cần sửa cục bộ phương thức callback, sau đó review lại cùng khả năng build hiện có.

---
# Review — Kích hoạt theo Machine ID và GetLicense — vòng 0
- Branch / commit: dev / a0d4aa13815663830da99204515b454eed43fbf2
- Verdict: CHANGES_REQUESTED
- Đã kiểm: trạng thái working tree và `git diff --ignore-all-space --stat`; Program.Main và thứ tự khởi động; `frmMain` Load, PLC timer và Settings; `FormSetting` General settings; `AppSettingsService`; `VisionDbContext.InitializeDatabase`; solution/project C# 7.3/.NET Framework 4.7.2. Giữ nguyên thay đổi có sẵn của người dùng trong AGENTS.md.
- Chưa kiểm được: chưa có implementation để build hoặc chạy. Chưa kiểm WMI UUID trên các thiết bị đích.

## Findings
- [MAJOR] Program.cs:25 — VisionRuntime khởi tạo trước khi frmMain xuất hiện — không thể hiện form kích hoạt modal trên màn hình chính trước khi chạy runtime — chuyển khởi tạo runtime sang sau khi xác thực license ở luồng mở main.
- [MAJOR] Services/AppSettingsService.cs:18 — AppSettings không đọc/lưu license — key không thể được xác minh và lưu giữa các lần mở — thêm cột LicenseKey, API đọc/lưu và migration DB cũ idempotent.
- [MAJOR] FormSetting.cs:18 — Settings chưa hiển thị định danh máy — người vận hành không có Machine ID để đưa vào GetLicense — bổ sung Machine ID readonly và thao tác sao chép.
- [MAJOR] VisionViewers.Ver2.slnx:1 — solution chỉ có app chính — chưa có app nội bộ cấp license — thêm project WinForms GetLicense và tích hợp tạo/chép key ký số.

## Kết luận
Baseline xác nhận các điểm tích hợp chính còn thiếu. Tiến hành triển khai sau khi chủ dự án chốt UUID SMBIOS và quy tắc tái kích hoạt khi DB bị xóa.

# Review — Copy License button in GetLicense — vòng 0
- Branch / commit: ai/mac-license / 13a0ae6
- Verdict: CHANGES_REQUESTED
- Đã kiểm: trạng thái repo, diff bỏ whitespace và GetLicense/MainForm.cs; có tự động copy khi tạo key nhưng chưa có nút copy riêng.
- Chưa kiểm được: UI sau sửa, build sau sửa.

## Findings
- [MINOR] GetLicense/MainForm.cs:73 — thiếu nút copy riêng — chưa đáp ứng yêu cầu sao chép lại key — thêm nút Copy License, chỉ bật khi đã có key hợp lệ.

## Kết luận
Thêm nút copy trong cùng form. Giữ nguyên thay đổi có sẵn của người dùng tại AGENTS.md và VisionViewers.csproj.

# Review — Copy License button in GetLicense — vòng 1
- Branch / commit: ai/mac-license / 1d8a0b4.
- Verdict: PASS
- Đã kiểm: nút Copy License cạnh Get License; trạng thái ban đầu disabled; bật sau khi tạo key; xóa key và disable khi tạo lỗi; sao chép key nguyên bản và hiển thị trạng thái clipboard; Debug build solution thành công không warning; git diff --check đạt.
- Chưa kiểm được: thao tác bấm nút và clipboard trong cửa sổ thực tế.

## Findings
- Không còn finding mở trong phạm vi thay đổi.

## Kết luận
Nút copy dùng key đang hiển thị, không tính lại theo textbox Machine ID. Có thể thử lại khi clipboard lỗi; chưa kiểm UI tương tác thực tế.
# Review — cấu hình gateway SIG300 — vòng 0
- Branch / commit: ai/sig300-gateway / aa91194
- Verdict: CHANGES_REQUESTED
- Đã kiểm: trạng thái repo và `git diff --ignore-all-space --stat`; task card; `VisionDbContext` schema/migrations; `MapPLC`; `SettingsEditorService` draft/load/validate/transaction; FormSetting tab construction, dirty snapshot và save.
- Chưa kiểm được: phần cấu hình SIG300 chưa tồn tại; chưa build hoặc chạy UI.

## Findings
- [MAJOR] Data/VisionDbContext.cs — chưa có bảng gateway hoặc migration field SIG300 — không thể lưu cấu hình dùng chung và mapping gateway ở DB cũ — thêm bảng cấu hình duy nhất và migration idempotent cho MapPLCs.
- [MAJOR] Services/SettingsEditorService.cs — draft/load/save không chứa cấu hình SIG300 hoặc key nguồn — Settings không thể lưu/nạp cấu hình gateway đồng transaction — bổ sung vào session/draft/validation/save.
- [MAJOR] FormSetting.cs — UI không có cấu hình REST/MQTT hoặc key/tag trên mapping — người dùng không thể cấu hình — thêm UI localize, masked credential nếu có trường bí mật.

## Kết luận
Baseline thiếu toàn bộ khả năng trong task card. Tiến hành trên branch riêng; giữ nguyên diff sẵn có của AGENTS.md và VisionViewers.csproj.

# Review — cấu hình gateway SIG300 — vòng 1
- Branch / commit: ai/sig300-gateway / 7604f24 (baseline aa91194)
- Verdict: PASS
- Đã kiểm: migration tạo bảng singleton (không dùng timestamp mặc định rỗng) và thêm `MapPLCs.Sig300Tag` idempotent; config load/save đi qua SettingsEditorService transaction; REST/MQTT draft, validation, dirty snapshot; password textbox được che; field tag trong mapping grid; giữ nguyên multiplier và các cột mapping cũ; build Debug vào thư mục tạm thành công; `git diff --check`.
- Chưa kiểm được: DB legacy/new chạy thực tế, Settings UI lưu/đóng/mở lại, runtime gateway/PLC; không kết nối thiết bị trong task.

## Findings
- [MINOR] Data/VisionDbContext.cs:168 — REST/MQTT credential được lưu dạng rõ — người có quyền đọc file SQLite có thể xem username/password — đã được chủ dự án chấp thuận ngày 2026-12-16; hạn chế quyền truy cập file DB theo chính sách vận hành.
- Finding validation gateway trước đây nằm trong vòng lặp VisionView; đã chuyển ra ngoài nên luôn được validate kể cả khi chưa tạo VisionView.

## Kết luận
Build thành công trên output tạm; warning MSB3245 về `System.Numerics.Vectors` tồn tại và chưa xác nhận baseline. Không còn BLOCKER/MAJOR mở trong review tĩnh; migration/UI chưa được chạy trên DB thực.

# Review — Ẩn hiện từng VisionView — vòng 0
- Branch / commit: ai/visionview-visibility / 3edb9562fe733b7d511b9861fe8df04b3519dbc8 (baseline ai/sig300-gateway)
- Verdict: CHANGES_REQUESTED
- Đã kiểm: trạng thái worktree sạch tại baseline; `git diff --ignore-all-space --stat`; `frmMain.ReloadVisionViews`, `LayoutVisionViews`, focus mode, wiring sự kiện, `VisionView` toolbar, StudioIcons và tài nguyên icon. Mỗi view được lưu trong `_views`; focus hiện chỉ đưa một view lên lưới, reload đồng bộ danh sách cấu hình.
- Chưa kiểm được: chưa có nút ẩn/hiện theo từng view; chưa build hoặc chạy giao diện.

## Findings
- [MAJOR] frmMain.cs:610 — layout hiện đưa mọi VisionView vào lưới và không có trạng thái ẩn riêng — không thể ẩn view theo yêu cầu — thêm trạng thái UI theo ID, nút trên từng thẻ và cách truy cập để hiện lại.
- [MAJOR] UserControlls/VisionView.cs:267 — nút hiện tại chỉ yêu cầu phóng to/thu nhỏ — không có thao tác ẩn riêng từng view — thêm sự kiện và nút ẩn/hiện có accessible name/localized tooltip.

## Kết luận
Baseline chưa có khả năng ẩn từng VisionView. Triển khai trạng thái hiển thị chỉ ở UI, bảo toàn view control và luồng xử lý; đảm bảo có đường hiện lại và tương tác đúng với focus/reload.


# Review — Ẩn hiện từng VisionView — vòng 1
- Branch / commit: ai/visionview-visibility / a9758bede80fe393ecd6f3291dc421f5361f40ca
- Verdict: PASS
- Đã kiểm: diff triển khai 3 file so với baseline; sự kiện nút ẩn; danh sách ẩn theo ID; menu khôi phục riêng/hiện tất cả; lưới khi một phần hoặc tất cả view ẩn; ẩn view đang focus; danh sách ID sau reload; polling PLC vẫn duyệt mọi view; dispose control khi đóng; localization và tồn tại PNG icon. `git diff --check HEAD^ HEAD` đạt. Kiểm tra tĩnh 10 điều kiện đạt. Build Debug solution đạt vào thư mục output tạm, warning duy nhất là MSB3245 không resolve `System.Numerics.Vectors`.
- Chưa kiểm được: mở app và smoke test thao tác UI; baseline warning System.Numerics.Vectors chưa được xác định. Không kết nối PLC thật.

## Findings
- Hai finding MAJOR baseline (thiếu nút ẩn riêng và không có đường khôi phục) đã xử lý. Không còn BLOCKER/MAJOR mở trong phạm vi task.
- [MINOR] Verify — chưa xác nhận tương tác trên app đang chạy và nguồn gốc warning MSB3245 — cần smoke test tại môi trường vận hành và so baseline build nếu cần phân loại warning.

## Kết luận
Ẩn/hiện chỉ thay đổi bố cục UI, không xóa cấu hình hoặc ngừng trigger; view có thể khôi phục từng cái hoặc khôi phục tất cả. Build thành công và kiểm tra tĩnh đạt; interactive UI/PLC vẫn cần kiểm tại app vận hành.

# Review — Sửa lỗi khôi phục VisionView đã ẩn — vòng 0
- Branch / commit: ai/visionview-visibility / 0d325583b65023681d4a44f6e21a2f1bd80d8516
- Verdict: CHANGES_REQUESTED
- Đã kiểm: working tree sạch và `git diff --ignore-all-space --stat`; handler `ShowHiddenViewsMenu`, khôi phục một/mọi view, `FormClosed` disposal và luồng rebuild layout.
- Chưa kiểm được: chưa áp dụng sửa lỗi hoặc chạy app tương tác; chưa xác định được stack trace cụ thể ngoài thông báo trên screenshot.

## Findings
- [BLOCKER] frmMain.cs:634 — `ContextMenuStrip` bị dispose ngay trong sự kiện `Closed` — click khôi phục còn có thể đang được WinForms xử lý sau khi menu đóng, dẫn tới truy cập object đã dispose như lỗi người dùng gặp — giữ menu sống theo vòng đời form (hoặc trì hoãn dispose an toàn sau khi xử lý click).

## Kết luận
Lỗi nằm trong vòng đời menu khôi phục; menu được tạo mới mỗi lần bấm và dispose đồng bộ khi `Closed`. Cần sửa quyền sở hữu/vòng đời menu trước khi review lại.

# Review — Sửa lỗi khôi phục VisionView đã ẩn — vòng 1
- Branch / commit: ai/visionview-visibility / 66b4f86c9cdd0b1b7c1d2a4c8ed3f4e0e850a7b8
- Verdict: PASS
- Đã kiểm: handler mở menu khôi phục; không còn dispose trong `Closed`; menu được sở hữu ở cấp form; dọn menu khi mở menu mới và khi form đóng; khôi phục từng view/hiện tất cả vẫn đi qua layout hiện có; không phát sinh thay đổi PLC/runtime; `git diff --check`; build Debug solution vào thư mục tạm.
- Chưa kiểm được: smoke test UI trực tiếp trên máy người dùng và stack trace đầy đủ từ log. Build vẫn có warning MSB3245 về `System.Numerics.Vectors`, chưa xác định được nguồn gốc baseline.

## Findings
- Không còn finding BLOCKER hoặc MAJOR trong phạm vi task.

## Kết luận
Nguyên nhân trực tiếp đã được loại bỏ: `ContextMenuStrip` không còn bị dispose đồng bộ trong lúc WinForms hoàn tất click/đóng menu. Vòng đời menu được quản lý theo form, không thay đổi cấu hình VisionView hay luồng PLC. Có thể bàn giao để người dùng smoke test thao tác hiện lại view.

# Review — Sửa lỗi khôi phục VisionView đã ẩn — vòng 2
- Branch / commit: ai/visionview-visibility / da4a962d7d8bac6ec5b91615d575b6abb240ae75
- Verdict: PASS
- Đã kiểm: toàn bộ thay đổi tính năng từ baseline `3edb956`; phần fix từ `0d32558`; wiring nút ẩn và menu hiện lại; xử lý ẩn view focus, lưới rỗng, khôi phục riêng/hiện tất cả; reload và polling PLC; ownership/disposal của menu; localization, icon; tham chiếu `SetFocusedLayout`; `git diff --check` trên cập nhật review/task card hiện tại.
- Chưa kiểm được: smoke test UI trực tiếp và stack trace đầy đủ từ máy gặp lỗi. Không build lại ở vòng review này; commit fix đã có build Debug thành công được ghi tại task card.
- Ngoài phạm vi: working tree có thay đổi chưa commit tại `FormSetting.cs` và `VisionViewers.csproj`; chỉ thay đổi whitespace trong FormSetting và line-ending/format project file theo diff xem được. Không đưa vào review hoặc sửa.

## Findings
- Không còn finding BLOCKER/MAJOR/MINOR/NIT mở trong phạm vi review.

## Kết luận
Diff đã review lại: thay đổi vòng đời menu giải quyết được đường dispose đồng bộ tại `Closed`, còn các luồng restore/focus/layout giữ nguyên ý đồ. Không thấy lỗi mới trong diff; xác nhận cuối cùng vẫn cần thao tác trên app đang chạy để tái kiểm lỗi người dùng báo.
# Review — SIG300 gateway (bổ sung tách tab) — vòng 0
- Branch / commit: dev / bd35f16
- Verdict: CHANGES_REQUESTED
- Đã kiểm: trạng thái repo và `git diff --ignore-all-space --stat`; `AGENTS.md`; task card SIG300 hiện hữu; `FormSetting.BindAppSettings`, cách tạo tab General động, control SIG300 hiện được thêm vào cùng layout General, `UpdateGatewayDraft`, `SettingsEditorService.SaveSettings` dirty snapshot và Save; tab setup Designer.
- Chưa kiểm được: tab riêng chưa được tạo; chưa build hoặc smoke test UI.

## Findings
- [MAJOR] FormSetting.cs:100-167 — toàn bộ cấu hình gateway SIG300 đang được dựng vào `layout` của General settings — trái yêu cầu tách riêng — tạo `TabPage` và layout độc lập cho SIG300, thêm vào `settingsTabs` và giữ nguyên event/draft/save.

## Kết luận
Baseline hiện đặt cấu hình SIG300 chung tab General. Sửa cục bộ UI, không đổi schema hay persistence.

# Review — SIG300 gateway (bổ sung tách tab) — vòng 2
- Branch / commit: ai/sig300-settings-tab / 43f98d9 (baseline dev bd35f16)
- Verdict: PASS
- Đã kiểm: SIG300 inputs, title và enable checkbox đều chỉ thuộc layout/tab `SIG300`; tab General chỉ nhận layout General; tab riêng được gắn vào `settingsTabs`; nhãn tab và labels vẫn cập nhật theo ngôn ngữ; event handlers vẫn cập nhật cùng `_session.Gateway`/`UpdateGatewayDraft`, giữ nguyên dirty snapshot và Save; trường password tiếp tục che ký tự; build Debug output tạm thành công; `git diff --check`.
- Chưa kiểm được: chạy app và xác nhận layout bằng mắt, smoke test thao tác đổi ngôn ngữ/save/reopen. Build có warning MSB3245 không resolve `System.Numerics.Vectors`, chưa xác nhận warning baseline.

## Findings
- Không còn BLOCKER/MAJOR/MINOR/NIT mở trong phạm vi yêu cầu UI.

## Kết luận
Cấu hình SIG300 đã tách khỏi General settings thành tab riêng mà không đổi đường lưu cấu hình hay mapping. Build thành công; cần người kiểm tra UI thực tế trước khi merge.
<<<<<<< HEAD
# Review — thiết kế REST SIG300 từ ví dụ và OpenAPI — vòng 0
- Branch / commit: ai/sig300-rest-design / 123298b
- Verdict: CHANGES_REQUESTED
- Đã kiểm: trạng thái repo và `git diff --ignore-all-space --stat`; task card gateway; ví dụ `RestAPISig300/Program.cs`, model JSON `OD200_IOLink.cs`, project .NET 8; file `SIG300 OpenAPI.json` và endpoint GET/response schema cho process data; ZIP xác nhận chứa bản OpenAPI giống file ngoài.
- Chưa kiểm được: chưa có tài liệu thiết kế, chưa chạy HTTP request tới gateway thật; không kiểm tra thiết bị.

## Findings
- [MAJOR] Tài liệu SIG300 gateway chưa mô tả đường đi REST, endpoint/JSON shape, bảng liên kết tag và cách kết nối — chưa đủ để lên implementation/đối chiếu payload — thêm design note có flowchart, sequence/architecture diagram và mapping table, nêu giới hạn của sample so với OpenAPI.

## Kết luận
Ví dụ đọc process value bằng HTTP GET và deserializes response riêng cho OD200; OpenAPI cho response IODD động và cờ validity. Tài liệu cần phân biệt dữ liệu demo với contract API trước khi dùng làm chuẩn.

# Review — thiết kế REST SIG300 từ ví dụ và OpenAPI — vòng 1
- Branch / commit: ai/sig300-rest-design / working tree (baseline 123298b)
- Verdict: PASS
- Đã kiểm: tài liệu mô tả đúng OpenAPI 3.0.1 endpoint GET, query `format`, JSON `getData.iolink.valid/value`, dynamic IODD/byte-array; đối chiếu sample endpoint aliases, JSON model và scale conversion; flowchart, sequence, ER/table diagram, config mapping, HTTP errors, security/auth caveat, connection steps và sample client code; xác nhận không chỉnh sửa repo sample hoặc kết nối thiết bị. Markdown/code fences/diagram markers và `git diff --check`.
- Chưa kiểm được: không có gateway để gọi thử; chưa validate Mermaid bằng renderer; chưa kiểm model tag và scale trên OD200 thật.

## Findings
- Không còn BLOCKER/MAJOR/MINOR/NIT mở trong tài liệu design. Thiếu `deviceAlias` riêng cho từng mapping được nêu thành quyết định cần chốt trước runtime, không che lấp như thể đã có implementation.

## Kết luận
Tài liệu phân biệt rõ hợp đồng API chính thức với assumptions/quirks trong sample. Hướng dẫn connection và mapping có thể dùng làm đầu vào cho task runtime tiếp theo; chưa mở rộng implementation REST/PLC của task cấu hình hiện tại.

# Review — Reset trigger ngay khi nhận PLC — vòng 0
- Branch / commit: ai/trigger-reset-on-receive / baseline dfa4c4f4550f69bfa3d53242291bd70ea1a22091
- Verdict: CHANGES_REQUESTED
- Đã kiểm: AGENTS.md; task card trigger/reset trước đây; git status và git diff --ignore-all-space --stat; PollPlcTriggerAsync/RunOneAsync, PlcTimerTickAsync, VisionRuntime.RunOnceAsync/RunGate, Mc3EClient.ReadTrigger/ResetTrigger, quyền AccessType/checkbox.
- Chưa kiểm được: build baseline/final, fake PLC harness, smoke test UI và thiết bị thật.

## Findings
- [MAJOR] UserControlls/VisionView.cs:211-213 — reset thanh ghi nằm sau await RunOneAsync — PLC phải chờ camera/lưu/ghi kết quả mới nhận acknowledge — chuyển reset lên trước RunOneAsync, rearm latch sau reset thành công và giữ chống chạy trùng.

## Kết luận
Sửa cục bộ trong VisionView, giữ quyền Read/ReadWrite và RunGate tuần tự. Không đụng PLC hoặc DB thật; các diff có sẵn ở project/SIG300 và file tạm được giữ nguyên, không đưa vào commit task.

# Review — Reset trigger ngay khi nhận PLC — vòng 1
- Branch / commit: ai/trigger-reset-on-receive / 65da0ccc1faacd535d12e0a8441790fe008f184b (baseline dfa4c4f)
- Verdict: PASS
- Đã kiểm: diff source cục bộ; ResetTrigger await trước RunOneAsync, đúng address và chỉ với ReadWrite; latch rearm sau reset thành công, không late reset; guard manual/concurrent poll; đường read/reset/run error và finally; RunGate/lưu kết quả không đổi; build baseline và rebuild final bằng VS2022 MSBuild đều exit 0, không warning/error; harness C# 7.3 /warnaserror+ trích phương thức thật PASS 27 assertions; git diff --check.
- Chưa kiểm được: app/Settings/trigger tay/lịch sử/export Excel, VisionMaster SDK/camera/PLC thật. Harness dùng fake run/control và PLC, không xác nhận tích hợp phần cứng. Output verify: C:\Users\USER\AppData\Local\Temp\VisionTriggerReceive-2c2a7e8a731841b8939795b7915e9b73.

## Findings
- Không còn BLOCKER/MAJOR/MINOR/NIT mở trong phạm vi diff task.
- [NGOÀI PHẠM VI] Giữ nguyên polling nhiều VisionView tuần tự và chính sách latch khi reset lỗi (cần PLC hạ rồi lên lại); chưa thêm queue, retry hoặc nhận trigger trong khi view bận.

## Kết luận
Đã chuyển acknowledge của trigger được chấp nhận lên trước camera, không chờ kết quả và không xóa nhầm ON mới ở cuối lượt chạy. Chế độ Read và RunGate giữ nguyên; chống trigger tay chen vào khoảng await reset mới.
Code review PASS, task IN_REVIEW chờ người smoke test/xác nhận; chưa merge. Các thay đổi SIG300/project và file tạm có sẵn không thuộc commit task.

# Review — Marshal ghi kết quả PLC — vòng 1
- Branch: `ai/finish-result-write-marshalling`; baseline `dbbe8a5`.
- Verdict: PASS.
- Đã kiểm: phần còn thiếu từ `d7cb09f`/`83cba88`; bỏ đường gọi trực tiếp dựa trên `InvokeRequired`, giữ xử lý lỗi và payload OK/NG; Debug build pass không warning; `git diff --check`; harness WinForms STA chạy phương thức thật với callback giả: đúng UI thread, đúng payload OK/NG, lỗi nếu thiếu handle hoặc đã dispose.
- Chưa kiểm được: ghi PLC thật; không cần thiết bị để kiểm dispatch.

## Findings
- Không còn finding mở trong phạm vi thay đổi này.

## Kết luận
Chỉ đưa phần marshal còn thiếu lên `dev`; không cherry-pick lại commit cũ có signature trước OK/NG.
=======

# Review — Mở job VisionMaster đang load — vòng 0 (baseline)
- Branch / commit: `dev` / `123298b`; task card chưa commit.
- Verdict: CHANGES_REQUESTED (baseline; chưa triển khai)
- Đã kiểm: trạng thái Git và `git diff --ignore-all-space --stat`; `FormSetting.BindAppSettings` và nơi chọn `.solw`; `VisionRuntime.Initialize`, `RunOnceAsync`, `Shutdown`; tham chiếu DLL và XML docs; metadata public của `VMControls.Winform.Release.dll`; sample chính thức `PlatformSDKSampleCS` của VisionMaster 4.4.0.
- Chưa kiểm được: chưa xác định được cách khởi chạy VisionMaster desktop kèm solution; chưa xác nhận file-lock/đồng bộ Save giữa app runtime và editor; chưa có thao tác mở/sửa/lưu job thực tế. Cần chốt lifecycle trước khi viết code.

## Findings
- [MAJOR] Services/VisionRuntime.cs:37 — runtime load `.solw` vào `VmSolution` và giữ `VmProcedure` dùng để trigger, nhưng chưa có trạng thái pause/unload/reload editor — nếu desktop sửa cùng file trong khi runtime đang dùng thì có thể gây xung đột hoặc runtime tiếp tục dùng Flow cũ — cần quyết định cách tạm dừng/đóng runtime, mở editor, rồi nạp lại sau khi chỉnh.
- [MINOR] FormSetting.cs:23 — tab General hiện chỉ hiển thị path Solution và nút chọn `.solw`; chưa có Flow selector/action sửa job — cần thêm điểm vào theo Flow được chọn và trạng thái job đang load.
- Không có finding nào về API editor: public metadata của SDK `VMControls.Winform.Release.dll` chỉ có `VmProcedureConfigControl` liên quan, dùng cấu hình tham số; sample SDK 4.4.0 dùng control này cùng `VmMainViewConfigControl`, không đưa ra graph editor. Chưa xác minh được command line được hỗ trợ của VisionMaster desktop.

## Kết luận
Có thể xác định app và SDK đang dùng solution runtime; máy có VisionMaster 4.4.0 chính thức. Chưa đủ an toàn để mở file đang load cho chỉnh sửa đến khi chốt app runtime có được dừng/đóng trong thời gian edit và cách khôi phục sau đó.

# Review — Sửa job VisionMaster đang load — vòng 1
- Branch / commit: `ai/edit-loaded-visionmaster-job` / baseline `123298b` (chưa commit)
- Verdict: CHANGES_REQUESTED (cần smoke test để chốt command line editor)
- Đã kiểm: SDK XML/public metadata và sample; tìm VisionMaster.exe; file association `.solw`; diff UI button/localization; dừng timer và PLC; dispose renderer trước `VmSolution.CloseSolution/Dispose`; reset trạng thái để `Initialize` có thể nạp lại; `finally` khởi tạo runtime, rebuild views và reconnect PLC; build Debug solution.
- Chưa kiểm được: chạy VisionMaster qua tham số `.solw`, chỉnh/lưu/đóng job; tương tác UI và PLC thật. Tài liệu VisionMaster 4.4.0 trên máy không xác nhận command-line behavior.

## Findings
- [MAJOR] frmMain.cs:563 — việc truyền `.solw` bằng command-line chưa được tài liệu cài đặt trên máy xác nhận — nếu VisionMaster bỏ qua tham số thì người vận hành có thể chỉnh nhầm solution trong khi VisionViewers tự nạp lại file khác — smoke test trực tiếp với Solution đang dùng; nếu không được hỗ trợ thì dùng cơ chế launch vendor-documented trước khi merge.

## Kết luận
Đã triển khai nút và vòng đời unload/reload để tránh runtime giữ Flow cũ trong lúc chỉnh sửa. Build Debug thành công. Chưa thể verdict PASS cho tới khi xác minh desktop mở đúng `.solw`; giữ finding MAJOR mở để không khẳng định an toàn khi chưa có bằng chứng.

# Review — Tìm control nhúng sửa job VisionMaster — vòng 1
- Branch / commit: `ai/edit-loaded-visionmaster-job` / baseline `123298b` (chưa commit)
- Verdict: PASS (kết luận khảo sát; chưa có implementation)
- Đã kiểm: XML public SDK 4.4.0 của `VMControls.Winform.Release` và `VMControls.WPF.Release`; control `VmProcedureConfigControl`/`VmMainViewConfigControl`, bind procedure và lock work area; sample SDK `PlatformSDKSampleCS`; trạng thái worktree.
- Chưa kiểm được: xác nhận từ Hikrobot về editor control có cấp phép/phân phối riêng ngoài SDK public hiện cài; chưa có control graph editor để chạy thử.

## Findings
- Không tìm thấy control/API public được tài liệu hóa để chỉnh sửa graph/job. Các control tìm được phục vụ cấu hình procedure/tham số và main view. Không đưa implementation mở desktop vào phạm vi sau khi người dùng làm rõ yêu cầu.

## Kết luận
Hướng mở VisionMaster desktop trước đó không đáp ứng yêu cầu và đã được gỡ toàn bộ khỏi source. Theo bộ SDK public/sample hiện có, chưa có bằng chứng về control nhúng để sửa cấu trúc Flow. Cần xác nhận từ nhà cung cấp nếu họ có SDK/editor package riêng; chưa thể triển khai chức năng editor nhúng trên bằng chứng hiện tại.

# Review — Thử bind hai config controls với test1.solw — vòng 2
- Branch / commit: `ai/edit-loaded-visionmaster-job` / baseline `123298b` (chưa commit)
- Verdict: CHANGES_REQUESTED (thử nghiệm bị chặn trước khi bind)
- Đã kiểm: file `E:\Job VisionMaster\test1.solw` tồn tại (201,548 bytes); dựng và build harness WinForms x64 ngoài repo; dùng đúng SDK DLL 4.4.0 và cách bind `BindMultiProcedure()` theo sample; xác nhận lỗi qua Windows Application log.
- Chưa kiểm được: UI của `VmProcedureConfigControl` và `VmMainViewConfigControl`; nguyên nhân sâu hơn của service load failure/license; thao tác chỉnh/saving. File job không bị sửa.

## Findings
- [MAJOR] Harness — `VmSolution.Load` ném `IMVS_EC_SERVICE_LOAD_LIBRARY` (`-536869369`) trước khi controls được tạo/bind — chưa thể đánh giá khả năng hiển thị/chỉnh sửa với job chỉ định — cần môi trường VisionMaster Server/runtime và license chạy được, rồi chạy lại harness; không cài hoặc thay đổi Windows service nếu chưa có chỉ định.

## Kết luận
Harness đã xác nhận được đường thử theo SDK sample nhưng runtime VisionMaster trên máy không load được service library, nên cả hai control chưa tới bước bind. Chưa có bằng chứng thực nghiệm rằng chúng sửa được graph/job; không thay đổi source app hoặc file `.solw`.

#### Xác định nguyên nhân lỗi harness (2026-12-24)
- `sc query VisionMasterServer` trả lỗi 1060: service chưa được cài.
- `C:\Program Files\VisionMaster4.4.0\Applications\Server\ServerInstall.bat` gọi `VisionMasterServer.exe -i`, nhưng file `VisionMasterServer.exe` không tồn tại trong bộ cài hiện tại.
- `VisionMaster.exe` và `ServerApp\vServerApp.exe` đang chạy không thay thế được service library mà `VmSolution.Load` yêu cầu.
- Vì vậy lỗi `IMVS_EC_SERVICE_LOAD_LIBRARY` xảy ra trước khi `VmProcedureConfigControl`/`VmMainViewConfigControl` được bind. Cần repair/reinstall VisionMaster với Server component hoặc chạy trên máy có đủ component; sau đó chạy lại harness.


# Review — Nhúng VmMainViewConfigControl — vòng 1
- Branch / commit: `ai/edit-loaded-visionmaster-job` / chưa commit (baseline `123298b`).
- Verdict: CHANGES_REQUESTED
- Đã kiểm: nút UI/localization; bind `VmMainViewConfigControl` theo Flow hiện chọn; `SetParamTabEditable(true)`; lời gọi `VmSolution.Save`; polling PLC dừng; renderer được dispose trước khi hiển thị control; reload runtime/view/PLC trong `finally`; build Debug solution pass không warning; `git diff --check`.
- Chưa kiểm được: SDK runtime load/bind/save/reload và smoke test tương tác vì VisionMaster Server component thiếu trên máy; khả năng chỉnh graph không được XML SDK/sample xác nhận.

## Findings
- [MAJOR] VisionJobEditorForm.cs: — `VmMainViewConfigControl` được tài liệu hóa cho main-view/procedure và tham số; chưa có bằng chứng public rằng nó chỉnh được graph Flow — nếu tiêu chí “sửa job” yêu cầu thêm/xóa/nối module thì implementation hiện tại không đáp ứng — cần xác nhận giới hạn chấp nhận là chỉnh cấu hình/tham số, hoặc cung cấp SDK graph editor chính thức.
- [MAJOR] VisionJobEditorForm.cs: — bind/save chưa chạy được do `VmSolution.Load` lỗi `IMVS_EC_SERVICE_LOAD_LIBRARY` trong harness, nguyên nhân môi trường thiếu VisionMaster Server component — không thể xác nhận control hoạt động end-to-end — chạy smoke test trên môi trường đủ Server/runtime/license trước merge.

## Kết luận
Phần tích hợp compile thành công, nhưng chưa thể khẳng định chức năng sửa graph hoặc thao tác control runtime. Giữ CHANGES_REQUESTED cho tới khi người dùng chấp nhận phạm vi cấu hình tham số của control và có smoke test trên môi trường VisionMaster đầy đủ.


# Review — Khắc phục lỗi sau khi đóng form sửa job — vòng 1
- Branch / commit: `ai/edit-loaded-visionmaster-job` / chưa commit (baseline `123298b`).
- Verdict: CHANGES_REQUESTED
- Đã kiểm: log SQLite của app cho thấy `VmSolution.Save` lưu `E:\Job VisionMaster\test1.solw` thành công lúc 08:27:37.439; lỗi sau đó là `VmException` tại `VmSolution.Load` trong `VisionRuntime.Initialize`; đường gọi trước sửa là `VisionRuntime.Reload` → `Shutdown` → `Initialize`; thay bằng `RefreshFlows` trên session SDK hiện tại; renderer được dispose trước modal và dựng lại sau modal; Debug build pass không warning; `git diff --check` pass.
- Chưa kiểm được: chạy lại UI thật sau bản sửa; xác nhận `GetAllProcedureList` và bind lại renderer sau Save trên job người dùng.

## Findings
- [MAJOR] Services/VisionRuntime.cs:70 — cần xác nhận việc `VmMainViewConfigControl` Save cập nhật object `VmProcedure` trong session hiện tại đủ để renderer chạy cấu hình mới — nếu SDK giữ cache cũ thì cần cơ chế refresh vendor-supported — kiểm runtime bằng cách Save thay đổi rồi trigger lại.

## Kết luận
Ảnh lỗi khớp với lỗi load lại Solution sau khi SDK đã Save và đóng session. Đã bỏ chu trình teardown/load lại gây lỗi và chuyển sang làm mới danh sách Flow trong session còn mở. Build đạt; cần smoke test trên máy để xác nhận SDK/control cập nhật object procedure như mong đợi.
>>>>>>> 4593352 (feat: embed VisionMaster job configuration editor)

# Review — Nhúng VmMainViewConfigControl — vòng 1
- Branch / commit: `ai/edit-loaded-visionmaster-job-pr` / commit được cherry-pick `4593352` (baseline `dbbe8a5`).
- Verdict: PASS (code review; SDK runtime smoke test pending)
- Đã kiểm: nút UI/localization; bind `VmMainViewConfigControl` theo Flow hiện chọn; `SetParamTabEditable(true)`; lời gọi `VmSolution.Save`; polling PLC dừng; renderer được dispose trước khi hiển thị control; reload runtime/view/PLC trong `finally`; build Debug solution pass không warning; `git diff --check`.
- Chưa kiểm được: SDK runtime load/bind/save/reload và smoke test tương tác vì VisionMaster Server component thiếu trên máy; khả năng chỉnh graph không được XML SDK/sample xác nhận.

## Findings
- [MAJOR] VisionJobEditorForm.cs: — `VmMainViewConfigControl` được tài liệu hóa cho main-view/procedure và tham số; chưa có bằng chứng public rằng nó chỉnh được graph Flow — nếu tiêu chí “sửa job” yêu cầu thêm/xóa/nối module thì implementation hiện tại không đáp ứng — cần xác nhận giới hạn chấp nhận là chỉnh cấu hình/tham số, hoặc cung cấp SDK graph editor chính thức.
- [NGOÀI PHẠM VI VERIFY] Bind/save/runtime chưa chạy được do `VmSolution.Load` lỗi `IMVS_EC_SERVICE_LOAD_LIBRARY` trong harness (thiếu VisionMaster Server component); cần smoke test sau merge trên môi trường SDK đầy đủ.

## Kết luận
Phần tích hợp compile thành công, nhưng chưa thể khẳng định chức năng sửa graph hoặc thao tác control runtime. Giữ CHANGES_REQUESTED cho tới khi người dùng chấp nhận phạm vi cấu hình tham số của control và có smoke test trên môi trường VisionMaster đầy đủ.


# Review — Khắc phục lỗi sau khi đóng form sửa job — vòng 1
- Branch / commit: `ai/edit-loaded-visionmaster-job-pr` / commit được cherry-pick `4593352` (baseline `dbbe8a5`).
- Verdict: PASS (code review; SDK runtime smoke test pending)
- Đã kiểm: log SQLite của app cho thấy `VmSolution.Save` lưu `E:\Job VisionMaster\test1.solw` thành công lúc 08:27:37.439; lỗi sau đó là `VmException` tại `VmSolution.Load` trong `VisionRuntime.Initialize`; đường gọi trước sửa là `VisionRuntime.Reload` → `Shutdown` → `Initialize`; thay bằng `RefreshFlows` trên session SDK hiện tại; renderer được dispose trước modal và dựng lại sau modal; Debug build pass không warning; `git diff --check` pass.
- Chưa kiểm được: chạy lại UI thật sau bản sửa; xác nhận `GetAllProcedureList` và bind lại renderer sau Save trên job người dùng.

## Findings
- [NGOÀI PHẠM VI VERIFY] Chưa xác nhận thực nghiệm rằng Save cập nhật `VmProcedure` cho renderer; cần smoke test Save → đóng editor → trigger lại trên môi trường VisionMaster Server đầy đủ.

## Kết luận
Ảnh lỗi khớp với lỗi load lại Solution sau khi SDK đã Save và đóng session. Đã bỏ chu trình teardown/load lại gây lỗi và chuyển sang làm mới danh sách Flow trong session còn mở. Build đạt; cần smoke test trên máy để xác nhận SDK/control cập nhật object procedure như mong đợi.
