# Kế hoạch triển khai logic cho Form Settings

## Trạng thái triển khai

- Form đã đọc và lưu cấu hình SQLite thật. **Save settings** lưu các bản nháp trong một transaction; đây không còn là giao diện dữ liệu mẫu.
- Xóa solution sẽ xóa mềm cả hai loại mapping. Giữ `SolutionSettings` và `Results` của solution đã xóa để phục hồi/lưu lịch sử; các tool của solution đã xóa không hiện trên form. Không tự tăng `ResultVersion`.
- Cho phép danh sách cột rỗng và không áp đặt ràng buộc trùng tên tool/cột. **No.** vẫn phải là số nguyên dương và không trùng trong cùng tool.
- Không xóa solution có `IsLoad = true`. Lưu thiết lập không khởi động lại thiết bị hoặc thay đổi kết nối đang hoạt động. Màn hình chính đọc lại danh sách solution sau khi đóng Settings nếu đã lưu.
- **Test connection** hiện chỉ kiểm tra TCP trên cả hai tab, với thời gian chờ 3 giây. Kiểm tra giao tiếp Siemens và Controller vẫn cần xác nhận dòng PLC và giao thức Controller.
- Build Debug và kiểm thử WinForms/SQLite trên cơ sở dữ liệu tạm đã qua, bao gồm hoàn tác khi SQLite báo lỗi và kiểm tra TCP qua loopback. Chưa kiểm thử trên thiết bị thật.

## Thiết kế logic ban đầu

## 1. Nạp dữ liệu thật và quản lý bản nháp

- Thay dữ liệu mẫu bằng các bản nháp có thể chỉnh sửa. Dùng ID trong cơ sở dữ liệu để nhận diện bản ghi đã lưu và ID tạm cho bản ghi mới. Nạp các bản ghi chưa bị xóa (`IsDeleted = 0`) qua `SolutionService`, `PLCService`, `LightControllerService` và các service quản lý mapping, tool. Giữ lựa chọn của từng tab độc lập; sau khi lưu, tải lại danh sách và chọn lại ID trước đó nếu bản ghi vẫn còn.
- Dùng chung một phiên chỉnh sửa để không mất dữ liệu khi đổi tab hoặc chọn mục khác. Chỉ bật **Save settings** khi có thay đổi. Nếu đóng form khi chưa lưu, hiển thị **Save / Discard / Cancel**. Hiện lỗi kiểm tra dữ liệu cạnh ô tương ứng và giữ nguyên bản nháp nếu lưu thất bại.
- Khi chưa chọn solution, thiết bị hoặc tool, vô hiệu hóa vùng chỉnh sửa và các thao tác tương ứng. Yêu cầu xác nhận trước khi xóa bản ghi đã lưu; chỉ ghi nhận việc xóa vào cơ sở dữ liệu khi người dùng lưu.

## 2. Solution và các bảng mapping

- Kiểm tra `Name` và `Path` vì đây là các trường bắt buộc. Khi cập nhật, chỉ ghi các trường có trên form; giữ nguyên `Description`, cấu hình camera, `IsLoad` và `ResultVersion`. Cần chốt cách xử lý khi sửa hoặc xóa solution đang chạy trước khi áp dụng thay đổi lên màn hình chính.
- Nạp thiết bị chưa bị xóa vào hai combobox. **None** tương ứng với `null`. Với solution mới, chọn thiết bị đầu tiên theo thứ tự cố định nếu có; khi sửa solution đã lưu, không tự thay `null` bằng một thiết bị. Entity, cấu hình EF và SQL tạo bảng hiện tại đã cho phép cả hai khóa ngoại nhận `null`, nhưng vẫn cần kiểm tra schema của các cơ sở dữ liệu đang sử dụng.
- `MapPLCs`: thêm, sửa và xóa nhiều dòng theo `SolutionId` đang chọn. Kiểm tra **Address register** và dùng hai giá trị **Read**, **Write** của `PlcAccessTypeEnum`. Trước khi lưu, kiểm tra mỗi dòng có thuộc đúng solution không; với dòng đã lưu cần xóa, đặt `IsDeleted = 1`.
- `MapLightControllers`: mỗi solution có tối đa một dòng chưa bị xóa. Cho phép sửa `COM` và kiểm tra `Value` trong khoảng 0–255 theo service hiện tại. Với cơ sở dữ liệu đang sử dụng, kiểm tra các dòng trùng trước khi tạo chỉ mục duy nhất có điều kiện trên `SolutionId` với `IsDeleted = 0`. Không tự ý xóa các dòng trùng. Kiểm tra ràng buộc này ở tầng service nữa.
- Khi xóa solution, đặt `IsDeleted = 1` cho solution và các dòng thuộc cả hai bảng mapping, đồng thời cập nhật thời gian UTC trong cùng một transaction. Ẩn solution và các tool của nó trên form. Cần chốt riêng việc xóa mềm `SolutionSettings` hay giữ lại các bản ghi này để phục hồi. Không xóa `Results` hoặc `LogApps`.

