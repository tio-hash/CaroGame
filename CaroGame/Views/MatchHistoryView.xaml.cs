using CaroGame.Models;
using CaroGame.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace CaroGame.Views
{
    public partial class MatchHistoryView : Window
    {
        public MatchHistoryView(Player player)
        {
            InitializeComponent();
            this.DataContext = new MatchHistoryViewModel(player);
        }

        private void ListViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is MatchHistoryViewModel viewModel)
            {
                if (viewModel.ReplayMatchCommand.CanExecute(null))
                {
                    viewModel.ReplayMatchCommand.Execute(null);
                }
            }
        }
    }
}