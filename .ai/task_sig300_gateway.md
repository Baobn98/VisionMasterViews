### Task: Cấu hình gateway SIG300
- Trạng thái: IN_REVIEW — cấu hình và UI tab riêng đã triển khai; chờ người review/merge.
- Mục tiêu: Thêm cấu hình SIG300 trong Settings để chuẩn bị cho app dùng gateway làm nguồn dữ liệu; bổ sung khả năng liên kết mapping hiện có với field/tag SIG300 và PLC.
- Bối cảnh / lý do: SIG300 hỗ trợ REST API (HTTP/JSON) và MQTT Publish. App hiện dùng `MapPLCs` để ánh xạ dữ liệu tới PLC. Chủ dự án muốn lưu sẵn thông tin của cả hai giao thức để chọn cách sử dụng sau.
- Nhánh gốc để so sánh: ai/mac-license tại commit aa91194.
- Trong phạm vi:
  1. Tạo bảng cấu hình gateway duy nhất dùng chung cho app, lưu cấu hình REST và MQTT, migration idempotent tương thích DB cũ.
  2. Thêm phần UI trong Settings ở tab SIG300 riêng (không đặt trong General settings) và lưu/nạp cấu hình qua `SettingsEditorService`.
  3. Thêm field nguồn SIG300 vào `MapPLCs`, cho phép người dùng nhập chuỗi key/tag tự do; giữ mapping PLC hiện tại.
  4. Dùng hệ số `Multiplier` hiện có trên `MapPLCs` cho mapping SIG300 nếu semantics hiện tại dùng lại được; không tạo hệ số trùng lặp.
- Ngoài phạm vi: Kết nối/thực thi REST hoặc MQTT; subscribe/poll dữ liệu; lưu dữ liệu nhận; chuyển dữ liệu thực sang PLC; xử lý trigger, buffer/retry và kiểm thử thiết bị thật. Đây là task sau khi có thiết bị và yêu cầu vận hành.
- Tiêu chí nghiệm thu:
  - Settings lưu và nạp lại được cấu hình REST và MQTT trong tab SIG300 riêng.
  - General settings không hiển thị control của SIG300.
  - Cấu hình gateway duy nhất cho app.
  - Mỗi mapping PLC có thể lưu chuỗi key/tag SIG300 do người dùng nhập, đồng thời mapping VisionView hiện tại vẫn hoạt động.
  - Hệ số nhân hiện có dùng được cho mapping gateway mà không làm đổi nghĩa mapping cũ.
  - DB mới và DB cũ đều hoạt động; migration idempotent.
- Ràng buộc: Tuân thủ `AGENTS.md`; mọi thay đổi cấu hình qua `SettingsEditorService` (draft → validate → một transaction); SQL tham số hóa; C# 7.3/.NET Framework 4.7.2; không thêm dependency; không dùng PLC client ngoài `Mc3EClient`; không commit output build hay DB thật.
- Verify: Build theo lệnh trong `AGENTS.md`; kiểm migration DB mới/cũ, mở/đóng Settings, lưu/huỷ/nạp lại cấu hình REST/MQTT và mapping. Không kết nối thiết bị trong task này.
- Ưu tiên: Chưa chốt.

## Ghi chú giao thức / thiết kế
- Theo tài liệu SIG300, REST API dùng HTTP request/JSON; MQTT là client tích hợp trong gateway và gateway publish JSON lên broker, theo chu kỳ hoặc khi giá trị thay đổi. PC nhận MQTT bằng cách subscribe broker/topic.
- Cả REST lẫn MQTT được lưu sẵn trong cấu hình. Task này chưa chọn giao thức vận hành và chưa thực hiện kết nối.
- Tài liệu tham chiếu: SICK SIG300 Operating Instructions, document 8029286/1SL0/2025-06-30, các mục 3.3.2 và 8.3.
- Mapping key/tag là chuỗi tự do do người dùng nhập; schema chi tiết của payload sẽ được xác định trong task triển khai nhận dữ liệu.
- `MapPLCs` hiện có `Multiplier` mặc định 100. Trong implementation cần xác nhận cách áp dụng sao cho mapping VisionView cũ không đổi hành vi.

## Giả định triển khai cần giữ trong task
- REST config nên có host/base URL, endpoint/path, method, timeout và thông tin auth phù hợp.
- MQTT config nên có broker host/port, client ID, topic, QoS, keep-alive và thông tin auth/TLS cần thiết.
- Credential hiển thị dạng che trong UI nhưng được lưu dạng rõ trong SQLite theo lựa chọn của người dùng ngày 2026-12-16; review phải nêu rủi ro truy cập trực tiếp DB.
- Gateway config có trạng thái bật/tắt; không yêu cầu cấu hình nhiều gateway.

## Bàn giao implementation
- Branch: ai/sig300-gateway
- Thay đổi: bảng cấu hình app-wide cho REST/MQTT; Settings draft/validation/save một transaction; `MapPLCs.Sig300Tag` cùng migration cũ/mới; field tag trên grid mapping. Multiplier giữ nguyên theo mapping hiện hữu.
- Verify: `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /p:OutputPath=<temp> /v:m` — đạt, warning MSB3245 không resolve `System.Numerics.Vectors`; build mặc định trước đó compile nhưng copy output thất bại do EXE đang mở bởi Visual Studio/app. `git diff --check` đạt.
- Chưa kiểm: migration trên DB cũ/mới thực tế, UI thao tác save/reload, runtime gateway hoặc PLC thật.
- Commits: 0d730e2, 5624f62, 7604f24.

## Bổ sung UI — tách tab SIG300 (2026-12-18)
- Branch: `ai/sig300-settings-tab` (cùng task SIG300 gateway; không tạo task card riêng).
- Commit: `43f98d9`, `b109ff7`.
- Thay đổi: chuyển gateway title, enable và toàn bộ trường REST/MQTT khỏi General settings sang tab `SIG300`; giữ nguyên draft, dirty state, localization, password masking và Save.
- Verify: Debug build vào `%TEMP%\sig300-tab-build` đạt; warning MSB3245 về `System.Numerics.Vectors` chưa resolve. `git diff --check` đạt. Chưa mở app để kiểm UI trực quan.

## Quy tắc repo mặc định
- Theo yêu cầu người dùng ngày 2026-12-18, `AGENTS.md` quy định Codex là Developer + Reviewer mặc định cho toàn repo; Claude Code chỉ tham gia khi được yêu cầu riêng. Task card, baseline/final review, build/verify, branch riêng và không merge được ghi rõ thành quy trình chung.

## Phân tích ví dụ REST và OpenAPI (2026-12-18)
- Đã đọc `RestAPISig300/Program.cs`, `OD200_IOLink.cs`, `SIG300 OpenAPI.json` (OpenAPI 3.0.1, SICK IO-Link Master 1.0.2) và kiểm ZIP cùng chứa OpenAPI.
- Tài liệu kiến trúc: `docs/SIG300_REST_Integration_Design.md` gồm flowchart, sequence diagram, ER/table diagram, bảng cấu hình REST/mapping, JSON shape, ví dụ GET, hướng dẫn kết nối và hạn chế sample.
- Kết luận quan trọng: GET `/devices/{deviceAlias}/processdata/value?format=iodd`; cần kiểm `getData.iolink.valid`; IODD value/key phụ thuộc thiết bị; sample gửi GET body rỗng không cần thiết và phép chia integer có thể làm mất độ chính xác.
- Chưa triển khai REST client, polling hoặc ghi PLC; tài liệu ghi rõ đây là design cho task runtime sau. Chưa kết nối SIG300 thật.
