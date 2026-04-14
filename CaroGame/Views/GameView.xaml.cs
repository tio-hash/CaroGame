using CaroGame.Models;
using CaroGame.ViewModels;
using System.Windows;

namespace CaroGame.Views
{
    public partial class GameView : Window
    {
        public GameView(Player player1, Player player2)
        {
            InitializeComponent();
            this.DataContext = new GameViewModel(player1, player2);
        }
    }
}

