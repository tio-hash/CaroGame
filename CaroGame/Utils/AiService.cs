using CaroGame.ViewModels;
using System;
using System.Collections.ObjectModel;

namespace CaroGame.Utils
{
    public class AiService
    {
        public (int row, int col)? FindBestMove(ObservableCollection<CellViewModel> board, string aiMark, string playerMark)
        {
            (int row, int col)? bestMove = null;
            int bestValue = int.MinValue;

            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    // Chỉ xem xét các ô trống
                    if (string.IsNullOrEmpty(board[i * 20 + j].Value))
                    {
                        // Tính điểm tấn công khi đặt quân AI vào ô này
                        int attackScore = CalculateScore(board, i, j, aiMark);
                        // Tính điểm phòng thủ khi đặt quân AI vào ô này để chặn người chơi
                        int defenseScore = CalculateScore(board, i, j, playerMark);

                        // Lấy điểm cao hơn giữa tấn công và phòng thủ
                        int moveValue = Math.Max(attackScore, defenseScore);

                        if (moveValue > bestValue)
                        {
                            bestValue = moveValue;
                            bestMove = (i, j);
                        }
                    }
                }
            }
            return bestMove;
        }

        private int CalculateScore(ObservableCollection<CellViewModel> board, int r, int c, string mark)
        {
            int totalScore = 0;

            // Tính điểm cho cả 4 hướng: ngang, dọc, chéo chính, chéo phụ
            totalScore += ScoreLine(board, r, c, 0, 1, mark);  // Ngang
            totalScore += ScoreLine(board, r, c, 1, 0, mark);  // Dọc
            totalScore += ScoreLine(board, r, c, 1, 1, mark);  // Chéo /
            totalScore += ScoreLine(board, r, c, 1, -1, mark); // Chéo \

            return totalScore;
        }

        private int ScoreLine(ObservableCollection<CellViewModel> board, int r, int c, int dr, int dc, string mark)
        {
            int consecutive = 1; // Bắt đầu đếm với quân cờ sắp đặt tại (r, c)
            int openEnds = 0;
            string opponentMark = (mark == "X") ? "O" : "X";

            // Đếm xuôi theo hướng (dr, dc)
            for (int i = 1; i < 5; i++)
            {
                int cr = r + i * dr;
                int cc = c + i * dc;
                if (cr >= 0 && cr < 20 && cc >= 0 && cc < 20 && board[cr * 20 + cc].Value == mark)
                    consecutive++;
                else if (cr >= 0 && cr < 20 && cc >= 0 && cc < 20 && string.IsNullOrEmpty(board[cr * 20 + cc].Value))
                {
                    openEnds++;
                    break;
                }
                else // Gặp quân cờ của đối thủ hoặc ra ngoài bàn cờ
                    break;
            }

            // Đếm ngược theo hướng (-dr, -dc)
            for (int i = 1; i < 5; i++)
            {
                int cr = r - i * dr;
                int cc = c - i * dc;
                if (cr >= 0 && cr < 20 && cc >= 0 && cc < 20 && board[cr * 20 + cc].Value == mark)
                    consecutive++;
                else if (cr >= 0 && cr < 20 && cc >= 0 && cc < 20 && string.IsNullOrEmpty(board[cr * 20 + cc].Value))
                {
                    openEnds++;
                    break;
                }
                else // Gặp quân cờ của đối thủ hoặc ra ngoài bàn cờ
                    break;
            }

            // Nếu một đường 5 quân bị chặn ở cả hai đầu thì không có giá trị
            if (openEnds == 0 && consecutive < 5)
                return 0;

            // Bảng điểm cho các thế cờ
            switch (consecutive)
            {
                case 5:
                    return 1000000; // Thắng chắc
                case 4:
                    // Nước 4 mở hai đầu -> thắng chắc
                    if (openEnds == 2) return 500000;
                    // Nước 4 mở một đầu
                    return 5000;
                case 3:
                    // Nước 3 mở hai đầu
                    if (openEnds == 2) return 1000;
                    // Nước 3 mở một đầu
                    return 100;
                case 2:
                    // Nước 2 mở hai đầu
                    if (openEnds == 2) return 10;
                    // Nước 2 mở một đầu
                    return 5;
                case 1:
                    // Nước 1 mở hai đầu
                    if (openEnds == 2) return 1;
                    break;
            }

            return 0;
        }
    }
}

