# GAME PLAN v2.1 — 3D Action Roguelite với Spell Engine

> Trạng thái: **APPROVED** (2026-11-26) — thay thế v1 (survival kiểu Vampire Survivors).
> Engine: Unity 6000.3 · URP · Input System · uGUI + TMP · Nền tảng: **PC**
> Camera: **Isometric cố định** · Điều khiển: **Twin-stick, ngắm bằng chuột**
> Cấu trúc run: **Node map + arena theo wave** · Quái: **≤ 40 cùng lúc**
> Tham khảo cơ chế: Shardbreakers (Embercore). Chỉ học cơ chế; **toàn bộ tên, nhân vật, nội dung, art là bản gốc** của project ("Rune" thay cho "Shard").

Khi skill trong `.claude/skills/` mâu thuẫn với file này → **file này thắng**, báo lại để sửa skill.

---

## 1. Gameplay tổng quan

```
Chọn hero ─► Node Map (rẽ nhánh, seed) ─► vào phòng ─► Arena: Wave 1 → Wave 2 → Wave 3
   ▲                                                         │ clear
   │                                                         ▼
 Kết thúc run (thắng boss / chết)     Thưởng: chọn 1 trong 3 Rune / Relic / Gold
                                                         │
                         Ngoài combat: kéo-thả Rune sắp xếp lại Spell Engine
```

### 1.1 Điều khiển
| Phím | Hành động |
|---|---|
| WASD / Left stick | Di chuyển |
| Chuột / Right stick | Ngắm — **vũ khí tự bắn theo hướng ngắm** |
| Space | Dash (i-frame, cooldown) |
| Q / E | Manual Lane 1 / 2 |
| Tab | Mở Spell Engine (chỉ ngoài combat, hoặc xem khi pause) |
| Esc | Pause |

### 1.2 Node map
- Sinh theo seed (`RunRandom`), nhiều tầng, rẽ nhánh; tầng cuối là Boss.
- Loại node:

| Node | Nội dung | Thưởng |
|---|---|---|
| Combat | Arena 3 wave | Chọn 1/3 Rune + Gold |
| Elite | Arena 3 wave, wave cuối có Elite mang affix | Relic + Gold |
| Shop | Mua Rune / Relic / hồi máu bằng Gold | — |
| Forge | Ghép 2 Rune giống nhau → Tier cao hơn (I→II→III) | — |
| Alchemist | Đổi 1 Rune thành Rune ngẫu nhiên cùng loại | — |
| Camp | Hồi máu **hoặc** mở thêm 1 slot Modifier | — |
| Boss | Boss nhiều phase + quái phụ | Kết thúc run |

- **Không có XP/level-up trong run.** Sức mạnh đến từ thưởng sau phòng. Quái rơi Gold.

### 1.3 Hệ thống Wave
- `WaveSetDefinition` (SO) gán cho từng phòng → danh sách `WaveDefinition`:
  - `spawnGroups[]`: `{ enemy, count, pattern (RingAroundPlayer | SpawnPoints | ArenaEdge | Portal), interval, startDelay }`
  - `clearCondition`: `KillAll` | `Survive(seconds)`
  - `delayAfter`: nghỉ trước wave kế (UI "Wave 2/3")
- `maxAlive` (mặc định **40**) — giới hạn cứng số quái sống cùng lúc; spawn bị hoãn khi chạm trần.
- Mặc định: Normal/Elite = 3 wave × 20–40 quái; Boss = boss + ≤ 20 quái phụ.
- `DifficultyCurve` theo độ sâu node: nhân HP/damage, mở khoá loại quái — **không tăng số lượng**.

---

