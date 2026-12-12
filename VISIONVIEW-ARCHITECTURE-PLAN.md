# Kế hoạch kiến trúc: Solution chung và VisionView theo Flow

## Mục tiêu và phạm vi

Tạo project mới bằng cách copy toàn bộ project hiện tại, nhưng khởi tạo database riêng và trống theo schema mới. Không migrate dữ liệu cũ, không thay đổi project/database gốc.

Ứng dụng chỉ nạp một file VisionMaster `.solw` chung. Mỗi bản ghi `VisionView` gắn với một Flow trong Solution chung đó. Mỗi Flow chỉ được một VisionView chưa xóa mềm sử dụng; Settings phải chặn lưu khi bị trùng.

Tài liệu này là plan, chưa phải xác nhận API SDK đã hỗ trợ mọi hành vi nêu dưới đây. Cần kiểm chứng các rủi ro kỹ thuật ở mục cuối trước hoặc trong quá trình triển khai.

## 1. Database và domain model

### AppSettings

Thêm bảng `AppSettings`, chỉ có một bản ghi cấu hình toàn ứng dụng:

- `SolutionPath`: đường dẫn file `.solw` dùng chung; mặc định trống.
- `IsHiddenRightPanel`: mặc định `false` (panel kết quả bên phải hiện).
- `IsHiddenFooter`: mặc định `false` (footer/DataGridView hiện).

Thao tác ẩn/hiện panel hoặc footer phải lưu ngay vào bản ghi này.

### VisionViews

Đổi bảng `Solutions` thành `VisionViews`; đổi entity/model/service và tên liên quan tương ứng. Trường `Path` được thay bằng `Flow` kiểu string. Giữ nguyên các cấu hình hiện có như `Name`, `Description`, `PLCId`, `LightControllerId`, `CameraIP`, `CameraPort`, `IsLoad`, `ResultVersion` và các trường thời gian/xóa mềm. Camera IP/port hiện chỉ được giữ làm cấu hình/thông tin; không đổi nguồn camera khi Trigger vì nguồn được khai báo trong `.solw`.

Thêm trường lưu định danh tool đang chọn gần nhất để khôi phục mỗi VisionView. Nên lưu đường dẫn/định danh phân cấp ổn định trong Flow, không chỉ tên hiển thị, nhằm phân biệt tool trùng tên.

### Đổi tên quan hệ và bảng liên quan

Đổi toàn bộ khái niệm khóa liên kết `SolutionId` sang `VisionViewId`, bao gồm entity, model, service, cấu hình ORM, SQL tạo bảng, bảng mapping PLC/đèn, tool result và Results. Kết quả luôn thuộc về `VisionViewId`, không thuộc FlowName.

Giữ nguyên nội dung cấu hình PLC, LightController, mapping và Tool Result hiện có về mặt nghiệp vụ. Mỗi VisionView có tối đa một cấu hình Tool Result đang hoạt động, liên kết qua `VisionViewId`. ComboBox Tool Result chọn một tool thuộc Flow của view; danh sách cột xác định dữ liệu cần đọc, lưu và hiển thị. Không tự đổi Tool Result khi tool cũ không còn hợp lệ.

VisionView bị xóa mềm sẽ bị ẩn khỏi giao diện và không thể Trigger, nhưng cấu hình và lịch sử kết quả được giữ. Flow được giải phóng để gán cho view khác. Đảm bảo tính duy nhất của Flow giữa các bản ghi chưa xóa mềm ở service và, nếu phù hợp với SQLite/schema, bằng unique index có điều kiện.

## 2. Vòng đời Solution chung

- Khi khởi động, đọc AppSettings và nạp SolutionPath đúng một lần qua VisionMaster SDK.
- `VisionView` không tự gọi `VmSolution.Load`; chúng nhận Solution/context dùng chung và tìm Flow theo `Flow` đã cấu hình.
- Nếu chưa cấu hình đường dẫn hoặc Solution không nạp được, ứng dụng vẫn mở. Các view báo trạng thái lỗi tương ứng, không cho Trigger; Settings và các chức năng không phụ thuộc VisionMaster vẫn sử dụng được.
- Nếu Solution nạp được nhưng một Flow không tồn tại, chỉ VisionView đó báo lỗi và bị khóa Trigger. Các view có Flow hợp lệ vẫn hoạt động.
- Khi người dùng thay SolutionPath trong Settings, kiểm tra trước khi lưu: phần mở rộng `.solw`, file tồn tại và có thể đọc được. Cảnh báo trước khi lưu rằng thay đổi bắt buộc khởi động lại để áp dụng. Sau khi lưu đường dẫn hợp lệ, hỏi xác nhận khởi động lại. Nếu đồng ý, đóng/mở lại tiến trình để nạp file mới; nếu không đồng ý, đường dẫn vẫn được lưu nhưng phiên hiện tại tiếp tục dùng Solution cũ cho đến lần khởi động tiếp theo. Không hot-reload Solution.

## 3. Settings và màn hình chính

### Cấu hình chung

Settings có vùng riêng chọn SolutionPath chung. Không để từng VisionView lưu đường dẫn `.solw`.

### Thêm/sửa VisionView

