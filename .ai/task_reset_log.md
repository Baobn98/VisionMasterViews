### Task: Thêm chức năng reset log theo VisionView và reset all
- Trạng thái: **IN_PROGRESS**
- Mục tiêu: Thêm nút `Reset log` cho từng VisionView và nút `Reset all` cho toàn bộ VisionView. Khi reset, số đếm Total/OK/NG của phạm vi tương ứng trở về 0; DataGrid lịch sử ở footer của view đang chọn phải tải lại theo dữ liệu của phiên log mới.
- Bối cảnh / lý do: Màn hình Station results hiện hiển thị số liệu theo từng VisionView và `resultsGrid` hiển thị lịch sử của view đang chọn. Repo đã có cơ chế `ResultVersion`, `ResultService.ResetData(int)` và `ResultService.ResetAllData()` để bắt đầu phiên log mới mà không xóa các bản ghi cũ.
- Nhánh gốc để so sánh: `main`
- Trong phạm vi:
  - UI Station results: nút reset cho từng card và nút reset all ở khu vực tiêu đề/toolbar phù hợp với StudioTheme.
  - Localize toàn bộ chuỗi UI mới bằng `Localize(en, vi, ko)`.
  - Gọi reset qua `ResultService.ResetData`/`ResetAllData`, giữ dữ liệu lịch sử cũ và chỉ hiển thị `ResultVersion` hiện hành.
  - Đồng bộ lại card số liệu sau reset; verdict của view không còn kết quả phải về trạng thái chưa có kết quả.
  - Làm mới `resultsGrid` theo view đang chọn sau reset; nếu bộ lọc ngày/latest đang bật thì giữ nguyên bộ lọc hiện tại.
  - Xử lý lỗi, trạng thái button và trường hợp view đã bị xóa/không còn tồn tại.
  - Đảm bảo reset không chạy xen kẽ với lượt Vision đang ghi kết quả: thiết kế cần dùng cùng cơ chế tuần tự `VisionRuntime.RunGate` hoặc một API reset được đồng bộ tương đương trước khi đổi `ResultVersion`.
- Ngoài phạm vi:
  - Không xóa vật lý các bản ghi trong bảng `Results`.
  - Không đổi schema DB, không thêm dependency, không đổi luồng PLC/trigger, không refactor ngoài luồng refresh/reset.
  - Không thay đổi cách export Excel ngoài việc export sau reset chỉ lấy phiên log hiện hành theo hành vi `ResultService`.
- Tiêu chí nghiệm thu:
  - Mỗi card VisionView có nút reset log và nút reset all có thể nhận diện rõ; giao diện giữ đúng StudioTheme và hỗ trợ các ngôn ngữ en/vi/ko.
  - Reset một view làm Total, OK, NG của đúng view về `0`; các view khác không thay đổi.
  - Reset all làm Total, OK, NG của mọi view về `0`.
  - Verdict/latest result của view vừa reset hiển thị trạng thái chưa có dữ liệu, không giữ lại kết quả cũ.
  - `resultsGrid` của view đang chọn được xóa/tải lại ngay sau reset; không còn dòng thuộc phiên log cũ trong chế độ current/latest mặc định.
  - Bản ghi cũ vẫn tồn tại trong DB và có thể truy vấn theo version cũ nếu API nội bộ hỗ trợ; lượt chạy mới được lưu vào version mới.
  - Khi reset lúc đang có lượt chạy hoặc nhiều thao tác reset liên tiếp, không xảy ra mất lượt, ghi nhầm version, deadlock hoặc UI hiển thị sai số liệu.
  - Lỗi DB/reset được log qua cơ chế hiện có và báo cho người dùng; không nuốt exception.
- Ràng buộc:
  - Giữ C# 7.3 và .NET Framework 4.7.2; không thêm NuGet/dependency.
  - Giữ `VisionRuntime.RunGate` tuần tự và không chạy song song các lượt Vision.
  - Không sửa các thay đổi chưa liên quan đang có trong working tree; không commit `bin/`, `obj/`, DB hoặc file tạm.
  - Không đổi path DLL VisionMaster ngoài repo.
