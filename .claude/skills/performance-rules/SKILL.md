---
name: performance-rules
description: Quy tắc hiệu năng cho code chạy mỗi frame — quái (≤ 40), đạn, SpellEntity, chain spell, VFX, damage number, UI HUD. Dùng khi viết Update/Tick, spawn object trong combat, hoặc code Rune Engine/CastQueue.
---

# Performance Rules

Mục tiêu: **60 FPS ổn định** trên PC ở thời điểm đông nhất (40 quái + chain spell + VFX).
Quy mô nhỏ (≤ 40 quái) → **không** dùng Jobs/Burst/SpatialGrid; ưu tiên code đơn giản, nhưng tuân thủ các luật sau.

## Spawn & bộ nhớ
- Mọi thứ sinh ra trong combat (quái, đạn, SpellEntity, VFX, damage number, pickup Gold) **đi qua Pool/Factory**. Cấm `Instantiate`/`Destroy` trong combat.
- Prewarm pool khi vào phòng (theo WaveSet + rune đang lắp), không trong lúc đánh.
- Không cấp phát trong hot path (Update/Tick/OnHit): không `new List<>`, LINQ, lambda capture, string concat, boxing (`enum` làm key Dictionary cần comparer), `foreach` trên interface gây alloc.
- Buffer tái sử dụng: `List<T>` field được `Clear()`, `Span<T>`/`stackalloc` cho kết quả targeting, `NonAlloc` API của Physics.
- Event struct raise bằng `in`; `SpellEventHub` không tạo object mỗi event.

## Update
- Ưu tiên một vòng lặp quản lý (EnemyRegistry/Spell manager) gọi `Tick(dt)` thay vì hàng trăm `Update()` riêng cho đạn/SpellEntity.
- Cache component ở `Awake`/`OnSpawn`; không `GetComponent` mỗi frame.
- Không `Camera.main` trong Update (cache), không `FindObjectOfType` (cấm hẳn).
- Targeting: duyệt `EnemyRegistry` qua `ITargetQuery` (so sánh `sqrMagnitude`, không `Vector3.Distance`). Không `Physics.OverlapSphere` mỗi frame cho mỗi spell — dùng query một lần mỗi cast.

## Rune Engine
- Cast đi qua `CastQueue`, ngân sách **32 cast/frame**; chain depth ≤ 4; ICD lane ≥ 0.2s. Không cast đệ quy trực tiếp từ handler event.
- `CastSpec` là struct/được pool; modifier sửa bằng `ref`.
- Giới hạn số SpellEntity sống đồng thời (mặc định 300) — vượt trần thì cast sau bị bỏ qua và log ở Chain debugger (Editor only).

## VFX / Audio / UI
- VFX pooled, có trần số lượng mỗi loại; tắt VFX phụ khi vượt trần.
- AudioService giới hạn số voice cùng clip (ví dụ 4) để chain spell không spam âm thanh.
- HUD chỉ cập nhật khi giá trị đổi (event), không set text mỗi frame. Damage number pooled, gộp số nhỏ nếu quá nhiều.

## Kiểm chứng
- Milestone có gameplay → qa chạy `diagnostics get_performance` khi đông nhất, báo frame time.
- Nghi vấn GC → Profiler (Deep Profile tắt), xem GC Alloc trong frame combat phải ≈ 0.
