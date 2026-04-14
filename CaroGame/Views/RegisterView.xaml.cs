using CaroGame.ViewModels;
using System.Windows;

namespace CaroGame.Views
{
    public partial class RegisterView : Window
    {
        public RegisterView()
        {
            InitializeComponent();
            this.DataContext = new RegisterViewModel();
        }

        private void LoginHyperlink_Click(object sender, RoutedEventArgs e)
        {
            var loginView = new LoginView();
            loginView.Show();
            this.Close();
        }
    }
}

