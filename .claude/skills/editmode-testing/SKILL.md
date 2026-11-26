---
name: editmode-testing
description: Cách viết và chạy EditMode test (Unity Test Framework/NUnit) cho logic thuần C# của game — Stat, Pool, EventBus, StateMachine, WeightedRandom/RunRandom, CastPipeline, Trigger/chain, Resonance, WaveDirector, RewardService, NodeMapGenerator. Dùng khi tạo/sửa logic thuần C# hoặc khi được yêu cầu viết/chạy test.
---

# EditMode Testing

## Cái gì phải có test
| Module | Bắt buộc test |
|---|---|
| `Core/Stats` | Thứ tự Flat → %Add → %Mult, gỡ theo Source, dirty/cache |
| `Core/Pooling` | Get/Release, không trùng, OnSpawn/OnDespawn được gọi, prewarm |
| `Core/Events` | Subscribe/Raise/Unsubscribe, Clear |
| `Core/StateMachine` | Enter/Exit đúng thứ tự, không re-enter cùng state |
| `Core/Utils` | Timer, WeightedRandom, RunRandom (cùng seed → cùng kết quả) |
| `Gameplay/Runes` | CastPipeline (thứ tự modifier), chain depth ≤ 4, ICD lane, ngân sách 32 cast/frame, tag tương thích, Resonance |
| `Gameplay/Enemies` | WaveDirector: điều kiện clear, không vượt `maxAlive`, `delayAfter` |
| `Gameplay/Run` | NodeMapGenerator (seed, có đường tới Boss), RewardService (1/3, không trùng, theo element pool) |

Không cần test: MonoBehaviour vỏ mỏng, UI layout, VFX.

## Cấu trúc
- Thư mục `Assets/_Project/Tests/EditMode/<Module>/`, asmdef `Game.Tests` (Editor only, reference `Game.Core`, `Game.Gameplay`, `UnityEngine.TestRunner`, `UnityEditor.TestRunner`, `nunit.framework.dll`, define constraint `UNITY_INCLUDE_TESTS`).
- File `<ClassĐượcTest>Tests.cs`, namespace `Game.Tests.<Module>`.
- Tên test: `Method_Condition_ExpectedResult`, ví dụ `Value_FlatThenPercentAdd_AppliesInOrder`.

## Quy tắc
- Arrange / Act / Assert; mỗi test kiểm một hành vi.
- Random luôn có **seed cố định** → kết quả tái lập.
- Logic cần thời gian (Timer, WaveDirector, CastQueue) nhận `deltaTime` qua tham số `Tick(dt)` — không đọc `Time.deltaTime` trực tiếp → test được.
- ScriptableObject trong test: `ScriptableObject.CreateInstance<T>()` và `Object.DestroyImmediate` trong `TearDown`.
- ServiceLocator/EventBus: đăng ký mock ở `SetUp`, `Clear()` ở `TearDown`. Không phụ thuộc thứ tự chạy test.
- So sánh float: `Is.EqualTo(x).Within(1e-4f)`.
- Sửa bug → viết test tái hiện bug trước, rồi sửa.

## Chạy test (skill `unity-cli`)
- Editor đang mở: `unity --no-banner command test run --mode EditMode [--filter "Game.Tests.Core"] --result-only` (Orchestrator/qa chạy; agent code báo Orchestrator nếu vai trò không được chạy).
- Dự phòng khi Editor đóng: `Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode-results.xml`.
- Báo lại số pass/fail và tên test fail kèm thông báo lỗi. Không báo "pass" nếu chưa chạy được.
