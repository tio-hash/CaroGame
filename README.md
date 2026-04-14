# 🎮 Caro Game (Gomoku) - WPF MVVM

Một tựa game Cờ Caro (Gomoku) 20x20 dành cho 2 người chơi trên cùng một máy, được xây dựng bằng C# WPF áp dụng kiến trúc MVVM (Model-View-ViewModel). Dự án bao gồm hệ thống quản lý tài khoản, tính điểm Elo, và lưu trữ lịch sử các ván đấu.

## ✨ Các tính năng chính

- **Hệ thống Tài khoản:** Đăng ký, đăng nhập an toàn với mật khẩu được mã hóa (BCrypt).
- **Hồ sơ Người chơi:** Theo dõi số trận Thắng/Thua/Hòa và điểm xếp hạng (Elo).
- **Gameplay:** Bàn cờ 20x20 mượt mà, thuật toán kiểm tra thắng/thua tự động (5 ô liên tiếp).
- **Lưu trữ Lịch sử:** Tự động lưu lại toàn bộ diễn biến của mọi ván cờ vào cơ sở dữ liệu.
- **Xem Lịch sử Đấu:** Cửa sổ riêng biệt cho phép người dùng xem lại danh sách các đối thủ đã gặp và kết quả.

## 🛠️ Công nghệ & Thư viện sử dụng

- **Ngôn ngữ:** C# (.NET)
- **UI Framework:** WPF (Windows Presentation Foundation)
- **Kiến trúc:** MVVM (Model-View-ViewModel)
- **Cơ sở dữ liệu:** SQLite (`Microsoft.Data.Sqlite`)
- **Thư viện khác:** - `CommunityToolkit.Mvvm` (Hỗ trợ ViewModel, ObservableObject, RelayCommand)
  - `BCrypt.Net-Next` (Bảo mật mật khẩu)

## 🚀 Hướng dẫn Cài đặt và Chạy dự án

### Yêu cầu hệ thống:
- Visual Studio 2022 (hoặc mới hơn) hỗ trợ workload **.NET desktop development**.

### Các bước chạy:
1. Clone dự án về máy:
   ```bash
   git clone [https://github.com/tio-hash/CaroGame.git](https://github.com/tio-hash/CaroGame.git)