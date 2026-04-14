using CaroGame.Models;
using CaroGame.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CaroGame.ViewModels
{
    public class ReplayViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private Match _match;
        private ObservableCollection<Move> _moves;

        public ObservableCollection<CellViewModel> Board { get; set; }

        private string _matchInfo;
        public string MatchInfo { get => _matchInfo; set { _matchInfo = value; OnPropertyChanged(); } }

        private string _currentMoveInfo;
        public string CurrentMoveInfo { get => _currentMoveInfo; set { _currentMoveInfo = value; OnPropertyChanged(); } }

        private int _currentMoveIndex = -1;
        private bool _isAutoPlaying = false;

        private bool _isReplaying;
        public bool IsReplaying { get => _isReplaying; set { _isReplaying = value; OnPropertyChanged(); } }

        public ICommand FirstMoveCommand { get; }
        public ICommand PreviousMoveCommand { get; }
        public ICommand NextMoveCommand { get; }
        public ICommand LastMoveCommand { get; }
        public ICommand ToggleAutoPlayCommand { get; }

        public ReplayViewModel(int matchId)
        {
            _databaseService = new DatabaseService();
            Board = new ObservableCollection<CellViewModel>();
            InitializeBoard();
            LoadMatchData(matchId);

            FirstMoveCommand = new RelayCommand<object>(p => GoToMove(-1), p => _currentMoveIndex > -1);
            PreviousMoveCommand = new RelayCommand<object>(p => GoToMove(_currentMoveIndex - 1), p => _currentMoveIndex > -1);
            NextMoveCommand = new RelayCommand<object>(p => GoToMove(_currentMoveIndex + 1), p => _currentMoveIndex < _moves.Count - 1);
            LastMoveCommand = new RelayCommand<object>(p => GoToMove(_moves.Count - 1), p => _currentMoveIndex < _moves.Count - 1);
            ToggleAutoPlayCommand = new RelayCommand<object>(ToggleAutoPlay);
        }

        private void InitializeBoard()
        {
            Board.Clear();
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    Board.Add(new CellViewModel(i, j));
                }
            }
        }

        private void LoadMatchData(int matchId)
        {
            var matchData = _databaseService.GetMatchById(matchId);
            if (matchData.Item1 == null) return;

            _match = matchData.Item1;
            _moves = new ObservableCollection<Move>(matchData.Item2);

            var playerX = _databaseService.GetPlayerById(_match.PlayerXId);
            var playerO = _databaseService.GetPlayerById(_match.PlayerOId);
            MatchInfo = $"{playerX.Username} (X) vs {playerO.Username} (O)";
            GoToMove(-1); // Bắt đầu với bàn cờ trống
        }

        private void GoToMove(int index)
        {
            if (index < -1 || index >= _moves.Count) return;

            _currentMoveIndex = index;
            InitializeBoard(); // Xóa bàn cờ trước khi vẽ lại

            for (int i = 0; i <= _currentMoveIndex; i++)
            {
                var move = _moves[i];
                var cell = Board.FirstOrDefault(c => c.Row == move.Row && c.Column == move.Column);
                if (cell != null)
                {
                    // SỬA LỖI Ở ĐÂY: Gán giá trị cho Value, không phải Color
                    cell.Value = move.PlayerId == _match.PlayerXId ? "X" : "O";
                }
            }

            UpdateMoveInfo();
            RaiseAllCanExecuteChanged();
        }

        private void UpdateMoveInfo()
        {
            CurrentMoveInfo = $"Nước đi: {_currentMoveIndex + 1}/{_moves.Count}";
        }

        private async void ToggleAutoPlay(object parameter)
        {
            _isAutoPlaying = !_isAutoPlaying;
            if (_isAutoPlaying)
            {
                IsReplaying = true;
                RaiseAllCanExecuteChanged();
                while (_isAutoPlaying && _currentMoveIndex < _moves.Count - 1)
                {
                    GoToMove(_currentMoveIndex + 1);
                    await Task.Delay(1000); // Đợi 1 giây
                }
                _isAutoPlaying = false;
                IsReplaying = false;
                RaiseAllCanExecuteChanged();
            }
        }

        private void RaiseAllCanExecuteChanged()
        {
            (FirstMoveCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
            (PreviousMoveCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
            (NextMoveCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
            (LastMoveCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
        }
    }
}

