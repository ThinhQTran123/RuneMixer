# Skills cho Agent — 3D Survivor-like (Unity 6000.3 · URP)

Thư mục này chứa các **skill** mà mọi agent (Claude Code, Paseo agent, Codex...) phải đọc và làm theo khi làm việc trong project.
Mỗi skill là một thư mục con có file `SKILL.md` (frontmatter `name` + `description`, sau đó là hướng dẫn).
Claude Code tự phát hiện các skill ở `.claude/skills/`; agent khác được trỏ tới đây qua `AGENTS.md` ở gốc project và qua `.agents/skills/`.

`.agents/skills/` là **junction cục bộ** trỏ về chính thư mục này — chỉ sửa ở `.claude/skills/`. Junction không được lưu trong git (`.agents/` nằm trong `.gitignore`); sau khi clone, tạo lại bằng cmd tại gốc project:
```
mkdir .agents
mklink /J .agents\skills .claude\skills
```

Skill Unity chính thức (Unity Technologies) không nằm trong repo — cài dạng plugin cho từng agent, xem `AGENTS.md` mục 2.

Tài liệu gốc: [`Docs/GamePlan.md`](../../Docs/GamePlan.md). Khi skill và GamePlan mâu thuẫn → **GamePlan thắng**, và báo lại để sửa skill.

| Skill | Khi nào dùng |
|---|---|
| [`agent-workflow`](agent-workflow/SKILL.md) | **Luôn luôn** — quy trình chung trước/trong/sau mỗi task |
| [`unity-csharp-standards`](unity-csharp-standards/SKILL.md) | Viết hoặc sửa bất kỳ file C# nào |
| [`game-architecture`](game-architecture/SKILL.md) | Dùng/thêm Service, Event, Pool, StateMachine, Stat |
| [`skill-system`](skill-system/SKILL.md) | Thêm weapon/passive, archetype, targeting, hit effect, evolution |
| [`editmode-testing`](editmode-testing/SKILL.md) | Viết/chạy test, logic thuần C# |

## Thêm skill mới
1. Tạo `.claude/skills/<ten-skill>/SKILL.md` (tên kebab-case).
2. Frontmatter:
   ```yaml
   ---
   name: ten-skill
   description: Một câu nói skill làm gì + KHI NÀO dùng (agent dựa vào câu này để quyết định đọc skill).
   ---
   ```
3. Nội dung ngắn gọn, dạng quy tắc + checklist; file phụ (ví dụ template code) đặt cạnh `SKILL.md` và link tới.
4. Thêm một dòng vào bảng trên (nếu là skill riêng của project) và vào `AGENTS.md`.
