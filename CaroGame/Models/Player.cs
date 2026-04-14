namespace CaroGame.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
        public int Elo { get; set; }
        public string AvatarPath { get; set; }
        public int GamesPlayed => Wins + Losses + Draws;
        public string Stats => $"{Wins} Thắng - {Losses} Thua - {Draws} Hòa";
        public string WinRate => GamesPlayed == 0 ? "0%" : $"{(double)Wins / GamesPlayed:P0}";
    }
}

