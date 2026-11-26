---
name: editmode-testing
description: Cách viết và chạy EditMode test (Unity Test Framework/NUnit) cho logic thuần C# của game — Stat, StatModifier, Pool, WeightedRandom, UpgradeOfferService, Experience, EvolutionService. Dùng khi tạo/sửa logic thuần C# hoặc khi được yêu cầu viết/chạy test.
---

# EditMode Testing

## Cái gì phải có test
Bắt buộc với logic thuần C# trong: `Core/Stats`, `Core/Pooling`, `Core/Utils` (Timer, WeightedRandom), `Core/StateMachine`, `Gameplay/Skills` (tính chỉ số cuối, `UpgradeOfferService`, `EvolutionService`), `Gameplay/Player/Experience`.
Không cần test: MonoBehaviour vỏ mỏng, UI layout, VFX.

## Cấu trúc
- Thư mục `Assets/_Project/Tests/EditMode/`, asmdef `Game.Tests` (Editor only, reference `Game.Core`, `Game.Gameplay`, `UnityEngine.TestRunner`, `UnityEditor.TestRunner`, bật `nunit.framework.dll`).
- File `<ClassĐượcTest>Tests.cs`, namespace `Game.Tests.<Module>`.
- Tên test: `Method_Condition_ExpectedResult`, ví dụ `Value_FlatThenPercentAdd_AppliesInOrder`.

## Quy tắc
- Mẫu Arrange / Act / Assert; mỗi test kiểm một hành vi.
- Random luôn có **seed cố định** (`new System.Random(42)`) → kết quả tái lập.
- ScriptableObject trong test: `ScriptableObject.CreateInstance<T>()` và `Object.DestroyImmediate` trong `TearDown`.
- ServiceLocator: đăng ký mock ở `SetUp`, `Clear()` ở `TearDown`. Không phụ thuộc thứ tự chạy test.
- So sánh float bằng `Is.EqualTo(x).Within(1e-4f)`.
- Sửa bug → viết test tái hiện bug trước, rồi sửa.

## Chạy test
- Ưu tiên Unity MCP (`run_tests`, mode EditMode) hoặc skill `unity-cli`; nếu không có, chạy batchmode:
  `Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode-results.xml`
  (Editor phải đóng project khi chạy batchmode.)
- Báo lại số pass/fail và tên test fail kèm thông báo lỗi. Không báo "pass" nếu chưa chạy được.
