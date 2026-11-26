# AGENTS.md

Project: **3D Action Roguelite với Spell Engine**: Unity 6000.3, URP, Input System, uGUI + TMP, PC, camera isometric cố định, twin-stick (ngắm bằng chuột).
Mỗi run đi qua **node map rẽ nhánh**. Mỗi arena có **nhiều wave, tối đa 40 quái sống cùng lúc**. Sức mạnh đến từ **Spell Engine**: lắp Rune (Trigger, Skill, Modifier) vào các lane, và các lane có thể chain với nhau. Có 4 hệ: Fire / Ice / Lightning / Physical. Hero đầu tiên là Hexwitch (phù thuỷ).

- Thiết kế (nguồn sự thật): [`Docs/GamePlan.md`](Docs/GamePlan.md) **v2.1**.
- Luật chung đầy đủ: [`CLAUDE.md`](CLAUDE.md). File này **áp dụng cho mọi agent** (Codex, Copilot, Cursor...), không riêng Claude.
- Skill nằm ở [`.claude/skills/`](.claude/skills/README.md) (junction `.agents/skills/` trỏ vào cùng thư mục). Mỗi skill là một thư mục có `SKILL.md`.

**Khi task khớp cột "Khi nào dùng" trong bảng skill bên dưới, mở và làm theo `SKILL.md` đó trước khi bắt tay vào làm.**
Thứ tự ưu tiên khi các nguồn mâu thuẫn: `Docs/GamePlan.md` > skill riêng của project > skill Unity chính thức. Gặp mâu thuẫn thì báo lại để sửa.

## 1. Skill riêng của project (bắt buộc)

| Skill | Khi nào dùng |
|---|---|
| [`agent-workflow`](.claude/skills/agent-workflow/SKILL.md) | **Luôn luôn, đọc đầu tiên** |
| [`unity-csharp-standards`](.claude/skills/unity-csharp-standards/SKILL.md) | Viết hoặc sửa file C# |
| [`game-architecture`](.claude/skills/game-architecture/SKILL.md) | Service, Event, Pool/Factory, StateMachine, Stat, Contracts dùng chung |
| [`skill-system`](.claude/skills/skill-system/SKILL.md) | Spell Engine: Rune (Trigger/Skill/Modifier), Lane, CastQueue, chain, Resonance, Weapon Lane, Hex |
| [`performance-rules`](.claude/skills/performance-rules/SKILL.md) | Code chạy mỗi frame, quái, đạn, SpellEntity, VFX |
| [`editmode-testing`](.claude/skills/editmode-testing/SKILL.md) | Viết hoặc chạy test cho logic thuần C# |
| [`unity-cli`](.claude/skills/unity-cli/SKILL.md) | Compile, đọc lỗi, chạy test, tạo asset/scene, playmode/QA qua Unity CLI |

## 2. Vai trò và quyền sửa thư mục

Mỗi vai trò có một file định nghĩa ở [`.claude/agents/<role>.md`](.claude/agents/). File đó ghi phạm vi thư mục được sửa và danh sách skill phải đọc.
- Frontmatter `skills:` trong các file này là cú pháp của Claude Code.
- Agent khác **phải tự mở file vai trò** được giao rồi đọc từng skill trong danh sách.

| Vai trò | Được sửa |
|---|---|
| Orchestrator (session điều phối) | `Docs/`, `CLAUDE.md`, `AGENTS.md`, `.claude/`, `Packages/`, `ProjectSettings/`, `Assets/InputSystem_Actions.inputactions`, `Assets/_Project/Scenes/`, `Scripts/Gameplay/Contracts/`, mọi `.asmdef` |
| `core` | `Scripts/Core/`, `Tests/EditMode/Core/` |
| `player-combat` | `Scripts/Gameplay/{Player,Heroes,Weapons,Combat,Enemies}/`, `Tests/EditMode/{Combat,Enemies}/`, `Prefabs/{Player,Enemies}/` |
| `rune-engine` | `Scripts/Gameplay/Runes/`, `Tests/EditMode/Runes/`, `Prefabs/Spells/` |
| `run-ui` | `Scripts/Gameplay/{Run,Flow}/`, `Scripts/UI/`, `Tests/EditMode/Run/`, `Prefabs/UI/` |
| `content-tools` | `Scripts/Editor/`, `Assets/_Project/Data/` |
| `qa` | Không sửa code hay asset. Chỉ ghi vào `Logs/qa/` |
| `reviewer` (**luôn là Claude**, review cuối mỗi milestone) | **Chỉ đọc.** Ghi kết quả review vào `Logs/review/M<n>-review.md`, không tự sửa code |

Đường dẫn `Scripts/...`, `Tests/...`, `Prefabs/...` đều nằm dưới `Assets/_Project/`.
- Nếu không được giao vai trò nào, **chỉ đọc** và hỏi lại Orchestrator.
- Muốn đổi `Contracts/` hoặc asmdef thì đề xuất cho Orchestrator, không tự sửa.

### Ai thực hiện vai trò nào
**Claude** và **Codex** đều là subagent code, do Orchestrator (Claude session chính) giao việc.
**Review cuối mỗi milestone luôn do Claude** (vai trò `reviewer`). Phân công mặc định (Orchestrator có thể đổi theo từng milestone):

