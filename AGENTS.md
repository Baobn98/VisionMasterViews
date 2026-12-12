# AGENTS.md — Quy trình phối hợp Claude Code × Codex

Một nguồn luật duy nhất cho mọi AI agent làm việc trong repo này. Codex đọc trực tiếp file này; Claude Code đọc qua `CLAUDE.md` (chỉ chứa dòng import `@AGENTS.md`). Không nhân bản nội dung sang file khác.

Thứ tự ưu tiên khi mâu thuẫn: yêu cầu mới nhất của người > file này > tài liệu khác trong repo.

Tóm tắt: **Claude viết code trên branch riêng → Codex review độc lập → lặp Review/Fix đến khi PASS → người xác nhận và merge.**

## 1. Vai trò

| Vai trò | Agent | Được phép |
|---|---|---|
| Developer | Claude Code | Đọc/ghi source, tạo branch, commit, chạy build |
| Reviewer | Codex | Đọc source và diff; ghi `.ai/review.md`; không sửa code, không commit code |
| Chủ dự án | Người | Giao việc, chốt yêu cầu, xác nhận và merge |

Chỉ một agent được sửa source tại một thời điểm. Codex review xong mới trả lại Claude; không chạy song song hai agent cùng sửa file. Có thể đổi vai nếu task card ghi rõ, nhưng vẫn giữ nguyên tắc một người viết.

## 2. Quy trình

1. **Giao việc** — người gửi task card (mẫu §6) trong chat hoặc ghi vào `.ai/task.md`.
2. **Nhận việc** — Claude đọc source liên quan, tóm tắt phạm vi 3–5 dòng, liệt kê file dự kiến sửa, tạo branch `ai/<slug>`. Task mơ hồ thì hỏi, không tự suy diễn.
3. **Triển khai** — Claude làm diff nhỏ nhất đủ đáp ứng tiêu chí, tự build, tự kiểm, commit, cập nhật `.ai/task.md` sang `IN_REVIEW` kèm commit hash và ghi chú.
4. **Review** — Codex chỉ đọc diff của branch so với nhánh gốc ghi trong task card (mặc định `main`), ghi `.ai/review.md` theo mẫu §7, kết luận `PASS` hoặc `CHANGES_REQUESTED`.
5. **Vòng lặp Review → Fix → Review** — Claude xử lý từng finding, trả lời `Fixed` hoặc `Won't fix` kèm lý do, commit fixup; Codex review lại phần mới và các finding còn mở. Tối đa 3 vòng, quá thì chuyển người quyết.
6. **Chốt** — người xem diff và review cuối, chạy smoke test nếu cần, rồi merge. Claude và Codex không merge, không push lên nhánh bảo vệ (`main`, `dev`), không xóa branch khi chưa được yêu cầu.

Trạng thái task: `TODO → IN_PROGRESS → IN_REVIEW → CHANGES_REQUESTED → APPROVED → MERGED`.

## 3. Hợp đồng bàn giao

Claude bàn giao cho Codex phải có đủ: branch và commit hash; tóm tắt 3–6 dòng (file nào, vì sao); lệnh verify đã chạy và kết quả; điểm chưa chắc hoặc cố ý để ngoài phạm vi; task card.

Codex bàn giao lại phải có verdict rõ ràng, không chỉ nhận xét chung.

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
- `.ai/task.md` và `.ai/review.md` khớp trạng thái cuối.
- Diff chỉ chứa thay đổi trong phạm vi.
- Người đã xem và đồng ý merge.

## 11. Bắt đầu phiên

- **Claude Code**: đọc `AGENTS.md` (qua `CLAUDE.md`), nhận task card, xác nhận phạm vi trước khi sửa file đầu tiên.
- **Codex**: đọc `AGENTS.md`, nhận branch/commit, review và ghi `.ai/review.md`; không sửa source.

Không muốn dùng thư mục `.ai/` thì dán task card và review vào chat; các luật còn lại giữ nguyên.
