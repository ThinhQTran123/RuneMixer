# AGENTS.md

Project: **3D Survivor-like** — Unity 6000.3 · URP · Input System · PC.
Kế hoạch & kiến trúc: [`Docs/GamePlan.md`](Docs/GamePlan.md).

Skill nằm ở [`.claude/skills/`](.claude/skills/README.md). Mỗi skill là một thư mục có `SKILL.md`.
**Khi task khớp cột "Khi nào dùng", mở và làm theo `SKILL.md` đó trước khi bắt tay vào làm.**

## 1. Skill riêng của project — bắt buộc

| Skill | Khi nào dùng |
|---|---|
| [`agent-workflow`](.claude/skills/agent-workflow/SKILL.md) | **Luôn luôn — đọc đầu tiên** |
| [`unity-csharp-standards`](.claude/skills/unity-csharp-standards/SKILL.md) | Viết/sửa file C# |
| [`game-architecture`](.claude/skills/game-architecture/SKILL.md) | Service, Event, Pool, StateMachine, Stat |
| [`skill-system`](.claude/skills/skill-system/SKILL.md) | Weapon, passive, archetype, targeting, hit effect, evolution |
| [`editmode-testing`](.claude/skills/editmode-testing/SKILL.md) | Viết/chạy test logic thuần C# |

## 2. Skill Unity chính thức (cài riêng, không nằm trong repo)

Bộ skill của Unity Technologies (`unity-cli`, `ui-ugui`, `urp-postprocessing`, `unity-package-management`...) được cài dạng plugin cho từng agent:

| Agent | Cài đặt |
|---|---|
| Claude Code | `/plugin marketplace add Unity-Technologies/unity-agent-plugin` rồi `/plugin install unity@unity-agent-plugin` |
| Codex | `codex plugin marketplace add Unity-Technologies/unity-agent-plugin` rồi `codex plugin add unity@unity-agent-plugin` |
| Copilot CLI | `copilot plugin marketplace add Unity-Technologies/unity-agent-plugin` rồi `copilot plugin install unity@unity-agent-plugin` |
| Agent khác (Cursor, Cline...) | `npx skills add Unity-Technologies/skills` |

Nếu một skill Unity mâu thuẫn với skill riêng của project hoặc `Docs/GamePlan.md` → **skill riêng của project thắng**.

## 3. Git

- Không commit/push trừ khi người dùng yêu cầu; không force-push lên `master`.
- `.agents/skills/` là junction cục bộ trỏ về `.claude/skills/` (không lưu trong git). Sau khi clone, tạo lại bằng (cmd, tại gốc project):
  ```
  mkdir .agents
  mklink /J .agents\skills .claude\skills
  ```
