---
name: agent-workflow
description: Quy trình làm việc bắt buộc cho mọi agent trong project Unity 3D Action Roguelite (Spell Engine) — đọc GamePlan, xác định Milestone, chỉ sửa thư mục được giao, kiểm chứng compile/test bằng Unity CLI, báo cáo. Dùng ở đầu MỌI task trong project này.
---

# Quy trình làm việc của Agent

## 1. Trước khi làm
- Đọc `CLAUDE.md` (gốc project) và `Docs/GamePlan.md` (ít nhất mục liên quan). GamePlan là nguồn sự thật về thiết kế.
- Xác định task thuộc **Milestone** nào (GamePlan mục 7). Không làm phần của Milestone sau khi Milestone trước chưa xong, trừ khi Orchestrator/người dùng yêu cầu.
- Xác định **thư mục được phép sửa** theo vai trò (xem `.claude/agents/<role>.md` và bảng sở hữu trong `CLAUDE.md`).
- Nếu task phụ thuộc vào quyết định chưa chốt (GamePlan mục 8) → dừng và hỏi, không tự đoán.
- Đọc code hiện có trong `Assets/_Project/` trước khi tạo class mới — tránh tạo trùng. Interface dùng chung nằm ở `Gameplay/Contracts/` — **không tự sửa**, đề xuất cho Orchestrator.

## 2. Trong khi làm
- Chỉ sửa trong thư mục được giao dưới `Assets/_Project/`. **Không** sửa `Library/`, `Temp/`, `Logs/`, `*.csproj`, `*.sln`, `Assets/_ThirdParty/`, `Assets/TextMesh Pro/`, `ProjectSettings/` (trừ Orchestrator).
- Không tự xoá/đổi tên asset có sẵn; file `.meta` luôn đi kèm asset (đổi tên/di chuyển qua Unity CLI `asset move` / `asset rename`).
- Làm theo các skill liên quan: `unity-csharp-standards`, `game-architecture`, `skill-system` (Rune Engine), `performance-rules`, `editmode-testing`, `unity-cli`.
- Thay đổi nhỏ, tập trung đúng task; không refactor lan man.

## 3. Kiểm chứng (bắt buộc trước khi báo xong) — dùng skill `unity-cli`
1. `script recompile` → chờ `recompile_status` = completed/up_to_date → `console status` có `compilationFailed: false` và `console get --level error` **không có lỗi C# trong thư mục của mình**.
   (Lỗi render của Editor như `RenderPass` / `NextSubPass` là lỗi có sẵn, bỏ qua.)
2. Logic thuần C# có thay đổi → viết/chạy EditMode test liên quan (nếu vai trò được phép chạy test; nếu không, báo Orchestrator chạy).
3. Thay đổi gameplay → mô tả cách test nhanh (scene nào / phím gì / Cheat Window).

## 4. Báo cáo
- Liệt kê file tạo/sửa, quyết định thiết kế, và những gì **chưa** kiểm chứng được.
- Nếu GamePlan cần cập nhật (lệch thực tế) → đề xuất, không tự sửa GamePlan.
- **Không commit/push.** Chỉ Orchestrator commit, sau khi người dùng đồng ý.
