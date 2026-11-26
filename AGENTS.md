# AGENTS.md

Project: **3D Survivor-like** — Unity 6000.3 · URP · Input System · PC.
Kế hoạch & kiến trúc: [`Docs/GamePlan.md`](Docs/GamePlan.md).

Skill nằm ở [`.claude/skills/`](.claude/skills/README.md) (`.agents/skills/` là junction trỏ tới cùng thư mục).
Mỗi skill là một thư mục có `SKILL.md`. **Khi task khớp cột "Khi nào dùng", mở và làm theo `SKILL.md` đó trước khi bắt tay vào làm.**

## 1. Skill riêng của project — bắt buộc

| Skill | Khi nào dùng |
|---|---|
| [`agent-workflow`](.claude/skills/agent-workflow/SKILL.md) | **Luôn luôn — đọc đầu tiên** |
| [`unity-csharp-standards`](.claude/skills/unity-csharp-standards/SKILL.md) | Viết/sửa file C# |
| [`game-architecture`](.claude/skills/game-architecture/SKILL.md) | Service, Event, Pool, StateMachine, Stat |
| [`skill-system`](.claude/skills/skill-system/SKILL.md) | Weapon, passive, archetype, targeting, hit effect, evolution |
| [`editmode-testing`](.claude/skills/editmode-testing/SKILL.md) | Viết/chạy test logic thuần C# |

## 2. Skill Unity chính thức (Unity Technologies)

Nếu một skill Unity mâu thuẫn với skill riêng của project hoặc `Docs/GamePlan.md` → **skill riêng của project thắng**.

### Editor, CLI & package
| Skill | Khi nào dùng |
|---|---|
| [`unity-cli`](.claude/skills/unity-cli/SKILL.md) | Chạy lệnh `unity`: điều khiển Editor đang mở, chạy C#, build, **chạy test**, quản lý Editor/project/license |
| [`unity-package-management`](.claude/skills/unity-package-management/SKILL.md) | Thêm/xoá/nâng cấp package UPM, kiểm tra ID & version |
| [`generate-editor-search-query`](.claude/skills/generate-editor-search-query/SKILL.md) | Tìm asset, GameObject, component, reference trong Editor |
| [`new-unity-project`](.claude/skills/new-unity-project/SKILL.md) | Tạo project/prototype Unity mới |
| [`build-gtk`](.claude/skills/build-gtk/SKILL.md) | Tool Editor dạng node graph bằng Graph Toolkit (Unity 6.6+) |

### UI
| Skill | Khi nào dùng |
|---|---|
| [`ui`](.claude/skills/ui/SKILL.md) | **Đọc trước mọi code UI** — chọn UI Toolkit / uGUI / IMGUI |
| [`ui-ugui`](.claude/skills/ui-ugui/SKILL.md) | Canvas, RectTransform, Layout Group, prefab UI (HUD, LevelUp panel) |
| [`ui-uitk`](.claude/skills/ui-uitk/SKILL.md) | UI Toolkit: UXML, USS, UIDocument, PanelSettings |
| [`ui-imgui`](.claude/skills/ui-imgui/SKILL.md) | EditorWindow, custom Inspector, PropertyDrawer (Cheat Window, Validator) |
| [`optimize-text-mesh-pro`](.claude/skills/optimize-text-mesh-pro/SKILL.md) | Font TMP, fallback atlas, SDF, hiệu năng text, tiếng Việt/CJK |
| [`localization`](.claude/skills/localization/SKILL.md) | Thêm ngôn ngữ, String/Asset Table |

### Rendering (URP)
| Skill | Khi nào dùng |
|---|---|
| [`urp-postprocessing`](.claude/skills/urp-postprocessing/SKILL.md) | Bloom, tonemapping, color, DoF, vignette, Volume |
| [`validate-urp-render-graph-renderer-feature`](.claude/skills/validate-urp-render-graph-renderer-feature/SKILL.md) | Review ScriptableRendererFeature dùng Render Graph |
| [`shader-graph-create-custom-node`](.claude/skills/shader-graph-create-custom-node/SKILL.md) | Tạo custom node Shader Graph từ HLSL |
| [`migrate-birp-to-urp`](.claude/skills/migrate-birp-to-urp/SKILL.md) | Chuyển asset/shader Built-in sang URP |
| [`asset-transformer-toolkit`](.claude/skills/asset-transformer-toolkit/SKILL.md) | Import model 3D/point cloud bằng Pixyz, RuleSet, LOD |

### Gameplay, physics & navigation
| Skill | Khi nào dùng |
|---|---|
| [`craft-game-floors`](.claude/skills/craft-game-floors/SKILL.md) | Art style, ánh sáng, game feel/juice, âm thanh, menu, save, polish |
| [`physics-3d-collision`](.claude/skills/physics-3d-collision/SKILL.md) | Collision/trigger 3D không chạy, xuyên vật, raycast trượt |
| [`initialize-ai-navigation`](.claude/skills/initialize-ai-navigation/SKILL.md) | NavMesh, NavMeshAgent, obstacle, pathfinding |

### Audio
| Skill | Khi nào dùng |
|---|---|
| [`audio-setup-mixers`](.claude/skills/audio-setup-mixers/SKILL.md) | Gán Audio Source vào Audio Mixer Group |
| [`optimize-audio`](.claude/skills/optimize-audio/SKILL.md) | Giảm bộ nhớ/CPU audio, Load Type, codec, sample rate |

### 2D (ít dùng — project là 3D)
| Skill | Khi nào dùng |
|---|---|
| [`2d-pixel-perfect`](.claude/skills/2d-pixel-perfect/SKILL.md) | Pixel art bị mờ/rung, PixelPerfectCamera |
| [`create-2d-physics`](.claude/skills/create-2d-physics/SKILL.md) | Physics 2D |
| [`create-tile-palette-or-rule-tiles`](.claude/skills/create-tile-palette-or-rule-tiles/SKILL.md) | Tile palette, rule tile |
| [`manage-sprite-atlas`](.claude/skills/manage-sprite-atlas/SKILL.md) | Tạo/tối ưu SpriteAtlas (cả icon UI) |
| [`sprite-editor`](.claude/skills/sprite-editor/SKILL.md) | Cắt sprite sheet, pivot, border |
| [`sprite-segment-3x3grid`](.claude/skills/sprite-segment-3x3grid/SKILL.md) | Phân tích sprite theo lưới 3x3 |

### Online, dịch vụ & kiếm tiền (ngoài phạm vi hiện tại — chỉ dùng khi được yêu cầu)
| Skill | Khi nào dùng |
|---|---|
| [`build-live-game`](.claude/skills/build-live-game/SKILL.md) | Backend Unity Gaming Services: cloud save, leaderboard, remote config |
| [`setup-multiplayer-services`](.claude/skills/setup-multiplayer-services/SKILL.md) | Multiplayer real-time, lobby, matchmaking |
| [`setup-vivox-voice-chat`](.claude/skills/setup-vivox-voice-chat/SKILL.md) | Voice/text chat Vivox |
| [`implement-in-app-purchases`](.claude/skills/implement-in-app-purchases/SKILL.md) | Mua hàng trong game (IAP) |
| [`levelplay-unity-integration`](.claude/skills/levelplay-unity-integration/SKILL.md) | Quảng cáo LevelPlay |
| [`optimize-web`](.claude/skills/optimize-web/SKILL.md) | Build WebGL/WebGPU |
