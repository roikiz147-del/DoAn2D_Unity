# HƯỚNG DẪN SETUP GITHUB, THÊM 3 THÀNH VIÊN & LÀM VIỆC NHÓM UNITY 2D

> **Lưu ý về phiên bản Unity:** Trên máy hiện tại đang cài đặt **Unity `2022.3.62f3` (2022.3 LTS)** (Unity không có bản phát hành tên "2023 LTS" — sau 2022.3 LTS là Unity 6 LTS). Project trong `UnityProject/` đã được tạo bằng chính bản `2022.3.62f3` trên máy bạn và cấu hình sẵn **2D Mode** + **Force Text Serialization**.

---

## PHẦN 1: TẠO REPOSITORY TRÊN GITHUB VÀ ĐẨY CODE LÊN

Thư mục này đã được khởi tạo sẵn Git (`git init`) và commit ban đầu. Bạn chỉ cần tạo repo trên GitHub rồi push lên bằng **1 trong 2 cách** dưới đây:

### Cách A: Dùng GitHub CLI (`gh`) — Nhanh nhất (máy bạn đã đăng nhập sẵn `roikiz147-del`)

Mở PowerShell tại thư mục `DoAn2D_Unity` và chạy:

```powershell
# 1. Tạo repo PRIVATE trên GitHub và tự động push code lên
# (Thay "DoAn2D_Unity" bằng tên repo bạn muốn; đổi --private thành --public nếu muốn công khai)
gh repo create DoAn2D_Unity --private --source=. --remote=origin --push
```

### Cách B: Tạo thủ công trên Web GitHub.com

1. Truy cập https://github.com/new
2. Đặt **Repository name** (ví dụ: `DoAn2D_Unity`).
3. Chọn **Private** (khuyên dùng cho đồ án nhóm) hoặc **Public**.
4. **KHÔNG** tích chọn *"Add a README file"* hay *"Add .gitignore"* (vì thư mục local đã có sẵn).
5. Bấm **Create repository**, sau đó copy URL repo và chạy lệnh sau trong PowerShell tại thư mục `DoAn2D_Unity`:

```powershell
git branch -M main
git remote add origin https://github.com/roikiz147-del/DoAn2D_Unity.git
git push -u origin main
```

---

## PHẦN 2: THÊM 3 THÀNH VIÊN VÀO REPOSITORY (ACCESS)

Sau khi repo đã có trên GitHub, bạn mời thêm 3 thành viên vào làm **Collaborators** (có quyền `push` code):

### Cách A: Trên giao diện Web GitHub (Khuyên dùng)

1. Mở trang repo trên GitHub -> chọn tab **Settings** (góc trên bên phải).
2. Ở menu bên trái, chọn **Collaborators** (hoặc **Collaborators and teams**).
3. Bấm nút **Add people** (màu xanh).
4. Nhập **GitHub username** hoặc **email** của từng người trong 3 thành viên -> chọn quyền **Write** (hoặc mặc định Collaborator).
5. Lặp lại cho đủ 3 người.
6. **Quan trọng:** Nhắc 3 thành viên kiểm tra email (hoặc thông báo trên GitHub) và bấm **Accept invitation** để chính thức có quyền truy cập.

### Cách B: Dùng GitHub CLI (`gh`)

Thay `<username-1>`, `<username-2>`, `<username-3>` bằng GitHub username thật của 3 bạn kia:

```powershell
gh api -X PUT repos/roikiz147-del/DoAn2D_Unity/collaborators/<username-1> -f permission=push
gh api -X PUT repos/roikiz147-del/DoAn2D_Unity/collaborators/<username-2> -f permission=push
gh api -X PUT repos/roikiz147-del/DoAn2D_Unity/collaborators/<username-3> -f permission=push
```

---

## PHẦN 3: HƯỚNG DẪN CHO 3 THÀNH VIÊN CÒN LẠI KHI MỚI VÀO

Gửi 4 bước này cho 3 thành viên sau khi họ đã Accept invitation:

1. **Cài đúng phiên bản Unity:**
   - Mở **Unity Hub** -> cài đúng phiên bản **`2022.3.62f3`** (tất cả 4 người dùng chung 1 bản để không lỗi file `ProjectSettings`).
2. **Clone repository về máy:**
   ```powershell
   git clone https://github.com/roikiz147-del/DoAn2D_Unity.git
   ```
3. **Mở project bằng Unity Hub:**
   - Mở Unity Hub -> **Add** -> **Add project from disk**.
   - Chọn thư mục **`DoAn2D_Unity/UnityProject`** (chú ý: chọn thư mục con `UnityProject`, không phải thư mục gốc).
   - Lần đầu mở Unity sẽ tự tạo lại thư mục `Library/` mất khoảng 1–2 phút.
4. **Cấu hình Git trên máy cá nhân (nếu chưa từng cài):**
   ```powershell
   git config --global user.name "Ten Cua Ban"
   git config --global user.email "email_github@example.com"
   ```

---

## PHẦN 4: QUY TẮC LÀM VIỆC NHÓM ĐỂ KHÔNG BỊ CONFLICT UNITY

Unity rất dễ bị xung đột file `.unity` (Scene) nếu 2 người sửa cùng lúc. Nhóm nên tuân thủ 5 nguyên tắc sau:

1. **Không sửa cùng 1 Scene (`.unity`) cùng lúc:**
   - Mỗi người làm việc trên Scene riêng hoặc Prefab riêng (ví dụ: người làm `MainMenu.unity`, người làm `Level_01.unity`, người làm Prefab `Player.prefab`).
   - Khi cần sửa chung `SampleScene`, báo nhóm trên chat trước khi sửa và push sớm.
2. **Luôn commit kèm file `.meta`:**
   - Mỗi file/folder trong `Assets/` đều có 1 file `.meta` đi kèm. **Tuyệt đối không xóa hoặc bỏ qua file `.meta`**, nếu thiếu sẽ bị mất reference (Missing Script / Missing Sprite) trên máy người khác.
3. **Làm việc theo nhánh (Branch) cho từng tính năng:**
   ```powershell
   # Luôn kéo code mới nhất từ main trước khi tạo nhánh
   git checkout main
   git pull origin main

   # Tạo nhánh mới cho tính năng mình làm
   git checkout -b feat/player-movement

   # Sau khi làm xong, kiểm tra file thay đổi và commit
   git status
   git add .
   git commit -m "feat: them di chuyen co ban cho Player"
   git push -u origin feat/player-movement
   ```
4. **Tạo Pull Request (PR) trên GitHub:**
   - Lên GitHub bấm **Compare & pull request** -> nhờ 1 thành viên khác review nhanh rồi **Merge** vào `main`.
5. **Báo cáo đồ án:**
   - File báo cáo placeholder nằm ở [docs/BaoCao_DoAn2D.md](./docs/BaoCao_DoAn2D.md). Nhóm có thể cập nhật trực tiếp file này qua các tuần để cuối kỳ không bị dồn việc.
