### Task: Checkbox reset thanh ghi trigger
- Mục tiêu: Thêm checkbox Reset thanh ghi cạnh địa chỉ PLC trigger. Bật tương ứng AccessType=ReadWrite, tắt tương ứng AccessType=Read.
- Bối cảnh / lý do: Người dùng muốn chọn việc app reset thanh ghi trigger sau khi chạy VisionView.
- Nhánh gốc để so sánh: dev / 2f0389df84241ea52c56f3453f9cd77396c5ac00.
- Trong phạm vi: UI Settings/localization; draft/load/save trigger qua SettingsEditorService; model runtime/mapping; bảo toàn AccessType qua khởi tạo DB; tương thích đường MapPLCService; chỉ reset khi trigger cho phép ghi.
- Ngoài phạm vi: đổi protocol PLC, dữ liệu sản xuất, dependency, cấu trúc bảng/cột mới, các finding backlog khác.
- Tiêu chí nghiệm thu:
  - Checkbox theo từng VisionView, đồng bộ khi chuyển selection; Save/Cancel/dirty tracking theo session hiện có.
  - Checked lưu ReadWrite (3); unchecked lưu Read (1); reload Settings/runtime và khởi tạo DB giữ giá trị đã lưu.
  - Read vẫn đọc trigger và chạy một lượt khi ON, giữ latch đến khi PLC hạ trigger; không gọi ResetTrigger.
  - ReadWrite giữ hành vi reset sau lượt chạy; cấu hình mới mặc định checked để giữ hành vi hiện tại.
  - Chuỗi mới có en/vi/ko; giữ StudioTheme, C# 7.3 và .NET Framework 4.7.2.
- Ràng buộc: transaction Settings hiện có, không chạy PLC thật, không tác động DB thật; giữ unique index và RunGate.
- Verify: baseline/final diff; build Debug; kiểm tự động trên DB tạm và fake PLC nếu khả thi; kiểm UI isolated; ghi rõ phần chưa chạy được.
- Ưu tiên: Cao.
- Branch: ai/trigger-reset-checkbox.
- Trạng thái: MERGED.

## Bàn giao ngày 2026-12-16
- Commit source: f9d47bb260319b41fd48eb5df15bf4c9357a1462.
- Review cuối: PASS, vòng 1 trong `.ai/review.md`.
- Thay đổi: FormSetting.cs và Designer thêm checkbox, localization en/vi/ko, binding theo selection và dirty tracking; SettingsEditorService load/save ResetTrigger qua AccessType trong transaction; VisionViewModel và VisionViewService truyền quyền tới runtime; VisionView.PollPlcTriggerAsync chỉ reset với ReadWrite; VisionDbContext giữ Read qua restart và chuẩn hóa legacy; MapPLCService giữ lựa chọn Read.
- Mặc định đã chọn: VisionView mới bật reset để giữ hành vi cũ.
- Build: MSBuild 18 /t:Rebuild /p:Configuration=Debug /p:OutputPath=<thư mục verify tạm> /v:m /nologo trên VisionViewers.Ver2.slnx đạt, output không có warning/error. Build vào bin/Debug gặp MSB3026/MSB3027/MSB3021 do Visual Studio và app đang khóa exe.
- Verify: Verify.exe được biên dịch C# 7.3 ngoài repo, dùng bản build thật và DB mới trong thư mục tạm. Đạt 20 assertions về load/save Read và ReadWrite, init DB hai lần giữ Read, mapping runtime, mặc định draft, MapPLCService, chuẩn hóa legacy Write, binding checkbox/dirty/chuyển selection, Save draft và bỏ edit khi Dispose.
- Kiểm poll: dùng nguyên phương thức PollPlcTriggerAsync trích từ source với fake PLC và RunOneAsync stub. Read chạy một lượt mỗi cạnh lên, không reset; ReadWrite gọi reset sau lượt chạy.
- Đã kiểm tĩnh: diff 8 file, transaction/validation, AutoMapper, latch, localization và git diff --check.
- Chưa kiểm được: chạy VisionMaster SDK thực tế, PLC thật, smoke test toàn app/trigger tay/lịch sử/export Excel, quan sát bố cục trên màn hình. UI verify khởi tạo FormSetting và chạy OnLoad, thao tác control bằng code trên DB tạm.
- Thư mục verify: C:/Users/USER/AppData/Local/Temp/VisionTriggerReset-940a71e926e546e1b20c9440c85d95ec. Chỉ dùng DB tạm trong thư mục này.
- AGENTS.md có diff từ trước task, được giữ riêng khỏi commit task.
## Bổ sung màu chữ ngày 2026-12-16
- Yêu cầu: chữ checkbox reset trigger màu trắng, dễ đọc trên nền tối.
- Branch / commit source: ai/trigger-reset-checkbox / af79c49b5e1e5e9e55650058fb9293c4d6d93da7.
- Thay đổi: FormSetting.Designer.cs dùng WhiteSmoke đồng bộ các nhãn lân cận, FlatStyle.Flat và UseVisualStyleBackColor=false để giữ màu chữ khi render.
- Verify: build Debug output tạm đạt, không warning/error; harness 21 kiểm tra đạt, gồm ForeColor/FlatStyle sau OnLoad và áp dụng theme; render DrawToBitmap và xem ảnh checkbox-white.png xác nhận chữ trắng rõ trên nền tối; git diff --check đạt.
- Review cuối: PASS. Trạng thái IN_REVIEW.
- Chưa kiểm: quan sát trong cửa sổ ứng dụng đang chạy của người dùng. Kiểm UI bằng assembly mới trên DB tạm.
## Sửa màu disabled ngày 2026-12-16
- Branch / commit source: ai/trigger-reset-checkbox / 8c4bf0c72f8d92019fe7a88584210f5a3551b51d.
- Nguyên nhân đã tái hiện: Flat CheckBox disabled tự vẽ chữ đen dù ForeColor=WhiteSmoke. Lần kiểm trước mới chụp ảnh enabled.
- Thay đổi: FormSetting.Designer.cs khôi phục Standard renderer; FormSetting.Appearance.cs đăng ký Paint handler để vẽ lại chữ disabled bằng ForeColor/BackColor. Giữ khóa chỉnh sửa theo selection.
- Verify: build Debug output tạm đạt không warning/error, harness bật Windows visual styles đạt 23 kiểm tra gồm pixel chữ trắng disabled checked/unchecked, đã xem ảnh disabled unchecked; git diff --check đạt. Review PASS, trạng thái IN_REVIEW.
- Chưa kiểm: cửa sổ app người dùng đang chạy, PLC/SDK thật. Dùng DB tạm và assembly mới để kiểm UI.
## Merge ngày 2026-12-16
- Người dùng yêu cầu tạo pull request và merge trong chat, cho phép thực hiện merge cho task này.
- Pull request #5: https://github.com/Baobn98/VisionMasterViews/pull/5.
- Base dev, head ai/trigger-reset-checkbox tại d7a09b03d0cb8c756bf606287afc3d4ca5cdb590.
- GitHub xác nhận merged=true, state=closed, merge commit 8262f907a652522eaa1b0fe31222fa5432cc432c.
- Kiểm trước merge: mergeable=true, mergeable_state=clean; không có check run hoặc commit status CI trên head. Kết quả build và 23 verify đã ghi ở trên.
- Trạng thái cuối MERGED, review PASS. Đồng bộ dev local bằng fast-forward từ origin/dev.