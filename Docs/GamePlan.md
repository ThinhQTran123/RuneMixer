# KẾ HOẠCH PHÁT TRIỂN GAME — 3D Survivor-like

> Trạng thái: **DRAFT — chờ review**
> Engine: Unity 6000.3 · URP · Input System · Nền tảng: **PC**
> Camera: **Top-down/Isometric cố định** · Quy mô: **300–800 quái** · Skill: **auto-cast + level-up chọn 1 trong 3 + Evolution**

---

## 1. Tổng quan gameplay (Core Loop)

```
Bắt đầu run ─► Di chuyển né quái ─► Skill tự kích hoạt giết quái
     ▲                                        │
     │                                        ▼
  Kết thúc run ◄── Sống sót hết giờ /   Quái rơi XP gem ─► Nhặt XP ─► Lên cấp
  (thắng/thua)     chết                                              │
                                                                     ▼
                                          Chọn 1 trong 3 thẻ (skill mới / nâng cấp / passive)
                                                                     │
                                          Đủ điều kiện ─► Mở rương ─► Evolution skill
```

- Người chơi **chỉ điều khiển di chuyển** (WASD / gamepad stick). Mọi skill tự bắn.
- Run mặc định **15 phút** (cấu hình được), mỗi phút độ khó tăng theo WaveTimeline, boss ở mốc thời gian.
- Slot giới hạn: **6 Weapon + 6 Passive** (cấu hình được).
- Map: mặt phẳng "vô hạn" (các tile nền tự dịch chuyển theo người chơi) + vật cản rải rác.

---

## 2. Cấu trúc thư mục & Assembly

```
Assets/_Project/
├── Scripts/
│   ├── Core/            (Game.Core.asmdef)      — framework, không biết gì về gameplay
│   │   ├── Services/    ServiceLocator, IService
│   │   ├── Events/      EventBus<T>, IEvent
│   │   ├── Pooling/     PoolService, IPoolable
│   │   ├── StateMachine/ StateMachine<T>, IState
│   │   ├── Stats/       Stat, StatModifier, StatCollection
│   │   ├── Update/      UpdateManager, ITickable
│   │   └── Utils/       Timer, WeightedRandom, Extensions
│   ├── Gameplay/        (Game.Gameplay.asmdef)  — phụ thuộc Core
│   │   ├── Player/      PlayerController, PlayerStats, Experience, PickupMagnet
│   │   ├── Enemies/     EnemyManager, EnemyAgent, SpawnDirector, SpatialGrid
│   │   ├── Skills/      ★ hệ thống skill (xem mục 5)
│   │   ├── Combat/      DamageInfo, IDamageable, Health, StatusEffects
│   │   ├── Pickups/     XpGem, Chest, HealthPickup
│   │   ├── World/       InfiniteGround, CameraRig
│   │   └── Flow/        GameStates (Boot/Menu/Playing/LevelUp/Pause/GameOver)
│   ├── UI/              (Game.UI.asmdef)        — HUD, LevelUpPanel, DamageNumbers
│   └── Editor/          (Game.Editor.asmdef)    — custom inspector, validator, cheat window
├── Data/                ScriptableObjects (Skills, Enemies, Waves, Characters)
├── Prefabs/  Art/  Audio/  VFX/  Scenes/
└── Tests/               (Game.Tests.asmdef)     — EditMode tests cho Stat, Upgrade, Pool
```

**Packages cần thêm:** `com.unity.cinemachine` (3.x), `com.unity.burst`, `com.unity.collections`, `com.unity.mathematics` (Jobs cho di chuyển quái).

---

## 3. Design Patterns được thiết lập sẵn

