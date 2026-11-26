---
name: unity-csharp-standards
description: Quy chuẩn viết C# cho project Unity 6 này — đặt tên, namespace, asmdef, thư mục, SerializeField, SerializeReference, Input System, cấm Singleton/FindObjectOfType. Dùng mỗi khi tạo hoặc sửa file .cs.
---

# Quy chuẩn C# / Unity

## Thư mục & Assembly
| Thư mục | asmdef | Được phép reference |
|---|---|---|
| `Assets/_Project/Scripts/Core/` | `Game.Core` | Chỉ UnityEngine. **Không biết gì về gameplay.** |
| `Assets/_Project/Scripts/Gameplay/` | `Game.Gameplay` | `Game.Core`, Input System, AI Navigation, Cinemachine |
| `Assets/_Project/Scripts/UI/` | `Game.UI` | `Game.Core`, `Game.Gameplay`, uGUI, TMP |
| `Assets/_Project/Scripts/Editor/` | `Game.Editor` (Editor only) | tất cả |
| `Assets/_Project/Tests/EditMode/` | `Game.Tests` (Editor only) | tất cả |

- Không tạo reference vòng. Core **không bao giờ** reference Gameplay/UI.
- Namespace khớp assembly + thư mục: `Game.Core.Pooling`, `Game.Gameplay.Runes.Triggers`, `Game.Gameplay.Contracts`, `Game.UI.Hud`...
- ScriptableObject asset đặt ở `Assets/_Project/Data/<Loại>/` (ví dụ `Data/Runes/Skills/`, `Data/Enemies/`, `Data/Waves/`).

## Đặt tên
- Class/struct/method/property: `PascalCase`. Field private: `_camelCase`. Hằng: `PascalCase`.
- Interface: `IName`. Event struct: `XxxEvent` (thì quá khứ: `EnemyKilledEvent`, `RoomClearedEvent`).
- ScriptableObject dữ liệu: `XxxDefinition`; runtime state tương ứng: `XxxInstance`.
- Một class public / file, tên file = tên class.

## Quy tắc code
- Field inspector: `[SerializeField] private T _field;` — không dùng field `public` để hiện inspector.
- Đa hình trong data: `[SerializeReference]` (TriggerBehavior, SkillBehavior, RuneModifier, HitEffect) — class phải `[Serializable]`, có constructor không tham số.
- **Cấm**: Singleton tự chế (`static Instance`), `FindObjectOfType`/`FindFirstObjectByType`, `GameObject.Find`, `SendMessage` trong code gameplay. Lấy dependency qua `ServiceLocator` (xem `game-architecture`) hoặc inject qua inspector.
- Input: chỉ dùng **Input System** (`Assets/InputSystem_Actions.inputactions`), không dùng `UnityEngine.Input` cũ.
- UI: uGUI + TextMeshPro (`TMP_Text`), không dùng `UnityEngine.UI.Text`.
- Tách logic thuần C# (không kế thừa `MonoBehaviour`) khỏi lớp vỏ MonoBehaviour khi có thể → dễ test.
- Subscribe event ở `OnEnable`, unsubscribe ở `OnDisable` — luôn đi theo cặp.
- Dùng `[CreateAssetMenu(menuName = "Game/<Nhóm>/<Tên>")]` cho mọi ScriptableObject.
- Random trong gameplay: dùng `RunRandom` (seed) — không dùng `UnityEngine.Random` cho logic ảnh hưởng run (node map, thưởng, shop).
- Không để `Debug.Log` trong hot path; log debug bọc trong `[Conditional("UNITY_EDITOR")]` hoặc `#if UNITY_EDITOR`.
- Comment chỉ khi giải thích *tại sao*; ngôn ngữ comment: tiếng Việt hoặc tiếng Anh, thống nhất trong một file.
