### Task: Copy License button in GetLicense
- Mục tiêu: Thêm nút Copy License để sao chép key đang hiển thị.
- Bối cảnh / lý do: Người dùng muốn chủ động sao chép license từ GetLicense sau khi tạo key.
- Nhánh gốc để so sánh: HEAD hiện tại trên `ai/mac-license`.
- Trong phạm vi: `GetLicense/MainForm.cs` và task/review note tương ứng.
- Ngoài phạm vi: Thay đổi thuật toán key, định dạng key, hoặc các project khác.
- Tiêu chí nghiệm thu: Nút copy sao chép đúng key đang hiển thị; bị vô hiệu hóa khi chưa có key hoặc sau khi lỗi tạo key; lỗi clipboard được báo trong status.
- Ràng buộc: Giữ C# 7.3/.NET Framework 4.7.2; không thêm dependency; không chạm user changes trong `AGENTS.md` và `VisionViewers.csproj`.
- Verify: Build solution Debug; kiểm diff và `git diff --check`.
- Ưu tiên: Đã xác nhận; triển khai.

## Kết quả
- Trạng thái: IN_REVIEW; review cuối PASS.
- Branch: ai/mac-license; baseline 13a0ae6; commit triển khai: `1d8a0b4` (`Add Copy License button to GetLicense`).
- Thay đổi: GetLicense/MainForm.cs thêm Copy License và trạng thái key dùng để copy; .ai/review.md ghi baseline và review cuối.
- Verify: `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` đạt không warning; `git diff --check` đạt.
- Chưa kiểm: bấm nút và clipboard trên UI thực tế.