| Pattern | Dùng ở đâu | Lý do |
|---|---|---|
| **Service Locator** (+ Bootstrapper) | `PoolService`, `AudioService`, `EnemyManager`, `SkillDatabase`... đăng ký 1 lần tại `GameBootstrap` | Tránh rải Singleton khắp nơi, dễ thay mock khi test |
| **Event Bus** (typed struct events) | `EnemyKilledEvent`, `XpCollectedEvent`, `PlayerLevelUpEvent`, `PlayerDamagedEvent`, `GameStateChangedEvent` | UI/Audio/Achievement nghe sự kiện mà không reference trực tiếp gameplay |
| **Object Pool** | Quái, đạn, XP gem, damage number, VFX, audio source | 800 quái + hàng nghìn đạn → không được `Instantiate/Destroy` trong run |
| **State Machine** | Game flow (Menu → Playing ⇄ LevelUp/Pause → GameOver); AI quái đặc biệt (boss) | Logic chuyển trạng thái rõ ràng, pause đúng cách |
| **Data-driven (ScriptableObject)** | `SkillDefinition`, `PassiveDefinition`, `EnemyDefinition`, `WaveTimeline`, `CharacterDefinition` | Designer thêm/chỉnh nội dung không cần code |
| **Strategy** | Targeting của skill (nearest / random / facing / around player), hành vi di chuyển quái | Ghép hành vi linh hoạt |
| **Composite / Decorator (Stat Modifier)** | Hệ thống chỉ số: Flat → %Add → %Mult | Passive, buff, evolution đều chỉ là "thêm modifier" |
| **Factory** | `EnemyFactory`, `ProjectileFactory` (bọc Pool) | Một chỗ duy nhất khởi tạo + init data |
| **Update Manager** | `EnemyManager` update tất cả quái trong 1 vòng lặp (Jobs + Burst) | Tránh 800 `Update()` riêng lẻ |
| **Spatial Hash Grid** | Tìm quái gần nhất, AoE, va chạm đạn–quái, separation | Nhanh hơn nhiều so với Physics trigger cho số lượng lớn |

### Ví dụ code nền (rút gọn)

```csharp
// EventBus
public interface IEvent {}
public static class EventBus<T> where T : struct, IEvent {
    static event Action<T> _handlers;
    public static void Subscribe(Action<T> h)   => _handlers += h;
    public static void Unsubscribe(Action<T> h) => _handlers -= h;
    public static void Raise(in T e)            => _handlers?.Invoke(e);
}
public struct EnemyKilledEvent : IEvent { public Vector3 Position; public EnemyDefinition Def; }

// Stat system
public enum ModType { Flat = 100, PercentAdd = 200, PercentMult = 300 }
public readonly struct StatModifier { public readonly float Value; public readonly ModType Type; public readonly object Source; }
public class Stat {
    public float BaseValue;
    public float Value { get; }            // cache, tính lại khi dirty: (base + ΣFlat) * (1 + Σ%Add) * Π(1 + %Mult)
    public void AddModifier(StatModifier m);
    public void RemoveAllFromSource(object source);
}
```

---

## 4. Các hệ thống gameplay khác

### 4.1 Player
- `PlayerController`: di chuyển bằng `CharacterController`, hướng mặt theo hướng di chuyển (một số skill bắn theo hướng mặt).
- `PlayerStats` (`StatCollection`): MaxHP, Recovery, Armor, MoveSpeed, **Might** (damage %), **Area**, **Speed** (projectile), **Duration**, **Amount**, **Cooldown**, **Luck**, **Growth** (XP %), **Magnet**.
- `Experience`: đường cong XP theo bảng (AnimationCurve hoặc công thức), event `PlayerLevelUpEvent`.
- `CharacterDefinition` (SO): base stats + skill khởi đầu → dễ thêm nhân vật mới.

### 4.2 Enemy (300–800 quái, mục tiêu 60 FPS)
- `EnemyDefinition` (SO): HP, speed, contact damage, XP drop, prefab, kiểu di chuyển (Chaser / Ranged / Charger / Boss), kháng hiệu ứng.
- `EnemyManager`: giữ mảng dữ liệu quái, di chuyển bằng `IJobParallelForTransform` + Burst, separation qua SpatialGrid.
- Render: GPU instancing / SRP Batcher; animation dùng Animator với culling, sau tối ưu sang Vertex Animation Texture nếu cần.
- `SpawnDirector` đọc `WaveTimeline` (SO): theo phút → loại quái, tốc độ spawn, số lượng tối đa, sự kiện đặc biệt (vòng vây, boss, horde). Spawn ngoài tầm nhìn camera.

### 4.3 Combat
- `DamageInfo` struct: Amount, IsCrit, Source (skill), Knockback, Tags.
- `IDamageable.TakeDamage(in DamageInfo)` → raise event → damage number (pooled), hit flash, VFX.
- `StatusEffect` (Burn, Slow, Freeze, Poison...) với quy tắc stack (Refresh / Stack / Ignore).

### 4.4 Pickups
- XP gem pooled, nhiều màu theo giá trị; **gộp gem** khi vượt ngưỡng số lượng để giữ hiệu năng.
- Magnet theo stat Magnet, item hút toàn bộ gem, máu, **Chest** (boss/elite rơi) → trigger Evolution hoặc nâng cấp ngẫu nhiên.

