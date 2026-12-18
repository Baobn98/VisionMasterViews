### Task: Tách tab cài đặt SIG300
- Trạng thái: IN_REVIEW
- Mục tiêu: Đưa toàn bộ phần cấu hình gateway SIG300 ra tab riêng, không hiển thị trong General settings.
- Bối cảnh / lý do: Người dùng muốn phần setting SIG300 được tách riêng khỏi setting chung.
- Nhánh gốc để so sánh: dev tại bd35f16.
- Branch triển khai: ai/sig300-settings-tab.
- Trong phạm vi: sửa UI `FormSetting` để có tab SIG300 độc lập; giữ nguyên các trường, localization, dirty state, draft/save qua `SettingsEditorService`, validation và che password; cập nhật `AGENTS.md` để Codex đảm nhận developer + reviewer theo xác nhận của người dùng.
- Ngoài phạm vi: thay đổi schema, mapping/tag, giao thức REST/MQTT, hành vi lưu/validation hoặc kết nối thiết bị.
- Tiêu chí nghiệm thu: tab riêng có nhãn localized; General settings không còn hiển thị cấu hình SIG300; edits tiếp tục tham gia chung Save/Cancel và reload; các tab khác không bị đổi hành vi.
- Ràng buộc: C# 7.3/.NET Framework 4.7.2; không thêm dependency; không merge.
- Verify: build Debug theo AGENTS.md vào output tạm nếu app đang khóa EXE; `git diff --check`; review luồng dirty/save và tab localization.
- Ưu tiên: nhỏ nhất, chỉ UI.

## Bàn giao
- Thay đổi: cập nhật `AGENTS.md` giao Codex vai developer + reviewer; chuyển gateway title, enable checkbox, REST/MQTT inputs sang tab riêng `SIG300` trong `FormSetting.cs`. General settings không còn chứa control SIG300.
- Verify: `dotnet msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /p:OutputPath=<%TEMP%\sig300-tab-build> /v:m` — build đạt; warning MSB3245 về tham chiếu `System.Numerics.Vectors` không resolve. `git diff --check` đạt sau khi bỏ dòng trắng cuối file.
- Chưa kiểm: mở app thực tế, bố cục trực quan, đổi ngôn ngữ và lưu/reload UI; không thay persistence nên kiểm logic tĩnh.
- Commit: ghi sau commit triển khai.
