---
name: skill-system
description: Hướng dẫn làm việc với Spell Engine / Rune system của game (Trigger/Skill/Modifier Rune, Lane, CastQueue, CastSpec pipeline, SpellEventHub, chain, Resonance, Weapon Lane, Hex mechanic). Dùng khi thêm/sửa rune, archetype skill, trigger, modifier, hit effect, status effect, resonance, vũ khí hero hoặc logic chain.
---

# Spell Engine / Rune System (GamePlan mục 3)

## Thuật ngữ
| Thuật ngữ | Ý nghĩa |
|---|---|
| **Rune** | Đơn vị lắp vào lane: `TriggerRune` (khi nào), `SkillRune` (làm gì), `ModifierRune` (biến đổi thế nào) |
| **Lane** | Một hàng slot: `[Trigger] → [Skill] → [Modifier × N]`. Auto ×3 (tới 5), Manual ×2 (Q/E), Weapon ×1 |
| **CastRequest** | Lệnh cast (lane, origin, target, chainDepth) đưa vào `CastQueue` |
| **CastSpec** | Bản chỉ số + cấu hình cuối của một cast, sau khi qua modifier/stat/resonance |
| **SpellEntity** | Object pooled sinh ra bởi cast (đạn, nova, vùng...), gắn `ISpellModule` |
| **SpellEventHub** | Observer theo player: Cast/Hit/Kill/Expire theo lane → trigger lane khác (chain) |

## Nguyên tắc bất biến
1. **Data – Instance – Behavior tách riêng**: `XxxRuneDefinition` (SO, read-only lúc chạy) · `RuneInstance` `{definition, tier}` (Flyweight) · behavior `[SerializeReference]` (logic).
2. **Không bao giờ ghi vào ScriptableObject lúc runtime.** Behavior có trạng thái phải được **clone** cho mỗi lane (`DeepClone` / factory method).
3. **Không cast đệ quy.** Trigger chỉ `CastQueue.Enqueue(...)`; queue xử lý theo frame, ngân sách 32 cast/frame.
4. **Chống loop:** `chainDepth` ≤ 4 (damage × 0.85^depth); ICD lane ≥ 0.2s; lane không trigger chính nó.
5. Modifier chỉ sửa `CastSpec` (bằng `ref`) hoặc gắn `ISpellModule` — không đụng trực tiếp vào behavior/entity của lane khác.
6. Mọi chỉ số đọc từ `CastSpec` đã tính sẵn — behavior không tự cộng stat hero/relic.
7. Open/Closed: thêm nội dung mới **không sửa** `SpellEngine`, `Lane`, `CastQueue`, UI, `RewardService`.
8. Weapon của hero = **Weapon Lane** dùng chung pipeline (trigger "auto-fire theo aim").

## Pipeline
```
Trigger thoả → CastQueue.Enqueue(CastRequest)
 → Lane.BuildSpec(): copy base SkillRune (theo tier) → foreach modifier (thứ tự slot) Modify(ref spec)
 → áp Hero stats + Relic + Resonance + 0.85^chainDepth
 → SkillBehavior.Execute(in spec, ctx) → SpellEntityFactory.Spawn + gắn ISpellModule
 → Hit/Kill/Expire → SpellEventHub.Raise → Trigger lane khác → CastQueue (chainDepth + 1)
```

## Quyết định nhanh: cần làm gì?
| Yêu cầu | Việc cần làm | Code mới? |
|---|---|---|
| Skill rune mới thuộc archetype có sẵn (Projectile/Nova/Strike/Zone/Orbit/Chain/Beam) | Tạo `SkillRuneDefinition`, chọn behavior, element, tag, chỉ số theo tier | **Không** |
| Modifier mới chỉ đổi chỉ số | `ModifierRuneDefinition` với `StatModifierRune` | **Không** |
| Trigger mới cùng loại (Interval khác thời gian...) | `TriggerRuneDefinition` dùng trigger có sẵn | **Không** |
| Archetype mới | `[Serializable] sealed class XxxSkill : SkillBehavior` | 1 class |
| Trigger mới | `[Serializable] sealed class XxxTrigger : TriggerBehavior` | 1 class |
| Modifier hình dạng mới | `: RuneModifier` (+ `ISpellModule` nếu cần hành vi runtime) | 1–2 class |
| Hiệu ứng khi trúng mới | `: HitEffect` hoặc `StatusEffectDefinition` | 0–1 class |
| Resonance mới | `ResonanceDefinition` (element, ngưỡng, hiệu ứng) | 0–1 class |
| Hero mới | `HeroDefinition` + `WeaponDefinition` + `IClassMechanic` | 1 class (mechanic) |

**Luôn thử làm bằng data trước**; chỉ viết code khi cái có sẵn thật sự không biểu diễn được.

## Checklist: Rune bằng data
- [ ] Tạo asset (`Create ▸ Game ▸ Runes ▸ …` hoặc Unity CLI) tại `Assets/_Project/Data/Runes/{Skills|Modifiers|Triggers}/`.
- [ ] `id` duy nhất (kebab-case, không đổi sau khi tạo), `displayName`, `icon`, `description` (có token như `{damage}`), `rarity`, `tags`, `element` (Skill).
- [ ] Bảng chỉ số đủ **3 tier**.
- [ ] Skill: chọn behavior + ít nhất `DealDamage` trong hit effects; prefab entity có `IPoolable`.
- [ ] Modifier: khai báo `requiredTags` (ví dụ Homing → `Projectile`).
- [ ] Thêm vào `RuneDatabase` → **Validate** không lỗi.
- [ ] Test bằng Cheat Window: lắp vào lane, xem Chain debugger.

## Checklist: class mới (Skill/Trigger/Modifier)
- [ ] `[Serializable] public sealed class`, constructor không tham số, đúng namespace `Game.Gameplay.Runes.{Skills|Triggers|Modifiers}`.
- [ ] Chỉ chứa **tham số cấu hình** `[SerializeField]`; trạng thái runtime khởi tạo trong `Bind/OnEquip` (vì là bản clone).
- [ ] Trigger: subscribe `SpellEventHub`/EventBus ở `Bind`, unsubscribe ở `Unbind`; chỉ gọi `ctx.Enqueue(...)`.
- [ ] Skill: lấy mục tiêu qua `ITargetQuery`, spawn qua Factory, áp hiệu ứng qua `spec.HitEffects` — không hardcode damage; raise Hit/Kill/Expire qua hub.
- [ ] Không cấp phát trong hot path (xem `performance-rules`).
- [ ] EditMode test cho logic thuần (xem `editmode-testing`).
- [ ] Ít nhất 1 asset mẫu dùng class mới.

## Hexwitch
- Weapon Hex Staff: mỗi hit đặt 1 Hex (max 5) lên quái.
- Spell từ **Manual lane** trúng quái có Hex → kích nổ: +15%/stack, xoá stack, raise `HexDetonatedEvent` → trigger `OnHexDetonated`.

## Nội dung gốc
Tên, icon, mô tả rune/hero/relic phải là **nội dung gốc** của project (Ember Bolt, Thunderfall, Frost Nova, Glacial Spike, Hexwitch...). Không sao chép tên/nội dung/art của game thương mại (kể cả Shardbreakers).