### 4.5 UI (uGUI + TextMeshPro — đã có sẵn trong project)
- HUD: HP, XP bar, timer, level, số kill, icon 6 weapon + 6 passive kèm level.
- LevelUp Panel: 3 thẻ (icon, tên, "NEW"/"Lv 3 → 4", mô tả thay đổi), pause game khi hiện.
- Pause, GameOver/Results (damage thống kê theo từng skill).

### 4.6 Debug / Cheat (rất quan trọng khi phát triển skill)
- Cửa sổ Editor + phím tắt in-game: thêm skill bất kỳ, set level, spawn N quái, god mode, tua thời gian, bật hiển thị SpatialGrid & tầm skill.

---

## 5. ★ HỆ THỐNG SKILL — BẢN REVIEW CHI TIẾT

### 5.1 Mục tiêu thiết kế
1. **Thêm skill mới thuộc kiểu có sẵn = 0 dòng code** (chỉ tạo ScriptableObject).
2. **Thêm kiểu skill mới = 1 class nhỏ** (~50–100 dòng), không sửa code cũ (Open/Closed).
3. Tách bạch **Data (Definition)** – **Trạng thái runtime (Instance)** – **Logic (Behavior)**.
4. Mọi nâng cấp (level-up, passive, evolution, buff) đều quy về **StatModifier** → một công thức tính chung.

### 5.2 Sơ đồ kiến trúc

```
                ┌──────────────────────────── DATA (ScriptableObject) ─────────────────────────────┐
                │                                                                                   │
                │  SkillDefinition (abstract)                                                       │
                │   ├── id, displayName, icon, description, rarity/weight, tags[]                   │
                │   ├── maxLevel                                                                    │
                │   └── levels[]: SkillLevelEntry { description, List<SkillStatMod> }               │
                │        │                                                                          │
                │   ├── WeaponDefinition : SkillDefinition                                          │
                │   │     ├── baseStats: SkillStats (Damage, Cooldown, Area, Speed, Duration,       │
                │   │     │                          Amount, Pierce, Knockback, CritChance...)      │
                │   │     ├── [SerializeReference] behavior : SkillBehavior   ◄── chọn kiểu từ dropdown
                │   │     ├── [SerializeReference] targeting : ITargetingStrategy                   │
                │   │     ├── [SerializeReference] onHitEffects : List<HitEffect>                   │
                │   │     └── prefab / vfx / sfx                                                    │
                │   │                                                                               │
                │   └── PassiveDefinition : SkillDefinition                                         │
                │         └── mỗi level = List<StatModifier> lên PlayerStats (Might +10%...)        │
                │                                                                                   │
                │  EvolutionRecipe { baseWeapon (max lv), requiredPassive, result: WeaponDefinition }│
                │  SkillDatabase   { allSkills[], evolutions[], slotLimits }                        │
                └───────────────────────────────────────────────────────────────────────────────────┘
                                                   │ tạo ra
                                                   ▼
                ┌──────────────────────────── RUNTIME ──────────────────────────────────────────────┐
                │  SkillInventory (trên Player)                                                     │
                │   ├── weapons: List<WeaponInstance>  (tối đa 6)                                   │
                │   └── passives: List<PassiveInstance> (tối đa 6)                                  │
                │                                                                                   │
                │  WeaponInstance { definition, level, cooldownTimer, runtime behavior clone,       │
                │                   stats tính sẵn = base ⊕ level mods ⊕ player global mods }       │
                │                                                                                   │
                │  UpgradeOfferService  → sinh 3 lựa chọn khi lên cấp (weighted, theo slot & Luck)  │
                │  EvolutionService     → kiểm tra recipe khi mở rương                              │
                └───────────────────────────────────────────────────────────────────────────────────┘
```

### 5.3 Công thức chỉ số cuối của 1 weapon

```
FinalDamage   = (Base.Damage + ΣLevelFlat) × (1 + ΣLevel% ) × Player.Might
FinalCooldown =  Base.Cooldown × (1 + ΣLevel%) × Player.Cooldown          (Cooldown < 1 = nhanh hơn)
FinalArea     =  Base.Area     × ...         × Player.Area
FinalAmount   =  Base.Amount + ΣLevelFlat    + Player.Amount
... (tương tự cho Speed, Duration, Pierce)
```
- Chỉ số được **cache** và chỉ tính lại khi có event "stats dirty" (lên level skill, nhận passive, buff).
- Có thể bổ sung modifier **theo tag**: passive "Pyromancer: +20% Damage cho skill có tag `Fire`".

### 5.4 Behavior — các kiểu skill (archetype) có sẵn

