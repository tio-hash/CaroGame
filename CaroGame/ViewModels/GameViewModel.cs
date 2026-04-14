using CaroGame.Models;
using CaroGame.Services;
using CaroGame.Utils;
using CaroGame.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CaroGame.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private readonly AiService _aiService;
        private Match _currentMatch;
        private bool _isVsBot;
        private bool _isOfflineMode;

        public Player PlayerX { get; set; }
        public Player PlayerO { get; set; }
        public ObservableCollection<CellViewModel> Board { get; set; }

        private bool _isPlayerXTurn = true;
        public bool IsPlayerXTurn
        {
            get => _isPlayerXTurn;
            set
            {
                _isPlayerXTurn = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentTurnSymbol));
            }
        }

        public string CurrentTurnSymbol => IsPlayerXTurn ? "X" : "O";

        private bool _isBoardEnabled = true;
        public bool IsBoardEnabled
        {
            get => _isBoardEnabled;
            set
            {
                _isBoardEnabled = value;
                OnPropertyChanged();
                // Ra lệnh cho các nút cập nhật lại trạng thái CanExecute
                ((RelayCommand<CellViewModel>)PlaceMarkCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand PlaceMarkCommand { get; }
        public ICommand NewGameCommand { get; }
        public ICommand ShowHistoryCommand { get; }
        public ICommand ShowProfileCommand { get; }

        public GameViewModel(Player player1, Player player2)
        {
            _databaseService = new DatabaseService();
            _aiService = new AiService();

            PlayerX = player1;
            PlayerO = player2;
            _isVsBot = player2.Username == "Máy";
            _isOfflineMode = (player1.Id == 0);


            Board = new ObservableCollection<CellViewModel>();
            PlaceMarkCommand = new RelayCommand<CellViewModel>(PlaceMark, CanPlaceMark);
            NewGameCommand = new RelayCommand<object>(p => NewGame());
            ShowHistoryCommand = new RelayCommand<object>(ShowHistory, p => !_isOfflineMode);
            ShowProfileCommand = new RelayCommand<object>(ShowProfile, p => !_isOfflineMode);

            NewGame();
        }

        private void InitializeBoard()
        {
            Board.Clear();
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    Board.Add(new CellViewModel(i, j, PlaceMarkCommand));
                }
            }
        }

        private void NewGame()
        {
            InitializeBoard();
            IsPlayerXTurn = true;
            IsBoardEnabled = true;

            if (!_isOfflineMode)
            {
                _currentMatch = new Match { PlayerXId = PlayerX.Id, PlayerOId = PlayerO.Id, StartTime = DateTime.UtcNow, Moves = new List<Move>() };
                _currentMatch.Id = _databaseService.CreateMatch(_currentMatch);
            }
        }

        private bool CanPlaceMark(CellViewModel cell)
        {
            // Chỉ cho phép đánh nếu là lượt của người chơi (không phải lượt AI)
            return IsBoardEnabled && cell != null && string.IsNullOrEmpty(cell.Value);
        }

        private async void PlaceMark(CellViewModel cell)
        {
            if (!CanPlaceMark(cell)) return;

            // Người chơi đi
            cell.Value = IsPlayerXTurn ? "X" : "O";
            var currentPlayer = IsPlayerXTurn ? PlayerX : PlayerO;

            if (!_isOfflineMode)
            {
                var move = new Move
                {
                    MatchId = _currentMatch.Id,
                    PlayerId = currentPlayer.Id,
                    Row = cell.Row,
                    Column = cell.Column,
                    MoveNumber = _currentMatch.Moves.Count + 1
                };
                _databaseService.CreateMove(move);
                _currentMatch.Moves.Add(move);
            }

            if (CheckForWin(cell.Row, cell.Column, cell.Value))
            {
                EndGame(currentPlayer);
                return;
            }

            if (Board.All(c => !string.IsNullOrEmpty(c.Value)))
            {
                EndGame(null); // Hòa
                return;
            }

            IsPlayerXTurn = !IsPlayerXTurn;

            if (_isVsBot && !IsPlayerXTurn)
            {
                await MakeAiMove();
            }
        }

        private async Task MakeAiMove()
        {
            IsBoardEnabled = false;
            await Task.Delay(200); // Giảm thời gian chờ cho AI phản ứng nhanh hơn

            var aiMove = _aiService.FindBestMove(Board, "O", "X");
            if (aiMove != null)
            {
                var cellToPlay = Board.FirstOrDefault(c => c.Row == aiMove.Value.row && c.Column == aiMove.Value.col);
                if (cellToPlay != null)
                {
                    cellToPlay.Value = "O";

                    if (!_isOfflineMode)
                    {
                        var move = new Move
                        {
                            MatchId = _currentMatch.Id,
                            PlayerId = PlayerO.Id,
                            Row = cellToPlay.Row,
                            Column = cellToPlay.Column,
                            MoveNumber = _currentMatch.Moves.Count + 1
                        };
                        _databaseService.CreateMove(move);
                        _currentMatch.Moves.Add(move);
                    }

                    if (CheckForWin(cellToPlay.Row, cellToPlay.Column, cellToPlay.Value))
                    {
                        EndGame(PlayerO);
                        return;
                    }
                    if (Board.All(c => !string.IsNullOrEmpty(c.Value)))
                    {
                        EndGame(null); // Hòa
                        return;
                    }
                }
            }

            IsPlayerXTurn = true; // Đổi lượt lại cho người chơi
            IsBoardEnabled = true;
        }

        private void EndGame(Player winner)
        {
            IsBoardEnabled = false;
            string message = "";
            if (winner == null)
            {
                message = "Hòa!";
                if (!_isOfflineMode) _currentMatch.WinnerId = null;
            }
            else
            {
                message = $"Người chơi {winner.Username} thắng!";
                if (!_isOfflineMode) _currentMatch.WinnerId = winner.Id;
            }

            // Sử dụng MessageBox để hiển thị thông báo
            MessageBox.Show(message, "Kết thúc ván đấu", MessageBoxButton.OK, MessageBoxImage.Information);

            if (!_isOfflineMode)
            {
                _currentMatch.EndTime = DateTime.UtcNow;
                _databaseService.UpdateMatch(_currentMatch);
                _databaseService.UpdatePlayerStats(PlayerX.Id, PlayerO.Id, _currentMatch.WinnerId);

                // Tải lại thông tin người chơi để cập nhật Elo và chỉ số
                PlayerX = _databaseService.GetPlayerById(PlayerX.Id);
                PlayerO = _databaseService.GetPlayerById(PlayerO.Id);
                OnPropertyChanged(nameof(PlayerX));
                OnPropertyChanged(nameof(PlayerO));
            }
        }

        private bool CheckForWin(int row, int col, string mark)
        {
            // Đếm 5 ô liên tiếp
            if (CountConsecutive(row, col, 0, 1, mark) + CountConsecutive(row, col, 0, -1, mark) >= 4) return true;
            if (CountConsecutive(row, col, 1, 0, mark) + CountConsecutive(row, col, -1, 0, mark) >= 4) return true;
            if (CountConsecutive(row, col, 1, 1, mark) + CountConsecutive(row, col, -1, -1, mark) >= 4) return true;
            if (CountConsecutive(row, col, 1, -1, mark) + CountConsecutive(row, col, -1, 1, mark) >= 4) return true;

            return false;
        }

        private int CountConsecutive(int row, int col, int dRow, int dCol, string mark)
        {
            int count = 0;
            for (int i = 1; i < 5; i++)
            {
                int nextRow = row + i * dRow;
                int nextCol = col + i * dCol;
                if (nextRow >= 0 && nextRow < 20 && nextCol >= 0 && nextCol < 20)
                {
                    var cell = Board[nextRow * 20 + nextCol];
                    if (cell.Value == mark)
                    {
                        count++;
                    }
                    else
                    {
                        break; // Bị chặn
                    }
                }
                else
                {
                    break; // Ra ngoài bàn cờ
                }
            }
            return count;
        }

        private void ShowHistory(object obj)
        {
            if (_isOfflineMode) return;
            var historyView = new MatchHistoryView(PlayerX);
            historyView.ShowDialog();
        }

        private void ShowProfile(object obj)
        {
            if (_isOfflineMode) return;
            var profileView = new ProfileView(PlayerX);
            profileView.ShowDialog();
        }
    }
}

