---
name: skill-system
description: Hướng dẫn làm việc với hệ thống skill của game (Weapon/Passive Definition, SkillBehavior archetype, ITargetingStrategy, HitEffect, Evolution, UpgradeOfferService). Dùng khi thêm/sửa weapon, passive, archetype mới, targeting, hiệu ứng on-hit, status effect hoặc evolution.
---

# Hệ thống Skill (GamePlan mục 5)

## Nguyên tắc bất biến
1. **Data – Instance – Behavior tách riêng**: `XxxDefinition` (SO, read-only lúc chạy) · `WeaponInstance`/`PassiveInstance` (level, cooldown, stats đã tính) · `SkillBehavior` (logic).
2. **Không bao giờ ghi vào ScriptableObject lúc runtime.** Behavior `[SerializeReference]` phải được **clone** cho mỗi Instance.
3. Mọi nâng cấp quy về **StatModifier** → dùng chung công thức ở mục 5.3.
4. Open/Closed: thêm nội dung mới **không sửa** `SkillInventory`, UI, `UpgradeOfferService`, `EvolutionService`.

## Quyết định nhanh: cần làm gì?
| Yêu cầu | Việc cần làm | Code mới? |
|---|---|---|
| Skill mới giống kiểu có sẵn (bắn đạn, aura, orbit...) | Tạo `WeaponDefinition` asset, chọn Behavior/Targeting/HitEffects | **Không** |
| Passive mới | Tạo `PassiveDefinition`, mỗi level = list StatModifier | **Không** |
| Kiểu kích hoạt mới (Summon, Beam...) | Class mới `: SkillBehavior` | 1 class |
| Cách chọn mục tiêu mới | Class mới `: ITargetingStrategy` | 1 class |
| Hiệu ứng khi trúng mới (Bleed...) | `StatusEffectDefinition` hoặc class `: HitEffect` | 0–1 class |
| Evolution | `EvolutionRecipe` trong `SkillDatabase` + WeaponDefinition kết quả | **Không** |

**Luôn thử làm bằng data trước**; chỉ viết code khi archetype/targeting/effect hiện có thật sự không biểu diễn được.

## Checklist: thêm Weapon bằng data
- [ ] `Create ▸ Game ▸ Skills ▸ Weapon Definition` → lưu tại `Assets/_Project/Data/Skills/Weapons/`.
- [ ] `id` duy nhất (kebab-case, không đổi sau khi tạo), `displayName`, `icon`, `description`, `weight`, `tags`.
- [ ] `baseStats` đầy đủ; `levels[]` có đúng `maxLevel` entry, mỗi entry có mô tả hiển thị trên thẻ.
- [ ] Chọn Behavior + Targeting + OnHit (tối thiểu `DealDamage`).
- [ ] Prefab đạn/VFX có component `IPoolable`; SFX gán.
- [ ] Thêm vào `SkillDatabase` → bấm **Validate** → không lỗi.
- [ ] Test bằng Cheat Window: Add skill → Lv1 và Lv Max.

## Checklist: archetype mới (`SkillBehavior`)
- [ ] `[Serializable] public sealed class XxxBehavior : SkillBehavior` trong `Gameplay/Skills/Behaviors/`.
- [ ] Chỉ chứa **tham số cấu hình** dạng `[SerializeField]`; trạng thái runtime khởi tạo ở `OnEquip` (vì instance là bản clone).
- [ ] Đọc chỉ số từ `ctx.Instance` (đã tính sẵn) — không tự cộng Might/Area.
- [ ] Lấy mục tiêu qua `ctx.Targeting`, áp hiệu ứng qua `ctx.OnHit` — không hardcode damage.
- [ ] Spawn qua Pool/Factory; tìm quái qua service có sẵn trong `ctx.Services` — không tự quét scene (`FindObjectsByType`...).
- [ ] Dọn dẹp ở `OnUnequip` (trả object về pool, unsubscribe).
- [ ] `OnStatsChanged` cập nhật thứ phụ thuộc chỉ số (số orbit, bán kính aura...).
- [ ] Gizmo hiển thị tầm/area (Editor only).
- [ ] Tạo ít nhất 1 WeaponDefinition mẫu dùng archetype này.

## UpgradeOfferService
- Thuần C#, không MonoBehaviour, nhận `System.Random`/seed để test tái lập được.
- Luật ở GamePlan 5.9 — mọi thay đổi luật phải kèm EditMode test (xem `editmode-testing`).

## Nội dung gốc
Tên, icon, mô tả skill phải là **nội dung gốc** của project (như Arcane Bolt, Frost Shard...). Không sao chép tên/skill/art của game thương mại có sẵn.
