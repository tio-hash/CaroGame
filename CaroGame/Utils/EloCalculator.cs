using System;

namespace CaroGame.Utils
{
    public static class EloCalculator
    {
        private const int KFactor = 32;

        public static (int newElo1, int newElo2) CalculateElo(int currentElo1, int currentElo2, double score1)
        {
            double expectedScore1 = 1.0 / (1 + Math.Pow(10, (double)(currentElo2 - currentElo1) / 400));
            double expectedScore2 = 1.0 - expectedScore1;

            double score2 = 1.0 - score1;

            int newElo1 = (int)Math.Round(currentElo1 + KFactor * (score1 - expectedScore1));
            int newElo2 = (int)Math.Round(currentElo2 + KFactor * (score2 - expectedScore2));

            return (newElo1, newElo2);
        }
    }
}

