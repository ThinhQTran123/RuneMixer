---
name: agent-workflow
description: Quy trình làm việc bắt buộc cho mọi agent trong project Unity 3D Survivor-like — đọc GamePlan, xác định Phase, làm việc nhỏ gọn, kiểm chứng compile/test, báo cáo. Dùng ở đầu MỌI task trong project này.
---

# Quy trình làm việc của Agent

## 1. Trước khi làm
- Đọc `Docs/GamePlan.md` (ít nhất mục liên quan tới task). Đây là nguồn sự thật về kiến trúc.
- Xác định task thuộc **Phase** nào (mục 6 GamePlan). Không làm trước phần của Phase sau nếu Phase trước chưa xong, trừ khi người dùng yêu cầu.
- **Quyết định đã chốt, ghi đè GamePlan:** cơ chế spawn quái và map đã thay đổi → **không** dùng Jobs/Burst, **không** dùng SpatialGrid, bỏ mục tiêu "300–800 quái". Bỏ qua các phần GamePlan nhắc tới chúng (mục 2, 3, 4.2, Phase 3, Phase 8) và hỏi người dùng về cơ chế mới khi task liên quan tới spawn quái hoặc map.
- Kiểm tra mục **5.12 / 7 (câu hỏi còn mở)**: nếu task phụ thuộc vào một quyết định chưa chốt → hỏi người dùng, không tự đoán.
- Đọc code hiện có trong `Assets/_Project/` trước khi tạo class mới — tránh tạo trùng.

## 2. Trong khi làm
- Chỉ sửa trong `Assets/_Project/` (và `Packages/manifest.json` khi cần thêm package). **Không** sửa `Library/`, `Temp/`, `Logs/`, `*.csproj`, `*.sln`, `Assets/_ThirdParty/`, `Assets/TextMesh Pro/`.
- Không tự xoá/đổi tên asset có sẵn; khi đổi tên/di chuyển asset trong Unity phải giữ file `.meta` đi kèm (tốt nhất làm qua Editor/MCP).
- Làm theo các skill liên quan: `unity-csharp-standards`, `game-architecture`, `skill-system`, `editmode-testing`.
- Thay đổi nhỏ, tập trung đúng task; không refactor lan man.

## 3. Kiểm chứng (bắt buộc trước khi báo xong)
1. Project **compile sạch** — không error, không warning mới (kiểm tra Console qua Unity MCP nếu có, hoặc `unity-cli`).
2. Logic thuần C# có thay đổi → chạy EditMode tests liên quan và báo kết quả.
3. Thay đổi gameplay → mô tả cách test nhanh (Cheat Window / scene nào / bấm gì).

## 4. Báo cáo
- Liệt kê file tạo/sửa, quyết định thiết kế đã đưa ra, và những gì **chưa** kiểm chứng được.
- Nếu phát hiện GamePlan cần cập nhật (lệch thực tế) → đề xuất, không tự ý sửa GamePlan khi chưa được đồng ý.
- Không commit/push trừ khi người dùng yêu cầu.
