# Skills cho Agent — 3D Action Roguelite với Spell Engine (Unity 6000.3 · URP)

Thư mục này chứa các **skill** mà mọi agent (Claude Code, Codex, Copilot...) phải đọc và làm theo khi làm việc trong project.
Mỗi skill là một thư mục con có file `SKILL.md` (frontmatter `name` + `description`, sau đó là hướng dẫn).
- Claude Code tự phát hiện các skill ở `.claude/skills/`; subagent nạp skill qua frontmatter `skills:` trong `.claude/agents/<role>.md`.
- Agent khác (Codex...) được trỏ tới đây qua [`AGENTS.md`](../../AGENTS.md) ở gốc project (junction `.agents/skills` → thư mục này).

Tài liệu gốc: [`Docs/GamePlan.md`](../../Docs/GamePlan.md) (v2.1). Luật chung: [`CLAUDE.md`](../../CLAUDE.md). Khi skill và GamePlan mâu thuẫn → **GamePlan thắng**, và báo lại để sửa skill.

| Skill | Khi nào dùng |
|---|---|
| [`agent-workflow`](agent-workflow/SKILL.md) | **Luôn luôn** — quy trình chung trước/trong/sau mỗi task |
| [`unity-csharp-standards`](unity-csharp-standards/SKILL.md) | Viết hoặc sửa bất kỳ file C# nào |
| [`game-architecture`](game-architecture/SKILL.md) | Dùng/thêm Service, Event, Pool, StateMachine, Stat, Contracts |
| [`skill-system`](skill-system/SKILL.md) | Spell Engine: rune, lane, trigger, modifier, chain, resonance, weapon lane |
| [`performance-rules`](performance-rules/SKILL.md) | Code chạy mỗi frame, quái, đạn, SpellEntity, VFX |
| [`editmode-testing`](editmode-testing/SKILL.md) | Viết/chạy test, logic thuần C# |
| [`unity-cli`](unity-cli/SKILL.md) | Compile, test, tạo asset/scene, playmode/QA qua Unity CLI |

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
4. Thêm một dòng vào bảng trên và vào bảng skill trong `AGENTS.md`.
5. Thêm tên skill vào `skills:` của các agent cần dùng trong `.claude/agents/*.md`.
