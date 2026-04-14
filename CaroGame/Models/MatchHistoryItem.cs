using System;

namespace CaroGame.Models
{
    public class MatchHistoryItem
    {
        public int MatchId { get; set; }
        public DateTime MatchTime { get; set; }
        public string OpponentName { get; set; }
        public string Result { get; set; }
    }
}

