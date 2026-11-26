---
name: game-architecture
description: Cách dùng và mở rộng các pattern nền của game — ServiceLocator + GameBootstrap, EventBus<T>, PoolService, StateMachine, Stat/StatModifier, UpdateManager, Factory. Dùng khi cần lấy dependency, giao tiếp giữa hệ thống, spawn object, thêm game state hoặc chỉ số.
---

# Kiến trúc nền (GamePlan mục 3)

## Chọn pattern nào?
| Cần gì | Dùng |
|---|---|
| Hệ thống A cần gọi hệ thống B (Pool, Audio, EnemyManager, SkillDatabase...) | `ServiceLocator.Get<IXxx>()` |
| A cần **thông báo** việc đã xảy ra, không quan tâm ai nghe (UI, Audio, Achievement) | `EventBus<TEvent>.Raise(...)` |
| Tạo/huỷ object lặp lại trong run | `PoolService` qua `Factory` |
| Luồng trạng thái (Menu/Playing/LevelUp/Pause/GameOver, AI boss) | `StateMachine<T>` + `IState` |
| Chỉ số có thể bị buff/passive/level thay đổi | `Stat` + `StatModifier` |
| Nhiều object cần update mỗi frame | `UpdateManager`/`ITickable` — không mỗi object một `Update()` |

## Service Locator
- Mọi service đăng ký **một lần** trong `GameBootstrap` (scene Boot). Không đăng ký rải rác.
- Đăng ký theo **interface** (`ServiceLocator.Register<IPoolService>(pool)`), lấy theo interface.
- Lấy service ở `Awake/Start/OnEquip` rồi cache — không gọi `Get<>` mỗi frame.
- Test: đăng ký mock trong `SetUp`, `ServiceLocator.Clear()` trong `TearDown`.

## Event Bus
- Event là `struct : IEvent`, chỉ chứa dữ liệu, đặt trong `Gameplay/.../Events` hoặc cạnh hệ thống phát ra.
- Tên ở thì quá khứ: `EnemyKilledEvent`, `PlayerLevelUpEvent`, `XpCollectedEvent`, `GameStateChangedEvent`.
- Raise bằng `in` để tránh copy. Handler không được throw; handler nặng thì đẩy sang frame sau.
- **Không** dùng EventBus cho lời gọi cần kết quả trả về → dùng service.
- Luôn unsubscribe (OnDisable / OnUnequip / Dispose) — event static sẽ giữ reference gây leak.

## Pool & Factory
- Object pooled implement `IPoolable { OnSpawn(); OnDespawn(); }` — reset toàn bộ trạng thái ở `OnDespawn`.
- Chỉ `EnemyFactory`/`ProjectileFactory`/... gọi Pool và init dữ liệu từ Definition; code khác gọi Factory.
- Prewarm pool khi load run, không trong lúc chơi.

## State Machine (Game Flow)
- State: `Boot → Menu → Playing ⇄ LevelUp / Pause → GameOver`.
- Pause/LevelUp dừng gameplay bằng cờ của UpdateManager/`Time.timeScale` theo cách GamePlan chốt — mọi hệ thống gameplay phải tôn trọng trạng thái này.
- Chuyển state luôn raise `GameStateChangedEvent`.

## Stat
- Công thức: `(Base + ΣFlat) × (1 + Σ%Add) × Π(1 + %Mult)`; giá trị cache, tính lại khi dirty.
- Mọi nguồn thay đổi (passive, level, evolution, buff) = **thêm StatModifier với `Source`**; gỡ bằng `RemoveAllFromSource(source)`.
- Không bao giờ ghi trực tiếp vào giá trị cuối.
