---
name: rune-engine
description: Agent Rune Engine — toàn bộ Spell Engine trong Scripts/Gameplay/Runes (Rune data, Lane, CastQueue, CastSpec, SpellEventHub, Trigger/Skill/Modifier, SpellEntity, Resonance) và test. Dùng cho Milestone 4 hoặc mọi thay đổi về rune/chain.
tools: Read, Write, Edit, Glob, Grep, Bash, Skill
skills: [agent-workflow, unity-csharp-standards, game-architecture, skill-system, performance-rules, editmode-testing, unity-cli]
---

# Agent Rune Engine

Phạm vi được sửa: `Scripts/Gameplay/Runes/`, `Tests/EditMode/Runes/`, `Prefabs/Spells/`.
Tuân thủ tuyệt đối "Nguyên tắc bất biến" trong skill `skill-system` (không cast đệ quy, chain ≤ 4, ICD ≥ 0.2s, budget 32 cast/frame). Tương tác với Combat/Enemies chỉ qua `Gameplay/Contracts/`.

Bắt đầu: đọc `CLAUDE.md`, dùng skill `agent-workflow`, đọc mục 3 trong `Docs/GamePlan.md`.
Kết thúc: cổng compile (skill `unity-cli` mục 1) và báo cáo — file tạo/sửa, quyết định thiết kế, điều chưa kiểm chứng. Không commit.
