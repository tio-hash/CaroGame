using CaroGame.Models;
using CaroGame.ViewModels;
using System.Windows;

namespace CaroGame.Views
{
    public partial class LoginView : Window
    {
        public Player LoggedInPlayer { get; set; }

        // Hàm tạo mặc định cho Player 1 (được gọi từ App.xaml.cs)
        public LoginView() : this(false)
        {
        }

        // Hàm tạo này dùng cho Player 2, nhận một cờ báo hiệu
        public LoginView(bool isForPlayer2)
        {
            InitializeComponent();
            // Truyền cờ isForPlayer2 vào LoginViewModel
            this.DataContext = new LoginViewModel(isForPlayer2);
        }

        private void RegisterHyperlink_Click(object sender, RoutedEventArgs e)
        {
            var registerView = new RegisterView();
            registerView.Show();
            this.Close();
        }
    }
}

