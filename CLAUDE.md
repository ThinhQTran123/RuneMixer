# CLAUDE.md — 3D Action Roguelite với Spell Engine

Unity **6000.3** · URP · Input System · uGUI + TMP · PC · camera isometric · twin-stick.
Thiết kế: [`Docs/GamePlan.md`](Docs/GamePlan.md) (v2.1 — nguồn sự thật). Skills: [`.claude/skills/`](.claude/skills/README.md). Agent không phải Claude (Codex...) đọc [`AGENTS.md`](AGENTS.md) — giữ hai file nhất quán khi sửa luật.

## Bắt đầu mọi task
1. Dùng skill `agent-workflow` (luôn luôn), và các skill liên quan: `unity-csharp-standards` (mọi file .cs), `game-architecture`, `skill-system` (Rune Engine), `performance-rules`, `editmode-testing`, `unity-cli`.
2. Đọc mục liên quan trong GamePlan. Xác định Milestone.
3. Chỉ sửa thư mục được giao (bảng dưới).

## Quyền sở hữu thư mục
| Thư mục | Chủ sở hữu (agent) |
|---|---|
| `Docs/`, `CLAUDE.md`, `AGENTS.md`, `.claude/`, `Packages/manifest.json`, `ProjectSettings/`, `Assets/InputSystem_Actions.inputactions`, `Assets/_Project/Scenes/`, `Assets/_Project/Scripts/Gameplay/Contracts/`, các file `.asmdef` | **Orchestrator** (session chính) |
| `Assets/_Project/Scripts/Core/`, `Tests/EditMode/Core/` | `core` |
| `Scripts/Gameplay/{Player,Heroes,Weapons,Combat,Enemies}/`, `Tests/EditMode/{Combat,Enemies}/`, `Prefabs/{Player,Enemies}/` | `player-combat` |
| `Scripts/Gameplay/Runes/`, `Tests/EditMode/Runes/`, `Prefabs/Spells/` | `rune-engine` |
| `Scripts/Gameplay/{Run,Flow}/`, `Scripts/UI/`, `Tests/EditMode/Run/`, `Prefabs/UI/` | `run-ui` |
| `Scripts/Editor/`, `Assets/_Project/Data/` | `content-tools` |
| (không sửa code; ghi báo cáo ở `Logs/qa/`) | `qa` |
| (chỉ đọc; ghi kết quả review ở `Logs/review/`) | `reviewer` (**Claude** — review cuối mỗi milestone) |

## Luật phối hợp (dùng chung một Unity Editor)
- Tối đa **2 agent code chạy song song**, mỗi agent chỉ sửa thư mục của mình.
- Đổi `Contracts/` hoặc asmdef → đề xuất Orchestrator, không tự sửa.
- Agent code được `script recompile` + `console get`; chỉ sửa lỗi trong thư mục của mình. `test run` → Orchestrator/qa/reviewer. `editor.playmode`, `runtime`, `capture` → Orchestrator/qa. `package *`, `settings.* set` → chỉ Orchestrator.
- Xong task: compile sạch → test phần mình pass → báo cáo cho Orchestrator review.
- **Subagent không commit.** Orchestrator commit ở cuối milestone sau khi người dùng đồng ý.

## Mô hình agent: Claude + Codex làm subagent, Claude review cuối
- **Orchestrator** = Claude session chính: giao task, chạy cổng compile/test, tổng hợp, xin người dùng duyệt, commit.
- **Subagent code** có thể là **Claude** (Agent tool, `subagent_type: <role>`) hoặc **Codex** (`codex exec`). Cả hai theo cùng vai trò trong `.claude/agents/<role>.md`, cùng skill, cùng quyền thư mục.
- **Review cuối mỗi milestone luôn do Claude** (`subagent_type: reviewer`, context mới, chỉ đọc) → `Logs/review/M<n>-review.md`.
- Mặc định phân công (đổi được theo từng milestone):

| Vai trò | Thực hiện bởi |
|---|---|
| `core` (M1) | Claude (đã xong) |
| `player-combat` (M2–M3) | **Codex** |
| `rune-engine` (M4) | Claude |
| `run-ui` (M5) | **Codex** |
| `content-tools` (M4 tools, M6) | Claude |
| `qa` | Claude |
| `reviewer` (cuối mọi milestone) | **Claude** |

Chạy song song tối đa 2 agent code — ví dụ M2–M3 (Codex) ∥ M4 (Claude).

### Gọi Codex làm subagent (chỉ Orchestrator)
```bash
codex exec -C "F:/Unity Projects/TestSkills"   -s workspace-write -c approval_policy='"never"' -c windows.sandbox='"unelevated"'   --color never -o Logs/codex/<M>-<role>.md "<prompt>" > Logs/codex/<M>-<role>.log 2>&1
```
- Project đã được trust trong `~/.codex/config.toml`. Thiếu `windows.sandbox="unelevated"` → Codex bị ép `read-only` (không ghi file, không gọi Unity CLI).
- Prompt luôn mở đầu: "Bạn là agent `<role>`. Đọc `AGENTS.md`, `.claude/agents/<role>.md` và mọi skill liệt kê trong đó trước khi làm." + phạm vi + tiêu chí xong + yêu cầu báo cáo cuối.
- Báo cáo cuối của Codex nằm ở `Logs/codex/<M>-<role>.md`. Sửa tiếp trong cùng phiên: `codex exec resume <session-id> "<yêu cầu sửa>"` (cùng cờ sandbox; `session id:` nằm ở đầu file `.log`). Không dùng `--last` khi có hơn một phiên Codex, và không dùng `--ephemeral` (sẽ không resume được).

### Quy trình cuối milestone
1. Agent code báo xong (compile sạch + test phần mình).
2. Orchestrator chạy cổng: recompile → `console status` → `test run` toàn bộ EditMode (+ `qa` playmode từ M2).
3. **`reviewer` (Claude) review** → verdict. `CHANGES_REQUESTED` → giao lại cho agent đã viết (Claude: SendMessage; Codex: `codex exec resume`) → lặp lại bước 2–3.
4. Orchestrator báo người dùng (tóm tắt + link báo cáo review) → người dùng duyệt → commit.

## Assembly
`Game.Core` (← UnityEngine only) · `Game.Gameplay` (← Core) · `Game.UI` (← Core, Gameplay) · `Game.Editor` · `Game.Tests`.

## Unity CLI (tóm tắt — chi tiết skill `unity-cli`)
```bash
unity --no-banner command script recompile --result-only
unity --no-banner command script recompile_status --result-only
unity --no-banner command console status --result-only          # groundTruth.compilationFailed == false
unity --no-banner command console get --level error --tail 50 --result-only
unity --no-banner command test run --mode EditMode --result-only
```
Lỗi render của Editor (`RenderPass`, `NextSubPass`, `EndRenderPass`, `BlitFinalToBackBuffer`) là có sẵn — bỏ qua.

## Không được làm
- Sửa `Library/`, `Temp/`, `Logs/` (trừ `Logs/qa/`, `Logs/review/`), `*.csproj`, `*.sln`, `Assets/_ThirdParty/`, `Assets/TextMesh Pro/`.
- Singleton tự chế, `FindObjectOfType`, `GameObject.Find`, `UnityEngine.Input` cũ.
- `Instantiate`/`Destroy` trong combat (dùng Pool/Factory).
- Sao chép tên/nội dung/art của game thương mại — mọi nội dung là bản gốc.
