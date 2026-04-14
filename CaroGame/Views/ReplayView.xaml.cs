using CaroGame.ViewModels;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CaroGame.Views
{
    public partial class ReplayView : Window
    {
        public ReplayView(int matchId)
        {
            InitializeComponent();
            this.DataContext = new ReplayViewModel(matchId);
        }
    }

    // A simple converter to disable the Auto Replay button while replaying
    public class InverseBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return !boolValue;
            }
            return true;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

