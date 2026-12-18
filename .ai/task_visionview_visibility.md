### Task: Ẩn hiện từng VisionView
- Trạng thái: IN_REVIEW
- Mục tiêu: Thêm nút để ẩn hoặc hiện riêng từng VisionView trên lưới camera.
- Bối cảnh / lý do: Khi cần tập trung theo dõi, người dùng muốn tạm bỏ một số view khỏi lưới mà không xoá cấu hình hay dừng luồng xử lý.
- Nhánh gốc để so sánh: ai/sig300-gateway tại commit 3edb9562fe733b7d511b9861fe8df04b3519dbc8.
- Trong phạm vi: Nút ẩn/hiện trên mỗi thẻ VisionView; cập nhật lưới; menu khôi phục từng view hoặc hiện tất cả; đồng bộ trạng thái khi reload và focus; chuỗi UI qua Localize(en, vi, ko), icon qua StudioIcons với PNG resource tương ứng.
- Ngoài phạm vi: Lưu trạng thái ẩn qua lần khởi động, sửa DB/settings, tắt trigger PLC, thay đổi VisionRuntime.
- Tiêu chí nghiệm thu: Có thể ẩn từng thẻ, hiện lại view đã ẩn, lưới tự sắp lại; ẩn không xóa cấu hình và không ngăn runtime/PLC trigger; thao tác không làm hỏng chế độ focus.
- Ràng buộc: Tuân thủ AGENTS.md; C# 7.3/.NET Framework 4.7.2; không thêm dependency; giữ nguyên thay đổi có sẵn ngoài task.
- Verify: Build Debug theo AGENTS.md hoặc build tương đương trong môi trường khả dụng; kiểm tra diff và luồng layout/focus/reload tĩnh.
- Ưu tiên: Chưa chốt.

## Bàn giao implementation
- Branch: ai/visionview-visibility.
- Commit code: a9758bede80fe393ecd6f3291dc421f5361f40ca.
- Thay đổi: `UserControlls/VisionView.cs` thêm nút ẩn trên từng thẻ và sự kiện; `frmMain.cs` quản lý ID bị ẩn chỉ trong phiên hiện tại, khôi phục riêng/tất cả bằng menu lưới, cập nhật focus/layout, dọn ID khi reload; `frmMain.Appearance.cs` thêm nút truy cập menu.
- Verify: `git diff --check HEAD^ HEAD` đạt; kiểm tra tĩnh 10 điều kiện cho ẩn/khôi phục, focus, reload, polling PLC, dispose, localization, icon PNG và C# 7.3 đạt. Build `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /p:OutputPath=C:\Users\USER\AppData\Local\Temp\VisionViewVisibilityBuild\ /v:m` đạt khi chạy source task trong đường dẫn repo gốc để dùng các package/DLL tham chiếu ở vị trí hiện có; output ghi vào thư mục tạm. Một warning MSB3245: không resolve `System.Numerics.Vectors`.
- Chưa kiểm: smoke test giao diện trực tiếp và xác nhận warning MSB3245 có sẵn từ baseline hay không. Không kết nối PLC thật.
- Điểm cố ý ngoài phạm vi: trạng thái ẩn mất khi khởi động lại; các view vẫn tiếp tục được PLC poll.
