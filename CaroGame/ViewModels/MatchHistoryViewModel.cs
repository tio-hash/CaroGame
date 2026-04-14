using CaroGame.Models;
using CaroGame.Services;
using CaroGame.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CaroGame.ViewModels
{
    public class MatchHistoryViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private readonly Player _currentPlayer;

        public ObservableCollection<MatchHistoryItem> MatchHistory { get; set; }

        private MatchHistoryItem _selectedMatch;
        public MatchHistoryItem SelectedMatch
        {
            get => _selectedMatch;
            set
            {
                _selectedMatch = value;
                OnPropertyChanged();
                (ReplayMatchCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand ReplayMatchCommand { get; }

        public MatchHistoryViewModel(Player player)
        {
            _databaseService = new DatabaseService();
            _currentPlayer = player;
            MatchHistory = new ObservableCollection<MatchHistoryItem>();
            ReplayMatchCommand = new RelayCommand<object>(ReplayMatch, CanReplayMatch);
            LoadMatchHistory();
        }

        private void LoadMatchHistory()
        {
            var history = _databaseService.GetMatchHistory(_currentPlayer.Id);
            MatchHistory.Clear();
            foreach (var item in history)
            {
                MatchHistory.Add(item);
            }
        }

        private bool CanReplayMatch(object obj)
        {
            return SelectedMatch != null;
        }

        private void ReplayMatch(object obj)
        {
            if (SelectedMatch == null) return;

            var replayView = new ReplayView(SelectedMatch.MatchId);
            replayView.ShowDialog();
        }
    }
}