## 2. Hero đầu tiên — Hexwitch (phù thuỷ, tên tạm)
- **Vũ khí Hex Staff:** tự bắn tia phép theo hướng ngắm, 0.4s/phát, xuyên 1. Đi qua **cùng pipeline** với spell (Weapon Lane).
- **Class mechanic — Hex:** mỗi lần vũ khí trúng đặt 1 stack Hex lên quái (tối đa 5). Spell từ **manual lane** trúng quái có Hex → **kích nổ**: +15% damage/stack, xoá stack, raise `HexDetonatedEvent`.
- **Element pool:** Fire / Ice / Lightning. Rune **Physical là trung lập** (xuất hiện cho mọi hero).
- **Khởi đầu:** Lane 1 = `Interval 2s` → `Ember Bolt`; Q = `Manual` → `Frost Nova`.
- Hero mới = `HeroDefinition` (base stats, WeaponDefinition, element pool, rune khởi đầu, `IClassMechanic`, cờ unlock cho meta sau này).

---

## 3. ★ SPELL ENGINE

### 3.1 Cấu trúc
```
SpellEngine (trên Player)
 ├── Auto Lanes ×3 (mở rộng tới 5): [Trigger] → [Skill] → [Modifier × N]   N = 2, Camp mở tới 4
 ├── Manual Lanes ×2 (Q, E):        [Manual + cooldown] → [Skill] → [Modifier × N]
 ├── Weapon Lane (cố định theo hero, dùng chung pipeline)
 └── Rune Bag (tối đa 8 Rune chưa lắp)
```

### 3.2 Pipeline một lần cast
```
Trigger thoả → CastQueue.Enqueue(CastRequest{lane, origin, target, chainDepth})      // Command
 → Lane.BuildSpec(): CastSpec = copy base SkillRune → modifier.Modify(ref spec) theo thứ tự slot   // Pipeline
 → áp Hero stats + Relic + Resonance + hệ số chain (0.85^depth)
 → SkillBehavior.Execute(spec, ctx) → spawn SpellEntity (pooled) + gắn ISpellModule (Homing/Bounce/Split)
 → Hit / Kill / Expire → SpellEventHub.Raise(...) → Trigger lane khác nghe → CHAIN               // Observer
```

### 3.3 Trigger Rune (Condition)
| Trigger | Ý nghĩa |
|---|---|
| `Interval(s)` | Mỗi X giây |
| `OnWeaponHit(N)` | Mỗi lần trúng thứ N của vũ khí |
| `OnLaneEvent(lane, Cast/Hit/Kill/Expire)` | **Chain** với lane khác |
| `OnKill(element?)` | Khi giết quái (lọc theo hệ) |
| `Crowd(N, R)` | ≥ N quái trong bán kính R (tối đa 1 lần/giây) |
| `OnDash` / `OnDamaged` / `LowHealth` / `OnCrit` | Phản ứng hành động/trạng thái |
| `OnHexDetonated` | Riêng Hexwitch |
| `Manual` | Chỉ cho manual lane |

### 3.4 Skill Rune = Archetype × Element
- Archetype (`SkillBehavior`): `Projectile`, `Nova`, `Strike`, `Zone`, `Orbit`, `Chain`, `Beam`.
- 4 hệ và status đi kèm:

| Hệ | Status | Hiệu ứng |
|---|---|---|
| Fire | Burn | DoT cộng dồn |
| Ice | Chill → Freeze | Đủ stack → đóng băng 1.5s |
| Lightning | Shock | +20% damage nhận vào, có thể nảy |
| Physical | Bleed + Knockback | DoT + đẩy lùi |

- **Resonance** (đếm Rune cùng hệ đang lắp trong engine):
  - 3 Fire → Burn lan sang quái gần
  - 3 Ice → Freeze vỡ băng AoE
  - 3 Lightning → Shock nảy thêm 1
  - 3 Physical → +Knockback, Bleed có thể crit

### 3.5 Modifier Rune
- Chỉ số: ±Damage / Area / Speed / Duration / Cooldown.
- Hình dạng: Multicast, Echo (cast lại 0.5s sau, 50%), Split khi trúng, Pierce, Bounce, Homing, Delay-detonate.
- Biến đổi: Đổi hệ, thêm HitEffect, Overload (dmg ×2, cooldown ×2).
- **Tương thích theo tag** (Homing yêu cầu `Projectile`…) — UI làm mờ rune không lắp được.