```csharp
[Serializable]
public abstract class SkillBehavior {
    // Gọi mỗi frame bởi WeaponInstance
    public virtual void OnEquip(SkillContext ctx) {}
    public virtual void OnUnequip(SkillContext ctx) {}
    public virtual void OnStatsChanged(SkillContext ctx) {}
    public abstract void Tick(SkillContext ctx, float dt);   // tự quản lý cooldown/kích hoạt
}

public readonly struct SkillContext {
    public readonly Transform Owner;          // player
    public readonly WeaponInstance Instance;  // level, stats đã tính
    public readonly ITargetingStrategy Targeting;
    public readonly IReadOnlyList<HitEffect> OnHit;
    public readonly IServices Services;       // Pool, EnemyQuery (SpatialGrid), Audio
}
```

| Archetype (class) | Mô tả | Ví dụ skill (nội dung gốc) |
|---|---|---|
| `ProjectileBehavior` | Theo cooldown, bắn `Amount` viên tới mục tiêu từ Targeting, có Pierce, spread | **Arcane Bolt** (bắn quái gần nhất), **Frost Shard** (bắn theo hướng mặt, gây Slow) |
| `AuraBehavior` | Vùng liên tục quanh player, gây damage mỗi `tickInterval` | **Holy Ring** (aura đẩy lùi quái) |
| `OrbitBehavior` | `Amount` vật thể xoay quanh player trong `Duration`, nghỉ theo cooldown | **Spirit Blades** |
| `AreaStrikeBehavior` | Đánh xuống vị trí (ngẫu nhiên / quái đông nhất) sau delay | **Thunder Call** (sét đánh ngẫu nhiên) |
| `BoomerangBehavior` | Bay ra rồi quay về, đánh 2 lần | **Moon Glaive** |
| `ZoneBehavior` | Thả vùng tồn tại trên đất (lửa, độc) | **Ember Field** |
| `ChainBehavior` | Nảy giữa các quái `Pierce` lần | **Arc Lightning** |

### 5.5 Targeting Strategy (ghép tự do với behavior)

```csharp
public interface ITargetingStrategy {
    int GetTargets(in SkillContext ctx, Span<Vector3> results); // trả về số mục tiêu
}
// Có sẵn: NearestEnemy, RandomEnemyInRange, FacingDirection, RandomDirection,
//         DensestCluster, AroundOwner (chia đều 360°)
```

### 5.6 On-Hit Effects (ghép dạng list)

```csharp
[Serializable] public abstract class HitEffect {
    public abstract void Apply(in HitContext hit);   // hit.Target, hit.Damage, hit.Source...
}
// Có sẵn: DealDamage, Knockback, ApplyStatus(Burn/Slow/Freeze/Poison),
//         SpawnOnHit (nổ lan), Lifesteal, ChanceWrapper (x% kích hoạt effect con)
```

→ Ví dụ **Frost Shard** = `ProjectileBehavior` + `FacingDirection` + `[DealDamage, ApplyStatus(Slow 30%, 2s)]` — **không viết code mới**.

### 5.7 Dữ liệu level-up của skill (ví dụ Arcane Bolt)

| Level | Mô tả hiển thị trên thẻ | Modifier |
|---|---|---|
| 1 | Bắn 1 viên tới quái gần nhất | (base: Dmg 10, CD 1.2s, Amount 1, Pierce 1) |
| 2 | +1 viên | Amount +1 (Flat) |
| 3 | +5 sát thương | Damage +5 (Flat) |
| 4 | Hồi chiêu -10% | Cooldown -10% |
| 5 | +1 viên, +1 xuyên | Amount +1, Pierce +1 |
| 6 | +10 sát thương | Damage +10 |
| 7 | +1 viên | Amount +1 |
| 8 (MAX) | +20% sát thương | Damage +20% |

**Evolution:** Arcane Bolt (Lv 8) + passive **Focus Crystal** (Cooldown) → **Arcane Barrage** (bắn liên tục không cooldown, đạn tự tìm mục tiêu).

### 5.8 Passive mẫu

| Passive | Mỗi level | Max |
|---|---|---|
| Power Sigil (Might) | +10% damage | 5 |
| Focus Crystal (Cooldown) | -8% cooldown | 5 |
| Wide Lens (Area) | +10% area | 5 |
| Twin Core (Amount) | +1 projectile | 2 |
| Swift Boots (MoveSpeed) | +10% tốc độ | 5 |
| Iron Heart (MaxHP) | +20% HP | 5 |
| Lodestone (Magnet) | +25% bán kính hút | 5 |
| Stone Skin (Armor) | +1 giáp | 5 |

