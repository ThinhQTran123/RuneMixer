---
name: game-architecture
description: Cách dùng và mở rộng các pattern nền của game — ServiceLocator + GameBootstrap, EventBus<T>, PoolService/Factory, StateMachine (game flow, AI boss), Stat/StatModifier, EnemyRegistry/ITargetQuery, Contracts dùng chung. Dùng khi cần lấy dependency, giao tiếp giữa hệ thống, spawn object, thêm game state hoặc chỉ số.
---

# Kiến trúc nền (GamePlan mục 4)

## Chọn pattern nào?
| Cần gì | Dùng |
|---|---|
| Hệ thống A cần gọi hệ thống B (Pool, Audio, EnemyRegistry, RuneDatabase, RunDirector...) | `ServiceLocator.Get<IXxx>()` |
| A cần **thông báo toàn cục** việc đã xảy ra (UI, Audio, thống kê) | `EventBus<TEvent>.Raise(in e)` |
| Sự kiện **của spell trong một player** (Cast/Hit/Kill/Expire theo lane) | `SpellEventHub` (scoped, xem `skill-system`) — không dùng EventBus toàn cục |
| Tạo/huỷ object lặp lại trong run | `PoolService` qua Factory |
| Luồng trạng thái (game flow, AI boss) | `StateMachine<TContext>` + `IState` |
| Chỉ số có thể bị Relic/Resonance/buff thay đổi | `Stat` + `StatModifier` |
| Tìm quái gần nhất / trong bán kính | `ITargetQuery` (impl duyệt `EnemyRegistry`, ≤ 40 quái) |
| Random ảnh hưởng run (map, thưởng, shop) | `RunRandom` (seed) |

## Contracts (`Gameplay/Contracts/`, Orchestrator sở hữu)
`IDamageable`, `DamageInfo`, `ElementType` (Fire/Ice/Lightning/Physical), `ITargetQuery`, `IStatusReceiver`, event struct dùng chung. Các module (Combat, Runes, Run) chỉ phụ thuộc nhau **qua Contracts**. Muốn đổi → đề xuất Orchestrator.

## Service Locator
- Mọi service đăng ký **một lần** trong `GameBootstrap` (scene Boot). Không đăng ký rải rác.
- Đăng ký theo **interface** (`ServiceLocator.Register<IPoolService>(pool)`), lấy theo interface.
- Lấy service ở `Awake/Start/OnEquip` rồi cache — không gọi `Get<>` mỗi frame.
- Test: đăng ký mock trong `SetUp`, `ServiceLocator.Clear()` trong `TearDown`.

## Event Bus
- Event là `struct : IEvent`, chỉ chứa dữ liệu. Event dùng chung giữa module đặt ở `Contracts/Events/`.
- Tên ở thì quá khứ: `EnemyKilledEvent`, `PlayerDamagedEvent`, `RoomClearedEvent`, `WaveStartedEvent`, `HexDetonatedEvent`, `GameStateChangedEvent`.
- Raise bằng `in`. Handler không được throw; handler nặng thì đẩy sang frame sau.
- **Không** dùng EventBus cho lời gọi cần kết quả trả về → dùng service.
- Luôn unsubscribe (OnDisable / Dispose) — event static giữ reference gây leak. `EventBus<T>.Clear()` khi kết thúc run/test.

## Pool & Factory
- Object pooled implement `IPoolable { OnSpawn(); OnDespawn(); }` — reset toàn bộ trạng thái ở `OnDespawn`.
- Chỉ Factory (`EnemyFactory`, `SpellEntityFactory`, `VfxFactory`...) gọi Pool và init từ Definition; code khác gọi Factory.
- Prewarm khi vào phòng, không trong lúc chơi.

## State Machine — Game Flow
```
Boot → MainMenu → HeroSelect → NodeMap ⇄ Room(Combat | Elite | Shop | Forge | Alchemist | Camp | Boss) → RunEnd
                                   (Pause chồng lên NodeMap/Room)
```
- Room combat có state con: `WaveIntro → WaveActive → WaveRest → … → Cleared → Reward`.
- Pause dừng gameplay bằng `Time.timeScale = 0` + cờ `IsGameplayPaused`; mọi hệ thống gameplay phải tôn trọng.
- Chuyển state luôn raise `GameStateChangedEvent`.

## Stat
- Công thức: `(Base + ΣFlat) × (1 + Σ%Add) × Π(1 + %Mult)`; giá trị cache, tính lại khi dirty.
- Mọi nguồn thay đổi (Relic, Resonance, buff, Camp) = **thêm StatModifier có `Source`**; gỡ bằng `RemoveAllFromSource(source)`.
- Không bao giờ ghi trực tiếp vào giá trị cuối.
