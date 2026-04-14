using CaroGame.Services;
using CaroGame.Views;
using System.Windows;

namespace CaroGame
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // This ensures the database and its tables are created on first run
            var dbService = new DatabaseService();
            // The constructor of DatabaseService now handles initialization.

            var loginView = new LoginView();
            loginView.Show();
        }
    }
}

