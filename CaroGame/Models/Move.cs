namespace CaroGame.Models
{
    public class Move
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int PlayerId { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public int MoveNumber { get; set; }
    }
}

