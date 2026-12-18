# AGENTS.md — Quy trình làm việc mặc định của Codex

Đây là nguồn luật duy nhất cho Codex làm việc trong repo. Codex trực tiếp đọc file này. Claude Code không thuộc quy trình mặc định; chỉ tham gia khi người dùng yêu cầu rõ ràng. Không nhân bản nội dung sang file khác.

Thứ tự ưu tiên khi mâu thuẫn: yêu cầu mới nhất của người > file này > tài liệu khác trong repo.

Tóm tắt: **Codex nhận task → tạo branch riêng → triển khai và tự review → người xác nhận và merge.**

## 1. Vai trò

| Vai trò | Agent | Được phép |
|---|---|---|
| Developer + Reviewer | Codex | Đọc/ghi source, tạo branch, commit, chạy build/verify, ghi task card và review trong `.ai/` |
| Claude Code | Claude Code | Chỉ tham gia khi người giao việc riêng hoặc yêu cầu phối hợp cụ thể |
| Chủ dự án | Người | Giao việc, chốt yêu cầu, xác nhận và merge |

Chỉ một agent được sửa source tại một thời điểm. Codex thực hiện tuần tự baseline review → triển khai → review cuối; không chạy song song các thay đổi có thể chạm cùng file. Claude Code chỉ tham gia khi người yêu cầu riêng.

## 2. Quy trình

1. **Giao việc** — người gửi task card (mẫu §6) trong chat hoặc tạo file riêng `.ai/task_<name>.md`. Mỗi task có một file card riêng; nếu yêu cầu được gửi trong chat, Codex vẫn tạo file card tương ứng.
2. **Review baseline** — Codex đọc task card, kiểm tra trạng thái repo, diff nhiễu bằng `git diff --ignore-all-space --stat`, đọc source liên quan và ghi review ban đầu vào `.ai/review.md`.
3. **Triển khai** — Codex tạo/chuyển sang branch `ai/<slug>`, sửa diff nhỏ nhất đủ đáp ứng task, tự build/verify và cập nhật `.ai/task_<name>.md` kèm branch, commit, thay đổi và kết quả verify.
4. **Review cuối** — Codex đọc lại diff sau triển khai, kiểm tra finding cũ và đường đi bị ảnh hưởng, chạy verify cần thiết, ghi `.ai/review.md` theo mẫu §7 với verdict `PASS` hoặc `CHANGES_REQUESTED`.
5. **Lặp Review → Code → Review** — nếu còn BLOCKER/MAJOR, Codex tự sửa và review lại đến PASS hoặc dừng để người quyết định sau tối đa 3 vòng.
6. **Chốt** — người xem diff và review cuối, chạy smoke test nếu cần, rồi merge. Codex không merge, không push lên nhánh bảo vệ (`main`, `dev`), không xóa branch khi chưa được yêu cầu.

Trạng thái task: `TODO → IN_PROGRESS → IN_REVIEW → CHANGES_REQUESTED → APPROVED → MERGED`.

## 3. Hợp đồng bàn giao

Codex tự cập nhật task card và review; khi bàn giao cho người phải có đủ: branch và commit hash; tóm tắt 3–6 dòng (file nào, vì sao); lệnh verify đã chạy và kết quả; điểm chưa chắc hoặc cố ý để ngoài phạm vi; task card.

Bàn giao phải có verdict rõ ràng, không chỉ nhận xét chung.

## 4. Luật review

- Chỉ review trong phạm vi task. Vấn đề ngoài phạm vi vẫn nêu nhưng đánh dấu `NGOÀI PHẠM VI` và không chặn merge.
- Mỗi finding một dòng: `[BLOCKER|MAJOR|MINOR|NIT] file:line — vấn đề — vì sao — hướng sửa`.
- BLOCKER: sai chức năng, mất dữ liệu, lỗ hổng bảo mật, crash. MAJOR: lỗi logic/kiến trúc, thiếu xử lý lỗi quan trọng, phá vỡ tương thích DB cũ. MINOR: khó bảo trì, hiệu năng nhỏ. NIT: style.
- Không đòi viết lại toàn bộ khi sửa cục bộ được. Không thêm yêu cầu mới ngoài task card.
- Phải ghi rõ "đã kiểm gì" và "chưa kiểm được gì".

Trọng tâm review của repo này: đường đi lỗi và null; `async void`; marshal về UI thread; vòng đời `DbContext`; transaction và rollback; xung đột unique index; timeout/reconnect PLC; tràn `Int16` khi scale; tương thích DB cũ; chuỗi hiển thị chưa localize.

## 5. Verify của repo này

