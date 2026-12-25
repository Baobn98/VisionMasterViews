### Task: Nhúng VmMainViewConfigControl để chỉnh cấu hình Flow đang load
- Trạng thái: IN_REVIEW (PR được người dùng yêu cầu merge; runtime smoke test pending)
- Mục tiêu: Thêm nút sửa job cạnh Settings và hiển thị `VmMainViewConfigControl` trong VisionViewers, gắn vào Flow đang chọn để chỉnh cấu hình qua SDK.
- Bối cảnh / lý do: Người dùng chọn `VmMainViewConfigControl`; cần chỉnh job ngay trong ứng dụng thay vì mở VisionMaster desktop.
- Nhánh gốc để so sánh: `dev` (`dbbe8a5`). Nhánh làm việc: `ai/edit-loaded-visionmaster-job-pr`.
- Trong phạm vi: Nút sửa job; chọn Flow của VisionView hiện chọn (fallback Flow đầu tiên); dừng PLC polling và giải phóng VisionView renderer trước khi mở control; bind `VmMainViewConfigControl`; lưu Solution; sau khi đóng form làm mới Flow, dựng lại VisionView và kết nối PLC; cập nhật localization.
- Ngoài phạm vi: Mở VisionMaster desktop; editor đồ thị thêm/xóa/nối module; chỉnh schema/DB; thay đổi thiết bị PLC; thêm dependency.
- Tiêu chí nghiệm thu: Nút mở form chứa `VmMainViewConfigControl`; control bind được Flow đang load và cho phép chỉnh tham số; Save gọi `VmSolution.Save`; đóng form nạp lại runtime và dựng lại view; build pass.
- Ràng buộc: SDK VisionMaster hiện có, C# 7.3/.NET Framework 4.7.2; giữ reference DLL; runtime chạy tuần tự qua `RunGate`; UI localize en/vi/ko.
- Verify: `msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` — PASS, không warning. `git diff --check` — PASS. Debug build trên branch PR — PASS. Chưa thể chạy SDK load/bind/save thực tế vì VisionMaster Server component thiếu trên máy.
- Ưu tiên: Cao.

#### Ghi chú khả năng SDK
`VmMainViewConfigControl` có `BindSingleProcedure(string)` và `SetParamTabEditable(bool)`. Tài liệu XML mô tả phần này là cấu hình main view/procedure và hiển thị nút thêm/xóa/sửa ở trang tham số chạy. Tài liệu/sample không xác nhận editor đồ thị Flow (thêm/xóa/nối module); không quảng bá control này như graph editor.

#### Thay đổi
- `frmMain.cs`, `frmMain.Designer.cs`, `frmMain.Appearance.cs`: thêm nút sửa job cạnh Settings; dừng polling/PLC, dispose VisionView trước khi mở modal editor và khôi phục runtime sau đó.
- `VisionJobEditorForm.cs`: form chứa `VmMainViewConfigControl`, bind Flow, lưu Solution và xác nhận khi đóng chưa lưu.
- `Services/VisionRuntime.cs`: bổ sung làm mới danh sách Flow từ SDK session hiện tại sau khi lưu, tránh đóng rồi nạp lại SDK session.
- `VisionViewers.csproj`: include form mới.

#### Chưa xác nhận
- Harness trước đó không qua được `VmSolution.Load` do `IMVS_EC_SERVICE_LOAD_LIBRARY`; máy thiếu `VisionMasterServer.exe`/service. Vì vậy chưa xác nhận UI control, bind, save, hoặc reload trên runtime thật.
- Commit implementation: `9a3daf2` (cherry-pick `4593352` onto `dbbe8a5`).
- Bổ sung xử lý lỗi sau khi đóng form (2026-12-25): app log ghi Save Solution thành công rồi `VmSolution.Load` thất bại khi reload. Đã bỏ reload SDK session và làm mới Flow từ session còn mở.

- Khởi tạo PR từ nhánh mới dựa trên `origin/dev` hiện tại để tránh mang theo thay đổi PLC đã merge hoặc file build tạm.