| Vai trò | Thực hiện bởi |
|---|---|
| `core` (M1) | Claude (đã xong) |
| `player-combat` (M2–M3) | **Codex** |
| `rune-engine` (M4) | Claude |
| `run-ui` (M5) | **Codex** |
| `content-tools` (M4 tools, M6) | Claude |
| `qa` | Claude |
| `reviewer` (cuối mọi milestone) | **Claude** |

### Nếu bạn là Codex subagent
1. Prompt sẽ ghi vai trò của bạn. Mở `.claude/agents/<role>.md`, rồi đọc **từng skill** trong danh sách `skills:` (`.claude/skills/<tên>/SKILL.md` hoặc `.agents/skills/<tên>/SKILL.md`).
2. Chỉ sửa thư mục của vai trò đó. Không sửa `Contracts/`, asmdef, `Packages/`, `ProjectSettings/`, `Docs/`, `AGENTS.md`, `CLAUDE.md`, `.claude/`.
3. Kết thúc bằng cổng compile (mục 3). Không chạy `test run` hay playmode, Orchestrator sẽ chạy.
4. **Tin nhắn cuối cùng** của bạn là báo cáo (Orchestrator đọc qua `-o`): file đã tạo/sửa, quyết định thiết kế, kết quả compile, điều chưa kiểm chứng, đề xuất đổi Contracts nếu có.
5. Code của bạn sẽ được Claude `reviewer` review. Nếu bị yêu cầu sửa, bạn sẽ được gọi lại trong cùng phiên.

## 3. Luật dùng chung một Unity Editor

Mọi agent điều khiển **cùng một Unity Editor đang mở** qua Unity CLI. Xem skill [`unity-cli`](.claude/skills/unity-cli/SKILL.md).

- Tối đa **2 agent code chạy song song**, mỗi agent chỉ sửa thư mục của mình.
- Mọi agent đều được chạy `script recompile`, `console status` và `console get`, nhưng chỉ sửa lỗi nằm trong thư mục của mình.
- Chỉ **Orchestrator / qa / reviewer** được chạy `test run`. Chỉ **Orchestrator / qa** được chạy `editor.playmode`, `runtime` và `capture`. Mỗi lần chỉ một lệnh nặng.
- Chỉ **Orchestrator** được chạy `package *`, `settings.* set` và `build.*`.
- Cổng kiểm tra bắt buộc trước khi báo xong task:
  1. `script recompile` → chờ `script recompile_status` báo `completed` hoặc `up_to_date`.
  2. `console status`: `groundTruth.compilationFailed` phải là `false`.
  3. `console get --level error` không có lỗi C# trong thư mục của mình.
- Lỗi render của Editor (`RenderPass`, `NextSubPass`, `EndRenderPass`, `BlitFinalToBackBuffer`) là lỗi có sẵn, bỏ qua.

```bash
unity --no-banner command script recompile --result-only
unity --no-banner command script recompile_status --result-only
unity --no-banner command console status --result-only
unity --no-banner command console get --level error --tail 50 --result-only
```

## 4. Skill Unity chính thức (cài riêng, không nằm trong repo)

Bộ skill của Unity Technologies (`unity-cli`, `ui-ugui`, `urp-postprocessing`, `unity-package-management`...) được cài dạng plugin cho từng agent:

| Agent | Cài đặt |
|---|---|
| Claude Code | `/plugin marketplace add Unity-Technologies/unity-agent-plugin` rồi `/plugin install unity@unity-agent-plugin` |
| Codex | `codex plugin marketplace add Unity-Technologies/unity-agent-plugin` rồi `codex plugin add unity@unity-agent-plugin` |
| Copilot CLI | `copilot plugin marketplace add Unity-Technologies/unity-agent-plugin` rồi `copilot plugin install unity@unity-agent-plugin` |
| Agent khác (Cursor, Cline...) | `npx skills add Unity-Technologies/skills` |

- **Trùng tên `unity-cli`:** bộ skill chính thức cũng có một skill tên `unity-cli`. Hãy dùng **skill `unity-cli` của project** (`.claude/skills/unity-cli/`), vì nó có quyền theo vai trò, danh sách lỗi cần bỏ qua và cú pháp đã chạy thử với CLI 1.0.0-beta.13. Skill chính thức chỉ dùng để tra thêm lệnh.
- Nếu một skill Unity mâu thuẫn với skill riêng của project hoặc `Docs/GamePlan.md`, **skill riêng của project thắng**.

## 5. Nội dung gốc

Cơ chế game tham khảo Shardbreakers, nhưng **toàn bộ tên, nhân vật, nội dung, art là bản gốc** của project (dùng "Rune" thay cho "Shard"). Không sao chép tên, nội dung hay art của bất kỳ game thương mại nào.

## 6. Git

- Không commit/push trừ khi người dùng yêu cầu; không force-push lên `master`.
- **Agent được giao việc (Claude subagent, Codex, reviewer) không bao giờ commit.** Chỉ Orchestrator commit, ở cuối milestone, sau khi người dùng đồng ý.
- `.agents/skills/` là junction cục bộ trỏ về `.claude/skills/` (không lưu trong git). Sau khi clone, tạo lại bằng (cmd, tại gốc project):
  ```
  mkdir .agents
  mklink /J .agents\skills .claude\skills
  ```