### 3.6 Chống loop / bùng nổ
- Chain depth tối đa **4**; damage × **0.85^depth**.
- Internal cooldown mỗi lane **≥ 0.2s**; lane không tự trigger chính nó.
- `CastQueue` ngân sách **32 cast/frame**, dư dời frame sau.

### 3.7 Ví dụ build (dùng làm test chấp nhận M4)
- Lane 1: `Interval 2s` → `Ember Bolt` + `Multicast +2`
- Lane 2: `OnLaneEvent(Lane1, Hit)` → `Thunderfall` + `Area +30%`
- Lane 3: `OnHexDetonated` → `Glacial Spike` + `Split`
- Q: `Manual` → `Frost Nova` (kích nổ Hex) + `Echo`

### 3.8 Rune Tier
- Mỗi Rune có Tier I/II/III (Forge nâng). Definition chứa bảng chỉ số theo tier; `RuneInstance` chỉ giữ `{definition, tier}` (Flyweight).

### 3.9 Thêm nội dung
- **Rune thuộc archetype/trigger/modifier có sẵn:** 0 code — tạo SO (`Create ▸ Game ▸ Runes ▸ …` hoặc Unity CLI `asset create` + `component set_field`), chọn behavior qua `[SerializeReference]`, thêm vào `RuneDatabase`, Validate.
- **Archetype / Trigger / Modifier mới:** 1 class kế thừa base (~30–100 dòng), không sửa code cũ.

---

## 4. Kiến trúc & Design Patterns

| Pattern | Dùng ở đâu |
|---|---|
| Service Locator + `GameBootstrap` | Pool, Audio, EnemyRegistry/ITargetQuery, RuneDatabase, RunDirector |
| `EventBus<T>` (struct event) | Sự kiện toàn cục: EnemyKilled, PlayerDamaged, GameStateChanged, RoomCleared, HexDetonated… |
| Object Pool + Factory | Quái, đạn, SpellEntity, VFX, damage number |
| `StateMachine<T>` | Game flow; AI boss |
| ScriptableObject data | Rune, Hero, Weapon, Enemy, WaveSet, Relic, Resonance |
| Stat + StatModifier | `(Base + ΣFlat) × (1 + Σ%Add) × Π(1 + %Mult)` |
| Registry | `EnemyRegistry` + `ITargetQuery` (duyệt list, ≤ 40 quái) |
| Command | `CastRequest` / `CastQueue` |
| Pipeline / Decorator | Modifier áp lên `CastSpec` |
| Observer (scoped) | `SpellEventHub` (theo player, không phải EventBus toàn cục) |
| Flyweight | `RuneDefinition` dùng chung, `RuneInstance` giữ tier |
| Component modules | `ISpellModule` gắn vào `SpellEntity` |
| Seeded RNG | `RunRandom` — node map, thưởng, shop tái lập theo seed |

- **Không dùng** Jobs/Burst/SpatialGrid (≤ 40 quái). Quái = MonoBehaviour + `NavMeshAgent`.
- Game flow: `Boot → MainMenu → HeroSelect → NodeMap ⇄ Room(Combat/Elite/Shop/Forge/Alchemist/Camp/Boss) ⇄ Pause → RunEnd`.

### 4.1 Assembly & thư mục
5 asmdef: `Game.Core`, `Game.Gameplay`, `Game.UI`, `Game.Editor`, `Game.Tests`. Trong `Game.Gameplay` chia sở hữu theo thư mục/namespace.

