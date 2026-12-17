### Task: Sửa lỗi khôi phục VisionView đã ẩn
- Trạng thái: IN_REVIEW
- Mục tiêu: Khắc phục exception `Cannot access a disposed object. Object name: 'ContextMenuStrip'.` khi hiện lại VisionView.
- Bối cảnh / lý do: Menu hiện/khôi phục view tự dispose trong sự kiện đóng; xử lý click của menu có thể còn đang hoàn tất khi menu bị hủy.
- Nhánh gốc để so sánh: ai/visionview-visibility tại commit 0d325583b65023681d4a44f6e21a2f1bd80d8516.
- Trong phạm vi: Vòng đời menu khôi phục view và cập nhật hồ sơ task/review.
- Ngoài phạm vi: Thay đổi layout/logic ẩn-hiện, xử lý runtime/PLC, lưu trạng thái ẩn qua lần khởi động.
- Tiêu chí nghiệm thu: Khôi phục từng view và hiện tất cả không phát sinh exception; mở menu nhiều lần vẫn hoạt động; không làm thay đổi hoạt động trigger.
- Ràng buộc: Giữ C# 7.3/.NET Framework 4.7.2; không thêm dependency; giữ diff nhỏ.
- Verify: `git diff --check`; build Debug theo khả năng môi trường; rà soát luồng đóng menu và khôi phục.
- Ưu tiên: Cao.

## Bàn giao implementation
- Branch: ai/visionview-visibility.
- Commit: 66b4f8620f43bd48a82bab7ce2fd67199df97828.
- Thay đổi: `frmMain.cs` không còn dispose `ContextMenuStrip` trong `Closed`; menu được giữ ở cấp form và dọn khi mở menu mới hoặc đóng form.
- Verify: `git diff --check` đạt; `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /p:OutputPath=C:\Users\USER\AppData\Local\Temp\VisionViewVisibilityFixBuild\ /v:m` đạt. Warning MSB3245 về `System.Numerics.Vectors` vẫn xuất hiện như lần verify trước.
- Chưa kiểm: smoke test UI trực tiếp và xác nhận stack trace runtime trên máy người dùng.


