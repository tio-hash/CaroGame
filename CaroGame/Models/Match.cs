using System;
using System.Collections.Generic;

namespace CaroGame.Models
{
    public class Match
    {
        public int Id { get; set; }
        public int PlayerXId { get; set; }
        public int PlayerOId { get; set; }
        public int? WinnerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public List<Move> Moves { get; set; }
        public Match() { Moves = new List<Move>(); }
    }
}

