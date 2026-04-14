using CaroGame.Models;
using CaroGame.ViewModels;
using System.Windows;

namespace CaroGame.Views
{
    public partial class ProfileView : Window
    {
        public ProfileView(Player player)
        {
            InitializeComponent();
            this.DataContext = new ProfileViewModel(player);
        }
    }
}

