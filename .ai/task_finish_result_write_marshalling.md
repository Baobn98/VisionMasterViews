### Task: Hoàn tất marshal khi ghi kết quả PLC
- Mục tiêu: Hoàn tất phần còn thiếu từ `d7cb09f`/`83cba88` trên `dev`.
- Nhánh: `ai/finish-result-write-marshalling`, baseline `dbbe8a5`.
- Trong phạm vi: Luôn dùng `BeginInvoke` để gọi handler UI; giữ lỗi hiện có khi không có handle và giữ payload OK/NG.
- Ngoài phạm vi: Chỉnh giao thức PLC, test thiết bị thật, Edit job.
- Nghiệm thu: Debug build và diff check PASS; callback không đi thẳng vào handler ở worker thread.
- Ưu tiên: An toàn luồng UI.
- Verify: `msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m` và `git diff --check` PASS; harness WinForms STA PASS. Không chạy PLC thật.
- Trạng thái: APPROVED cho phạm vi marshal (review PASS; người dùng yêu cầu merge vào `dev`).
