# BÁO CÁO ĐỒ ÁN 2D (PLACEHOLDER)

> **Lưu ý:** Đây là bản báo cáo mẫu (placeholder). Nhóm hãy thay thế các nội dung trong dấu `[...]` bằng thông tin thực tế của đồ án sau khi chốt ý tưởng và triển khai.

---

## THÔNG TIN CHUNG

- **Tên đề tài:** `[Tên game / ứng dụng 2D]`
- **Môn học / Học phần:** `[Tên môn học - Mã học phần]`
- **Giảng viên hướng dẫn:** `[Họ tên GVHD]`
- **Engine sử dụng:** Unity 2022.3 LTS (`2022.3.62f3`) — Template 2D
- **Repository GitHub:** `[Link GitHub repo của nhóm]`

### Thành viên nhóm (4 người)

| STT | Họ và tên | MSSV | GitHub Username | Vai trò dự kiến |
| :-: | :--- | :--- | :--- | :--- |
| 1 | `[Thành viên 1 - Nhóm trưởng]` | `[MSSV]` | `roikiz147-del` | `[VD: Core Gameplay / Git Lead]` |
| 2 | `[Thành viên 2]` | `[MSSV]` | `[username-2]` | `[VD: Level Design / Physics 2D]` |
| 3 | `[Thành viên 3]` | `[MSSV]` | `[username-3]` | `[VD: UI / Audio / VFX]` |
| 4 | `[Thành viên 4]` | `[MSSV]` | `[username-4]` | `[VD: Art / Animation / Testing]` |

---

## CHƯƠNG 1: GIỚI THIỆU ĐỀ TÀI

### 1.1. Lý do chọn đề tài
`[Mô tả ngắn gọn lý do nhóm chọn làm đồ án 2D này, cảm hứng từ game/sản phẩm nào, vấn đề hoặc trải nghiệm muốn mang lại cho người chơi.]`

### 1.2. Mục tiêu đề tài
- `[Mục tiêu 1: Xây dựng gameplay 2D hoàn chỉnh với các cơ chế chính...]`
- `[Mục tiêu 2: Thiết kế hệ thống màn chơi, UI/UX, âm thanh...]`
- `[Mục tiêu 3: Đóng gói bản build chạy ổn định trên Windows / WebGL / Mobile...]`

### 1.3. Phạm vi thực hiện
- **Thể loại:** `[Platformer / Top-down / Roguelike / Puzzle / Visual Novel...]`
- **Nền tảng mục tiêu:** `[PC (Windows) / Android / WebGL]`
- **Giới hạn:** `[Số lượng màn chơi, tính năng cốt lõi trong thời gian làm đồ án]`

---

## CHƯƠNG 2: CƠ SỞ LÝ THUYẾT & CÔNG NGHỆ

### 2.1. Unity Engine (2D)
- **Phiên bản:** Unity `2022.3.62f3` (LTS)
- **Các thành phần chính sử dụng:**
  - `[Tilemap / 2D Sprite / Animator]`
  - `[Physics 2D (Rigidbody2D, Collider2D)]`
  - `[Unity UI (Canvas, TextMeshPro)]`
  - `[AudioSource / AudioMixer]`

### 2.2. Ngôn ngữ lập trình C#
- `[Áp dụng OOP, ScriptableObject, Observer/Event hoặc State Machine để quản lý nhân vật và game flow.]`

### 2.3. Quản lý mã nguồn với Git & GitHub
- Nhóm sử dụng GitHub để đồng bộ code và tài nguyên giữa 4 thành viên.
- Quy trình làm việc nhánh (branch) và Pull Request được mô tả chi tiết trong [GUIDE.md](../GUIDE.md).

---

## CHƯƠNG 3: PHÂN TÍCH & THIẾT KẾ HỆ THỐNG

### 3.1. Vòng lặp gameplay (Gameplay Loop)
`[Mô tả luồng chơi chính: Start -> Vào màn -> Thu thập / Chiến đấu / Giải đố -> Qua màn / Game Over -> Restart.]`

### 3.2. Kiến trúc thư mục & Script
```text
UnityProject/Assets/
├── Audio/        # Nhạc nền (BGM) và hiệu ứng âm thanh (SFX)
├── Prefabs/      # Các đối tượng tái sử dụng (Player, Enemy, Bullet, Item...)
├── Scenes/       # MainMenu, Level_01, Level_02, GameOver...
├── Scripts/      # Mã nguồn C# (Player, Enemy, Managers, UI...)
└── Sprites/      # Hình ảnh 2D, Tilemap, Sprite Sheet, UI icons
```

### 3.3. Thiết kế màn chơi & Giao diện (UI)
- `[Chèn wireframe / mockup / sơ đồ màn chơi tại đây]`

---

## CHƯƠNG 4: HIỆN THỰC & KIỂM THỬ

### 4.1. Các chức năng đã hoàn thành
- [ ] `[Chức năng 1: Di chuyển nhân vật 2D, nhảy, va chạm]`
- [ ] `[Chức năng 2: Hệ thống kẻ địch / chướng ngại vật]`
- [ ] `[Chức năng 3: Menu, Pause, Âm thanh, Lưu điểm]`
- [ ] `[Chức năng 4: Build sản phẩm hoàn chỉnh]`

### 4.2. Hình ảnh minh họa
`[Chèn ảnh chụp màn hình game trong quá trình chạy thử nghiệm]`

### 4.3. Kiểm thử (Testing)
| STT | Kịch bản kiểm thử | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| :-: | :--- | :--- | :--- | :--- |
| 1 | `[VD: Nhân vật chạm đất và nhảy]` | `[Nhảy đúng độ cao, không xuyên sàn]` | `[Đạt / Chưa đạt]` | `[TODO]` |
| 2 | `[VD: Va chạm vật phẩm / kẻ địch]` | `[Cộng điểm / Trừ máu đúng]` | `[Đạt / Chưa đạt]` | `[TODO]` |

---

## CHƯƠNG 5: KẾT LUẬN & HƯỚNG PHÁT TRIỂN

### 5.1. Kết quả đạt được
`[Tổng kết những gì nhóm đã hoàn thành so với mục tiêu ban đầu.]`

### 5.2. Hạn chế còn tồn tại
`[Những điểm chưa kịp tối ưu hoặc lỗi nhỏ còn tồn đọng.]`

### 5.3. Hướng phát triển
`[Thêm màn chơi mới, thêm boss, hỗ trợ lưu tiến trình, port sang nền tảng khác...]`

---

## TÀI LIỆU THAM KHẢO
1. Unity Technologies — *Unity User Manual 2022.3 LTS*: https://docs.unity3d.com/2022.3/Documentation/Manual/
2. GitHub Docs — *Collaborating with pull requests*: https://docs.github.com/
