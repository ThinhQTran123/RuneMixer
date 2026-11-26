---
name: unity-cli
description: Cách điều khiển Unity Editor đang mở bằng Unity CLI (unity.exe, package com.unity.pipeline) — compile và đọc lỗi, chạy EditMode test, tạo scene/folder/ScriptableObject, set field, thêm package, chạy playmode, giả lập phím, chụp Game view, đo hiệu năng. Dùng mỗi khi cần kiểm chứng compile/test hoặc thao tác với Editor.
---

# Unity CLI

CLI: `unity` (`C:\Users\Admin\AppData\Local\Unity\bin\unity.exe`). Editor **phải đang mở** project `F:\Unity Projects\TestSkills`.
Dạng lệnh: `unity --no-banner command <group> <cmd> --param value [--result-only]`
- `--result-only` → chỉ in JSON kết quả (dễ parse). Liệt kê lệnh: `unity --no-banner list`; xem tham số: `unity --no-banner command --query "<mô tả>" --detail full`.
- Đường dẫn "bare" resolve theo authoring root (`authoring get_root` → `Assets`). Dùng đường dẫn đầy đủ `Assets/_Project/...` cho chắc.

## Quyền theo vai trò
| Lệnh | Ai được chạy |
|---|---|
| `editor status`, `console status/get`, `script recompile/recompile_status`, `asset find/read_text`, `scene get_hierarchy`, `test list` | Mọi agent |
| `asset create_folder/create`, `component set_field`, `scene create/save`, `gameobject *`, `prefab *` | Agent sở hữu thư mục đích |
| `test run` | **Orchestrator / qa / reviewer** |
| `editor.playmode *`, `runtime *`, `capture *`, `diagnostics *` | **Orchestrator / qa** |
| `package add/remove/resolve`, `settings.* set`, `build.*` | **Chỉ Orchestrator** |

Editor dùng chung (cả Claude subagent lẫn Codex) → **mỗi lúc chỉ một lệnh nặng** (recompile, test, playmode). Không chạy `script eval` / `script run` để sửa project.

## 1. Compile & đọc lỗi (cổng bắt buộc)
```bash
unity --no-banner command script recompile --result-only
unity --no-banner command script recompile_status --result-only     # lặp tới khi completed | up_to_date
unity --no-banner command console status --result-only              # groundTruth.compilationFailed phải = false
unity --no-banner command console get --level error --tail 50 --result-only
```
- Chỉ quan tâm lỗi C# (`error CS....`, đường dẫn `Assets/_Project/...`). Lỗi render của Editor (`RenderPass`, `NextSubPass`, `EndRenderPass`, `BlitFinalToBackBuffer`) là có sẵn → bỏ qua.
- Muốn đọc sạch: `console clear` trước khi recompile (chỉ Orchestrator/qa).

## 2. EditMode test
```bash
unity --no-banner command test list --result-only
unity --no-banner command test run --mode EditMode --result-only                 # toàn bộ
unity --no-banner command test run --mode EditMode --filter "Game.Tests.Core" --result-only
unity --no-banner command test status --result-only                               # nếu chạy async
```
Báo lại số pass/fail + tên test fail + message. Không báo "pass" nếu chưa chạy được.

## 3. Asset / Scene / Data
```bash
unity --no-banner command asset create_folder --path Assets/_Project/Data/Runes --result-only
unity --no-banner command asset create --type Game.Gameplay.Runes.SkillRuneDefinition --path Assets/_Project/Data/Runes/Skills/EmberBolt.asset --result-only
unity --no-banner command component set_field --target "Assets/_Project/Data/Runes/Skills/EmberBolt.asset" --field _displayName --value "Ember Bolt" --result-only
unity --no-banner command scene create --path Assets/_Project/Scenes/Arena.unity --result-only
unity --no-banner command scene add_to_build --path Assets/_Project/Scenes/Boot.unity --enabled true --result-only
unity --no-banner command scene save --result-only
```
- File `.cs`: viết trực tiếp bằng tool sửa file rồi `script recompile`. Type mới chỉ dùng được (asset create / script attach) **sau** khi recompile xong.
- Field `[SerializeReference]` khó set bằng CLI → tạo asset qua menu/Editor script của `content-tools` nếu cần.

## 4. Package (Orchestrator)
```bash
unity --no-banner command package add --identifier com.unity.cinemachine --confirm true --wait true --result-only
unity --no-banner command package status --result-only
```
Sau đó chờ recompile (`script recompile_status`).

## 5. Playmode & QA (Orchestrator / qa)
```bash
unity --no-banner command scene open --path Assets/_Project/Scenes/Boot.unity --result-only
unity --no-banner command editor.playmode set_run_in_background --result-only   # để chạy khi Editor không focus
unity --no-banner command editor.playmode start --result-only
unity --no-banner command runtime simulate_key --key w --action press --result-only
unity --no-banner command runtime simulate_pointer --x 800 --y 400 --action move --result-only
unity --no-banner command capture game_view --save_path Logs/qa/m2_move.png --result-only
unity --no-banner command diagnostics get_performance --result-only
unity --no-banner command console get --level error --tail 50 --result-only
unity --no-banner command editor.playmode stop --result-only
```
- Ảnh QA lưu ở `Logs/qa/` (ngoài Assets, không bị import).
- Luôn `editor.playmode stop` khi xong, kể cả khi lỗi.