### 5.9 UpgradeOfferService — luật sinh 3 lựa chọn
1. Pool ứng viên = skill đang có chưa max + skill mới (nếu còn slot loại đó).
2. Random có trọng số (`weight` trong Definition, tăng theo Luck); không trùng trong 1 lần offer.
3. Luck cao → có cơ hội 4 lựa chọn.
4. Nếu tất cả đã max → offer vàng / hồi máu.
5. Logic **thuần C#** (không phụ thuộc MonoBehaviour) → có Unit Test.

### 5.10 Quy trình thêm skill mới (cho dev/designer)

**A. Skill thuộc archetype có sẵn (không code):**
1. `Create ▸ Game ▸ Skills ▸ Weapon Definition`
2. Chọn Behavior / Targeting / OnHit Effects từ dropdown (`[SerializeReference]` + custom drawer).
3. Điền base stats + bảng level, gán icon, prefab đạn/VFX.
4. Kéo vào `SkillDatabase` → bấm **Validate** (Editor tool kiểm tra thiếu icon, level rỗng, prefab null...).
5. Test nhanh bằng Cheat Window: "Add skill → Set level 8".

**B. Archetype mới (ví dụ "Summon"):**
1. Tạo `class SummonBehavior : SkillBehavior`, override `Tick`.
2. Field `[SerializeField]` tự hiện trong inspector của Definition.
3. Không cần sửa SkillInventory, UI, Upgrade, Evolution.

**C. Hiệu ứng mới (ví dụ "Bleed"):** tạo `StatusEffectDefinition` hoặc class `HitEffect` mới.

### 5.11 Editor tooling cho skill
- Custom Inspector hiển thị **bảng chỉ số cuối từ Lv1 → Max** (preview DPS ước tính).
- `SkillDatabase` Validator.
- Gizmo hiển thị tầm/area của skill trong Scene view.

### 5.12 Điểm cần bạn quyết định khi review
- [ ] Đồng ý mô hình **Archetype (Behavior) + Targeting + OnHit list** — hay muốn mỗi skill là 1 class riêng (đơn giản hơn nhưng khó mở rộng)?
- [ ] Số level tối đa mỗi weapon (đề xuất 8) và passive (đề xuất 5)?
- [ ] Giới hạn slot 6 + 6 có giữ không?
- [ ] Có cần **Reroll / Skip / Banish** khi chọn thẻ không?

---

## 6. Lộ trình triển khai (Milestones)

| Phase | Nội dung | Kết quả kiểm chứng |
|---|---|---|
| **0. Setup** | Thư mục, asmdef, packages (Cinemachine, Burst, Collections, Mathematics), Input Actions (Move, Pause), scene Boot/Game | Project compile sạch |
| **1. Core framework** | ServiceLocator, EventBus, PoolService, StateMachine, Stat system, Timer, WeightedRandom + EditMode tests | Test pass |
| **2. Player & World** | Di chuyển, camera isometric (Cinemachine), infinite ground, Health, PlayerStats | Đi lại được trên map |
| **3. Enemy** | EnemyDefinition, EnemyManager (Jobs/Burst), SpatialGrid, SpawnDirector + WaveTimeline, contact damage | 800 quái đuổi theo, ≥60 FPS |
| **4. Skill core** | Definition/Instance/Behavior, Targeting, HitEffect, damage pipeline, damage numbers; 4 weapon + 4 passive mẫu | Skill tự đánh, quái chết |
| **5. Progression** | XP gem, magnet, level-up, UpgradeOfferService, LevelUp UI, HUD | Vòng lặp chơi hoàn chỉnh |
| **6. Advanced skill** | Status effects, Evolution + Chest, thêm 3 archetype còn lại, tag modifiers | 1 evolution chạy được |
| **7. Game flow & polish** | Menu, Pause, GameOver/Results, Audio, VFX, boss | Chơi trọn 1 run 15 phút |
| **8. Tối ưu** | Profiling, gộp gem, VAT animation nếu cần, giới hạn VFX | 60 FPS ổn định ở peak |

Cheat/Debug window được làm song song từ Phase 3.

---

## 7. Câu hỏi còn mở
1. **Art**: dùng placeholder (primitive/low-poly) trước hay bạn đã có asset nhân vật/quái?
2. **Thời lượng run**: 15 phút hay 30 phút?
3. **UI**: uGUI + TMP (đề xuất, đã có trong project) hay UI Toolkit?
4. **Map**: mặt phẳng vô hạn (đề xuất) hay arena có biên?
5. Sau khi duyệt plan, bắt đầu code **Phase 0 + 1** luôn?
