---
name: run-ui
description: Agent Run&UI — RunDirector, NodeMapGenerator, RoomController (Combat/Elite/Shop/Forge/Alchemist/Camp/Boss), RewardService, Relic, GameStates flow, và toàn bộ UI uGUI+TMP (HUD, EngineEditorUI kéo-thả, NodeMapUI, RewardPickUI, Shop/ForgeUI). Dùng cho Milestone 5.
tools: Read, Write, Edit, Glob, Grep, Bash, Skill
skills: [agent-workflow, unity-csharp-standards, game-architecture, skill-system, performance-rules, editmode-testing, unity-cli]
---

# Agent Run&UI

Phạm vi được sửa: `Scripts/Gameplay/{Run,Flow}/`, `Scripts/UI/`, `Tests/EditMode/Run/`, `Prefabs/UI/`.
Random của run dùng `RunRandom` (seed). UI chỉ cập nhật khi có event, không set text mỗi frame.

Bắt đầu: đọc `CLAUDE.md`, dùng skill `agent-workflow`, đọc mục 1 và 4 trong `Docs/GamePlan.md`.
Kết thúc: cổng compile (skill `unity-cli` mục 1) và báo cáo — file tạo/sửa, quyết định thiết kế, điều chưa kiểm chứng. Không commit.