## 3. PLC và Controller

- Chỉ sửa IP và port của thiết bị đang chọn; giữ nguyên ID và các trường khác. Kiểm tra địa chỉ IP và port trong khoảng 1–65535. **Test connection** dùng IP và port đang nhập trên form, không dùng giá trị đã lưu trước đó.
- Kiểm tra kết nối bất đồng bộ và có giới hạn thời gian chờ. Hiện **Testing…**, **Connected** hoặc thông báo lỗi nêu rõ bước người dùng có thể thực hiện. Không cho bấm thử lại khi đang kiểm tra; bỏ qua kết quả cũ nếu IP/port thay đổi, người dùng chọn thiết bị khác hoặc đóng form. Giải phóng kết nối thử sau khi kiểm tra. Không lưu cấu hình, ghi thanh ghi, thay đổi đèn hoặc thay thế kết nối đang chạy trong lúc thử.
- Với PLC, dùng lại `PLCCommunicationService` sau khi xác định dòng Siemens PLC vì constructor cần giá trị `SiemensPLCS`. Với Controller, cần xác nhận giao thức. Nếu chỉ mở được kết nối TCP, hiển thị **TCP reachable** thay vì báo đã giao tiếp thành công với Controller.

## 4. Tool Result

- Lọc `SolutionSettings` theo ID của solution đang chọn. Danh sách bên trái hiển thị cả tool đã lưu lẫn bản nháp. **Add tool** tạo và chọn ngay bản nháp mới, rồi đưa con trỏ vào **Tool name**. Vùng bên phải chỉnh sửa tool đang chọn. **Delete tool** bỏ bản nháp chưa lưu hoặc đánh dấu để đặt `IsDeleted = 1` khi lưu.
- Khi nạp dữ liệu, đọc `ColumnsJson` thành danh sách `GridColumnSetting` với hai thuộc tính `Order` và `Name`. Mỗi dòng hiển thị **No. / Column Name / Delete**. Ô **No.** chỉ nhận chữ số khi gõ hoặc dán. Trước khi lưu, kiểm tra **No.** là số nguyên dương trong phạm vi `Int32`, không trùng trong cùng tool và tên cột không được để trống. Ghi JSON theo thứ tự `Order`. Cần chốt có cho phép danh sách cột rỗng hoặc trùng tên tool/tên cột hay không. Nếu JSON hiện có không hợp lệ, báo lỗi thay vì tự ghi đè.
- Trước khi thay đổi `ResultVersion`, cần chốt cách đọc kết quả lịch sử khi cấu hình tool thay đổi. Các hàm reset kết quả hiện tại tăng phiên bản này; không gọi chúng tự động từ Settings.

## 5. Lưu và kiểm thử

- Mỗi lần bấm **Save settings**, kiểm tra toàn bộ bản nháp rồi lưu bằng một `VisionDbContext` và một transaction. Các service hiện tự mở context riêng, nên cần một lớp điều phối mới hoặc các overload nhận context dùng chung. Lưu solution trước để lấy ID thật cho các dòng mapping/tool, sau đó xử lý xóa mềm và cập nhật thời gian. Nếu bất kỳ thao tác nào thất bại, hoàn tác toàn bộ lần lưu.
- Sau khi lưu thành công, tải lại danh sách solution trên màn hình chính. Chỉ áp dụng cấu hình hoặc kết nối mới cho các thành phần đang chạy tại thời điểm tải lại hoặc khởi động lại đã thống nhất. Nếu lỗi, hiển thị thông báo tiếng Anh, ghi log chi tiết và giữ form mở để người dùng không mất các chỉnh sửa.
- Kiểm thử trên bản sao SQLite: thiết bị mặc định cho solution mới và giữ `null` cho solution đã lưu; cách ly mapping giữa các solution; thêm hoặc thay thế dòng light mapping duy nhất; xóa mềm solution và hoàn tác khi lỗi; lọc, thêm, sửa, xóa tool; đọc lại `ColumnsJson` sau khi lưu; từ chối dữ liệu không hợp lệ; xử lý kết nối bị từ chối hoặc hết thời gian chờ mà không ảnh hưởng trạng thái đang chạy.