- Verify:
  - `msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` trong Developer Command Prompt VS2022; ghi rõ nếu môi trường không hỗ trợ `.slnx`.
  - Smoke test: mở app, tạo/chọn ít nhất hai VisionView, trigger tạo dữ liệu, kiểm tra reset một view, reset all, đổi view, đổi bộ lọc history và mở/đóng Settings.
  - Kiểm tra reset khi đang có lượt chạy và kiểm tra dữ liệu cũ không bị xóa vật lý.
  - Kiểm tra `git diff --ignore-all-space --stat` và không phát sinh warning mới.
- Ưu tiên: Cao

## Kế hoạch triển khai đề xuất

1. Xác định điểm dựng card trong `frmMain.RebuildVerdictCards`/`CreateVerdictCard`, vị trí phù hợp cho `Reset all`, và luồng refresh hiện tại (`RefreshResults` → `RefreshHistory` + dựng lại card).
2. Bổ sung event reset với một đường xử lý chung: xác nhận thao tác nếu cần, khóa các nút reset trong lúc chạy, gọi service, sau đó gọi `RefreshResults`; nếu reset riêng không phải view đang chọn thì vẫn cập nhật card của view đó.
3. Rà soát `ResultService.ResetData`/`ResetAllData` và bổ sung đồng bộ với `VisionRuntime.RunGate` để không có race giữa đổi `ResultVersion` và `ResultService.Add`.
4. Kiểm tra `GetCurrentVersion`, `GetLatest`, `GetByDate` và `RefreshHistory` để bảo đảm DataGrid chỉ lấy version mới sau reset và giữ nguyên bộ lọc hiện tại.
5. Thêm localization, xử lý lỗi UI theo pattern hiện có (`ReportActionFailure`/`VisionRuntime.Log`), rồi build và smoke test theo mục Verify.

## Ghi chú thiết kế

- Nên tăng `ResultVersion` trong transaction như cơ chế hiện tại; không `DELETE` bảng `Results`.
- Nút reset của từng card nên mang `VisionViewModel.Id` qua closure hoặc một control metadata rõ ràng, tránh phụ thuộc vào item đang chọn trong ComboBox.
- Nút `Reset all` nên chỉ đổi version các view chưa bị xóa và cập nhật toàn bộ card trong một lần refresh.
- Nếu không thể dùng trực tiếp `RunGate` vì API hiện tại chưa có callback reset, cần mở rộng service/runtime tối thiểu để reset và ghi kết quả dùng chung một lock; không tạo một lock riêng chỉ ở UI.



## Tiến độ triển khai

- Branch: `ai/reset-log` (tách từ `main`).
- Đã sửa `frmMain.cs`: thêm nút reset từng card và reset all, hộp xác nhận, localize en/vi/ko, cập nhật counts/verdict/history grid sau reset, báo lỗi qua log và MessageBox.
- Đã sửa `Services/VisionRuntime.cs`: thêm API reset bất đồng bộ dùng chung `RunGate` với lượt chạy Vision; `PendingRuns` bao gồm cả reset để chặn đóng app/mở Settings trong lúc thao tác. `ResultService` giữ nguyên hành vi tăng `ResultVersion`, không xóa kết quả cũ.
- `git diff --check`: đạt. `git diff --ignore-all-space --stat`: 2 source files, 168 additions / 9 deletions (task card chưa tính).
- Build đã thử bằng `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m`; restore các NuGet đã khai báo từ cache local nhưng build vẫn dừng do thiếu DLL VisionMaster ở đường dẫn ngoài repo (`VM.Core`, `VM.Controls`, các `VMControls.*`). Không thể xác nhận build sạch hoặc chạy smoke test trong môi trường hiện tại.
- Trạng thái vẫn **IN_PROGRESS** cho tới khi build/smoke test được trong môi trường có DLL VisionMaster. Chưa commit.