```
Assets/_Project/
├── Scripts/
│   ├── Core/          Game.Core      Services, Events, Pooling, StateMachine, Stats, Utils
│   ├── Gameplay/      Game.Gameplay
│   │   ├── Contracts/   IDamageable, DamageInfo, ElementType, ITargetQuery, IStatusReceiver, shared events
│   │   ├── Player/ Heroes/ Weapons/
│   │   ├── Combat/ Enemies/
│   │   ├── Runes/       Data/ Engine/ Triggers/ Skills/ Modifiers/ Entities/ Resonance/
│   │   └── Run/ Flow/
│   ├── UI/            Game.UI
│   └── Editor/        Game.Editor
├── Data/              ScriptableObject assets
├── Prefabs/ Art/ Audio/ VFX/
├── Scenes/            Boot.unity, Arena.unity
└── Tests/EditMode/    Game.Tests
```
Package thêm: `com.unity.cinemachine` 3.x.

---

## 5. Unity CLI
Mọi thao tác Editor qua `unity --no-banner command <group> <cmd>` khi Editor đang mở project. Chi tiết: skill `unity-cli`.

---

## 6. Agent & phân công
Orchestrator = Claude session chính. Subagent code là **Claude** (Agent tool) hoặc **Codex** (`codex exec`), cùng vai trò trong `.claude/agents/*.md`, cùng skill, cùng quyền thư mục. **Review cuối mỗi milestone luôn do Claude** (`reviewer`). Luật chung: `CLAUDE.md` (Claude) / `AGENTS.md` (Codex và agent khác).

| Vai trò | Phụ trách | Milestone | Thực hiện bởi |
|---|---|---|---|
| Orchestrator | Contracts, giao việc, cổng compile/test, cập nhật GamePlan, commit | Tất cả | Claude |
| core | Core framework + tests | M1 | Claude (xong) |
| player-combat | Player, Dash, camera, Weapon, Health/Status, Enemy, Wave, đạn quái, Boss | M2, M3 | **Codex** |
| rune-engine | Toàn bộ `Runes/` + tests | M4 | Claude |
| run-ui | Node map, phòng, thưởng, Shop/Forge/Alchemist/Camp, UI | M5 | **Codex** |
| content-tools | Editor tools, tạo asset bằng Unity CLI | M4 (tools), M6 | Claude |
| qa | Chơi thử bằng CLI, bug report (không sửa code) | Cuối mỗi milestone từ M2 | Claude |
| reviewer | Review cuối milestone, verdict PASS / CHANGES_REQUESTED | Cuối mọi milestone | **Claude** |

Cuối milestone: cổng compile/test → qa (từ M2) → **reviewer Claude** → sửa nếu cần → người dùng duyệt → commit.

---

## 7. Milestones
| M | Nội dung | Kiểm chứng |
|---|---|---|
| 0 | GamePlan v2.1, đồng bộ skills, CLAUDE.md, agents, git init, thư mục, asmdef, Cinemachine, Input Actions, scene Boot/Arena, Contracts | Compile sạch |
| 1 | Core framework + EditMode tests | Test pass |
| 2 | Player twin-stick + Dash + camera + Hex Staff + arena mẫu | QA playmode + capture |
| 3 | Health/Status, Enemy (NavMesh), WaveDirector, đạn quái, Elite affix | 3 wave liên tiếp, ≤ 40 quái, 60 FPS |
| 4 | Rune Engine core (3 archetype, 5 modifier, 5 trigger có chain) + Chain debugger + tests | Build 3.7 chain đúng thứ tự |
| 5 | Node map, phòng, thưởng 1/3, Shop/Forge/Alchemist/Camp, EngineEditorUI | Chơi map → boss |
| 6 | ~15 Skill / 10 Modifier / 8 Trigger, 5 Relic, Resonance, 6 quái, 1 Boss, Hex | Run ~30 phút |
| 7 | Polish + tối ưu | QA báo cáo cuối |

---

## 8. Còn mở
- Art: placeholder primitive/low-poly đến khi có asset.
- Meta-progression sau bản slice (đã chừa cờ unlock trong `HeroDefinition` / `RuneDatabase`).
