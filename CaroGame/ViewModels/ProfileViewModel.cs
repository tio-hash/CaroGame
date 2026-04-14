using CaroGame.Models;

namespace CaroGame.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private Player _player;
        public Player Player { get => _player; set { _player = value; OnPropertyChanged(); } }
        public ProfileViewModel(Player player) { Player = player; }
    }
}