- Đổi textbox Path thành ComboBox Flow.
- Nạp danh sách Flow từ Solution chung đang hoạt động; không cho nhập tên thủ công.
- Nếu Solution chưa nạp được, không thể tạo/chọn Flow; vẫn cho mở Settings và chỉnh các cấu hình độc lập.
- Chặn lưu Flow đã thuộc về VisionView khác chưa xóa mềm, đồng thời báo rõ tên view đang sử dụng. Khi sửa view, Flow hiện tại của chính view đó vẫn hợp lệ.
- Khi đổi Flow, đặt tool hiển thị gần nhất về tool đầu tiên của Flow mới và lưu lựa chọn.

### VisionView runtime

- Flow là cố định theo cấu hình Settings; không có Flow selector trên màn hình chính.
- Có ComboBox Tool riêng để chọn nội dung `vmRenderControl` hiển thị.
- Liệt kê cả tool nhóm và tool con, tên theo phân cấp để nhận diện; phân biệt rõ loại nhóm và tool thực thi.
- Lưu tool được chọn gần nhất riêng cho từng view. Khi mở lại, khôi phục nếu còn tồn tại; nếu không còn thì chọn tool đầu tiên và cập nhật database. Nếu Flow không có tool, để trống.
- Thay đổi tool hiển thị không làm thay đổi Tool Result hoặc footer.

## 4. Trigger, kết quả, và hiển thị

- Trigger trên VisionView nào thì chạy Flow gắn với view đó đúng một lần.
- Nguồn ảnh/camera vẫn theo cấu hình bên trong `.solw`; không áp dụng CameraIP/CameraPort của view trong giai đoạn này.
- Khi chạy xong, đọc dữ liệu từ Tool Result đã cấu hình riêng cho VisionView đó cùng danh sách cột tương ứng. Lưu và truy vấn kết quả bằng `VisionViewId`.
- Footer/DataGridView và panel kết quả hiển thị kết quả theo Tool Result của view; không bị ảnh hưởng bởi tool đang chọn để xem trên renderer.
- Nếu Tool Result hoặc tool/cột cấu hình không còn hợp lệ, vẫn cho Trigger và hiển thị ảnh. Hiển thị cảnh báo trên view, giữ lịch sử cũ và không ghi kết quả mới cho tới khi cấu hình được sửa.
- Panel kết quả bên phải và footer/DataGridView hiển thị mặc định. Các thao tác ẩn/hiện lưu ngay vào AppSettings và được khôi phục khi khởi động lại.

## 5. Điều phối chạy

Các Flow thường khác nhau giữa các VisionView. Ưu tiên chạy song song chỉ khi xác minh được SDK VisionMaster 4.4 và phần cứng/thiết bị dùng chung không xung đột. Nếu không chứng minh được an toàn, dùng một hàng đợi tuần tự toàn cục: lượt sau bắt đầu khi lượt trước hoàn tất. Mỗi callback/kết quả phải gắn đúng VisionViewId, Flow/process ID và run instance để không ghi nhầm view.

## 6. Trình tự triển khai đề xuất

1. Tạo bản copy project độc lập; cập nhật solution/project identity, đường dẫn output và cấu hình database để chắc chắn không mở hoặc ghi database cũ.
2. Thiết kế schema mới, tạo AppSettings và VisionViews; đổi toàn bộ tên Entity/Model/Service/foreign key sang VisionView, khởi tạo database trống.
3. Tạo service quản lý Solution chung, nạp một lần khi app khởi động và phân phối trạng thái/Flow cho các view.
4. Cập nhật Settings: SolutionPath chung, xác thực file, cảnh báo + xác nhận restart; lưu trạng thái panel/footer ngay.
5. Cập nhật form thêm/sửa VisionView: Flow ComboBox, Tool Result selector/cột, kiểm tra Flow trùng và chọn tool đầu tiên khi đổi Flow.
6. Cập nhật runtime VisionView: gắn đúng Flow, tool phân cấp, khôi phục tool gần nhất, trạng thái lỗi riêng từng view.
7. Cập nhật Trigger, điều phối, đọc Tool Result và lưu/truy vấn theo VisionViewId.
8. Kiểm thử database mới/trống, restart flow, file thiếu/hỏng, Flow không tồn tại, Flow trùng, tool đổi/mất, Tool Result lỗi, xóa mềm, lưu lịch sử riêng, và trạng thái panel/footer.

## 7. Kiểm chứng kỹ thuật bắt buộc

- SDK 4.4 có cách liệt kê mọi module đệ quy, nhận diện group/tool, định danh ổn định và gán module đó vào `vmRenderControl` hay không.
- Nhiều Flow độc lập trong cùng `VmSolution.Instance` có chạy đồng thời an toàn không; callback có thể phân biệt process/run chính xác ra sao. Nếu chưa rõ, mặc định hàng đợi tuần tự.
- Cách xác định file `.solw` “đọc được/hợp lệ” mà không gây side effect hoặc nạp thử làm thay đổi Solution đang chạy. Chỉ `File.Exists`/quyền đọc không chứng minh file hợp lệ; cần quyết định kiểm tra cấu trúc hay chỉ kiểm tra khả năng đọc trước khi lưu.
- Cách restart an toàn trên app hiện tại: đóng database, dừng thiết bị/thread/event handler đúng thứ tự và khởi chạy lại đúng executable/arguments.
- Database provider/schema có hỗ trợ unique filtered index và cách khởi tạo database sạch đúng cấu hình build.