- Build: `msbuild VisionViewers.Ver2.slnx /t:Build /p:Configuration=Debug /v:m`, chạy trong Developer Command Prompt của Visual Studio 2022 có hỗ trợ `.slnx`. Môi trường không hỗ trợ thì mở solution bằng Visual Studio và ghi rõ trong review.
- Không có test project. Verify tối thiểu: build sạch, không phát sinh warning mới, mở app, mở/đóng Settings, trigger một VisionView (nút Trigger nếu không có PLC), xem lịch sử và export Excel.
- DB schema tạo bằng SQL tay trong `Data/VisionDbContext.cs`. Cột/bảng mới phải thêm `ALTER TABLE`/`CREATE TABLE IF NOT EXISTS` idempotent và không làm hỏng DB cũ.
- Không commit `bin/`, `obj/`, `packages/`, `*.db`, log, file tạm.
- Repo đang có diff nhiễu do line-ending: kiểm tra bằng `git diff --ignore-all-space --stat` trước khi review; không commit thay đổi chỉ vì whitespace.
- Không sửa path tham chiếu `..\..\..\Solution\DLL\*.dll`; DLL VisionMaster nằm ngoài repo.

## 6. Mẫu task card

```md
### Task: <tên ngắn>
- Mục tiêu:
- Bối cảnh / lý do:
- Nhánh gốc để so sánh:
- Trong phạm vi:
- Ngoài phạm vi:
- Tiêu chí nghiệm thu:
- Ràng buộc:
- Verify:
- Ưu tiên:
```

## 7. Mẫu review

```md
# Review — <task> — vòng <n>
- Branch / commit:
- Verdict: PASS | CHANGES_REQUESTED
- Đã kiểm:
- Chưa kiểm được:

## Findings
- [BLOCKER] FormSetting.cs:123 — <vấn đề> — <vì sao> — <hướng sửa>

## Kết luận
<2–3 dòng>
```

## 8. Luật riêng của repo

- Một file `.solw` chỉ load một lần trong `VisionRuntime`; mỗi VisionView gắn đúng một Flow; giữ unique index `UX_VisionViews_ActiveFlow`.
- Mọi lượt chạy đi qua `VisionRuntime.RunGate` (tuần tự). Không thêm chạy song song nếu chưa được duyệt.
- Sửa cấu hình phải đi qua `SettingsEditorService` (draft → validate → một transaction). Không thêm CRUD rời.
- PLC dùng `Mc3EClient`. `HslPlcClient` và `PLCCommunicationService` là dead code: không dùng, không hồi sinh nếu không có task riêng.
- Kết quả lưu theo `ResultVersion`; không sửa hoặc xóa kết quả cũ.
- UI dùng `StudioTheme`; icon qua `StudioIcons` (phải có PNG resource tương ứng); chuỗi hiển thị đi qua `Localize(en, vi, ko)`.
- SQL luôn tham số hóa; không nối chuỗi.
- Thay đổi entity phải cập nhật đồng bộ mapping AutoMapper, schema DB và validation trong Settings.
- Không thêm NuGet/dependency mới nếu chưa được duyệt. Giữ C# 7.3 và .NET Framework 4.7.2, không dùng cú pháp mới hơn.
- Không refactor ngoài phạm vi, không đổi format toàn file, không nuốt exception, không tắt warning để build qua.

## 9. Dừng và hỏi người khi

- Yêu cầu mâu thuẫn hoặc thiếu tiêu chí nghiệm thu.
- Cần đổi schema, thêm dependency, đổi kiến trúc, hoặc chạm dữ liệu thật / PLC thật.
- Vòng review vượt 3 lần.
- Phát hiện vấn đề bảo mật.
- Không build được vì thiếu DLL hoặc môi trường.

## 10. Định nghĩa hoàn thành

- Build pass, không còn BLOCKER/MAJOR mở; MINOR/NIT hoặc đã xử lý hoặc được người chấp nhận.
- File `.ai/task_<name>.md` tương ứng và `.ai/review.md` khớp trạng thái cuối.
- Diff chỉ chứa thay đổi trong phạm vi.
- Người đã xem và đồng ý merge.

## 11. Bắt đầu phiên

- **Codex (mặc định)**: đọc `AGENTS.md` và task card, review baseline, tạo branch riêng, triển khai, build/verify, review cuối và cập nhật hồ sơ task. Không merge.
- **Claude Code (không mặc định)**: chỉ tham gia khi người dùng giao việc riêng hoặc yêu cầu phối hợp cụ thể.

Không muốn dùng thư mục `.ai/` thì dán task card và review vào chat; các luật còn lại giữ nguyên.
