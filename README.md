# Đồ Án 2D — Unity Project

Thư mục gốc của đồ án 2D sử dụng Unity & GitHub cho nhóm **4 thành viên** (chủ repo + 3 người được cấp quyền access).

## Cấu trúc thư mục

```text
DoAn2D_Unity/
├── UnityProject/          # Dự án Unity 2D (mở thư mục này bằng Unity Hub)
│   ├── Assets/
│   │   ├── Audio/         # Âm thanh (BGM, SFX)
│   │   ├── Prefabs/       # Prefabs tái sử dụng
│   │   ├── Scenes/        # Các Scene (SampleScene, MainMenu, Level...)
│   │   ├── Scripts/       # Mã nguồn C#
│   │   └── Sprites/       # Hình ảnh 2D, Tilemap, UI
│   ├── Packages/          # Danh sách package của Unity
│   └── ProjectSettings/   # Cấu hình project (đã bật 2D Mode & Force Text)
├── docs/
│   └── BaoCao_DoAn2D.md   # Báo cáo đồ án mẫu (placeholder)
├── GUIDE.md               # Hướng dẫn tạo repo GitHub, thêm 3 người & workflow nhóm
├── .gitignore             # Bỏ qua Library/, Temp/, Builds/, Logs/... của Unity
└── .gitattributes         # Chuẩn hóa YAML & file nhị phân cho Unity
```

## Phiên bản Unity
- **Unity Editor:** `2022.3.62f3` (LTS)
- Toàn bộ thành viên cần cài đúng phiên bản này để tránh xung đột file cấu hình.

## Bắt đầu nhanh
Xem hướng dẫn chi tiết từng bước trong [GUIDE.md](./GUIDE.md).
