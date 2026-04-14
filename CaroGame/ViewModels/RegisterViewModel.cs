using CaroGame.Services;
using CaroGame.Views; // Thêm using này
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CaroGame.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private string _username;
        public string Username { get => _username; set { _username = value; OnPropertyChanged(); } }
        private string _email;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }
        private string _errorMessage;
        public string ErrorMessage { get => _errorMessage; set { _errorMessage = value; OnPropertyChanged(); } }
        public ICommand RegisterCommand { get; }

        public RegisterViewModel()
        {
            _databaseService = new DatabaseService();
            RegisterCommand = new RelayCommand<object>(Register);
        }

        private void Register(object parameter)
        {
            var window = parameter as Window;
            if (window == null) return;
            var passwordBox = window.FindName("PasswordBox") as PasswordBox;
            var confirmPasswordBox = window.FindName("ConfirmPasswordBox") as PasswordBox;
            string password = passwordBox.Password;
            string confirmPassword = confirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Tên đăng nhập và mật khẩu không được để trống."; return;
            }
            if (password != confirmPassword)
            {
                ErrorMessage = "Mật khẩu xác nhận không khớp."; return;
            }
            if (_databaseService.IsUsernameExists(Username))
            {
                ErrorMessage = "Tên đăng nhập đã tồn tại."; return;
            }
            _databaseService.CreatePlayer(Username, Email, password);
            MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.");

            // Sửa lỗi: Mở lại cửa sổ Đăng nhập trước khi đóng cửa sổ hiện tại
            var loginView = new LoginView();
            loginView.Show();
            window.Close();
        }
    }
}

