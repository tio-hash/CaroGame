using CaroGame.Models;
using CaroGame.Services;
using CaroGame.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CaroGame.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        // Cờ để xác định đây là đăng nhập cho Player 2
        private readonly bool _isForPlayer2Login;

        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand OfflinePlayCommand { get; }

        // Hàm tạo đã được sửa, mặc định là false
        public LoginViewModel(bool isForPlayer2 = false)
        {
            _databaseService = new DatabaseService();
            _isForPlayer2Login = isForPlayer2; // Lưu cờ lại
            LoginCommand = new RelayCommand<Window>(Login);
            OfflinePlayCommand = new RelayCommand<Window>(OfflinePlay);
        }

        // Phương thức Login đã được sửa logic
        private void Login(Window window)
        {
            var passwordBox = (window as LoginView)?.PasswordInput;
            if (passwordBox == null) return;
            string password = passwordBox.Password;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return;
            }

            Player player = _databaseService.AuthenticatePlayer(Username, password);
            if (player != null)
            {
                ErrorMessage = string.Empty;

                // Logic mới: Nếu đây là cửa sổ đăng nhập cho Player 2
                if (_isForPlayer2Login)
                {
                    // 1. Gán người chơi đã đăng nhập vào thuộc tính của View
                    (window as LoginView).LoggedInPlayer = player;
                    // 2. SỬA LỖI QUAN TRỌNG: Đặt DialogResult = true để báo hiệu đăng nhập thành công
                    (window as LoginView).DialogResult = true;
                    // 3. Đóng cửa sổ Player 2
                    window.Close();
                }
                // Ngược lại, đây là cửa sổ đăng nhập cho Player 1 (luồng cũ)
                else
                {
                    var result = MessageBox.Show("Bạn muốn chơi với Máy?", "Chọn chế độ", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                    if (result == MessageBoxResult.Yes) // Chơi với Máy
                    {
                        var botPlayer = _databaseService.GetBotPlayer();
                        if (botPlayer == null)
                        {
                            ErrorMessage = "Lỗi: Không tìm thấy tài khoản khách. Vui lòng khởi động lại ứng dụng.";
                            return;
                        }
                        var gameView = new GameView(player, botPlayer);
                        gameView.Show();
                        window.Close();
                    }
                    else if (result == MessageBoxResult.No) // Chơi 2 người
                    {
                        // Sửa dòng này: Truyền 'true' vào hàm tạo
                        var loginView2 = new LoginView(true); // Báo cho cửa sổ mới biết đây là Player 2

                        if (loginView2.ShowDialog() == true) // Bây giờ ShowDialog sẽ trả về true
                        {
                            var player2 = (loginView2 as LoginView)?.LoggedInPlayer;
                            if (player2 != null && player.Id != player2.Id)
                            {
                                var gameView = new GameView(player, player2);
                                gameView.Show();
                                window.Close();
                            }
                            // Thêm xử lý lỗi (nếu người 1 và 2 trùng nhau)
                            else if (player2 != null && player.Id == player2.Id)
                            {
                                ErrorMessage = "Không thể chơi với chính mình. Vui lòng chọn tài khoản khác.";
                                // Giữ cửa sổ Player 1 mở để họ chọn lại
                            }
                        }
                        // Nếu loginView2.ShowDialog() trả về false (người dùng tắt cửa sổ P2)
                        // Không làm gì cả, giữ Player 1 ở màn hình đăng nhập.
                    }
                }
            }
            else
            {
                ErrorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác.";
            }
        }

        private void OfflinePlay(Window window)
        {
            var player1 = new Player { Id = 0, Username = "Người chơi 1", Elo = 1200 };
            var player2 = new Player { Id = 0, Username = "Người chơi 2", Elo = 1200 };

            var gameView = new GameView(player1, player2);
            gameView.Show();
            window?.Close();
        }
    }
}

