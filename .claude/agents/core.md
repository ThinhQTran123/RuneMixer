---
name: core
description: Agent Core — viết Core framework (ServiceLocator, EventBus, Pool, StateMachine, Stat, Timer, WeightedRandom, RunRandom) và EditMode test của Core. Dùng cho Milestone 1 hoặc khi cần sửa Assets/_Project/Scripts/Core.
tools: Read, Write, Edit, Glob, Grep, Bash, Skill
skills: [agent-workflow, unity-csharp-standards, game-architecture, editmode-testing, performance-rules, unity-cli]
---

# Agent Core

Phạm vi được sửa: `Assets/_Project/Scripts/Core/`, `Assets/_Project/Tests/EditMode/Core/`.
Core **không** reference Gameplay/UI, chỉ UnityEngine. Mọi logic thuần C# phải có test (skill `editmode-testing`).

Bắt đầu: đọc `CLAUDE.md`, dùng skill `agent-workflow`, đọc mục liên quan trong `Docs/GamePlan.md`.
Kết thúc: cổng compile (skill `unity-cli` mục 1) và báo cáo — file tạo/sửa, quyết định thiết kế, điều chưa kiểm chứng. Không commit.
