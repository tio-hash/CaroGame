using CaroGame.ViewModels;
using System.Windows.Input;
using System.Windows.Media;

namespace CaroGame.ViewModels
{
    public class CellViewModel : BaseViewModel
    {
        private string _value;
        public string Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(); // Thông báo cho giao diện cập nhật
                    OnPropertyChanged(nameof(Color)); // Cũng thông báo màu sắc thay đổi
                }
            }
        }

        public int Row { get; }
        public int Column { get; }

        // Đã sửa lại cú pháp switch cho tương thích với C# 7.3
        public Brush Color
        {
            get
            {
                switch (Value)
                {
                    case "X":
                        return Brushes.DodgerBlue;
                    case "O":
                        return Brushes.Crimson;
                    default:
                        return Brushes.Transparent; // Dùng màu trong suốt cho ô trống
                }
            }
        }

        public ICommand PlaceMarkCommand { get; }

        public CellViewModel(int row, int column)
        {
            Row = row;
            Column = column;
            Value = string.Empty;
        }

        public CellViewModel(int row, int column, ICommand placeMarkCommand)
        {
            Row = row;
            Column = column;
            Value = string.Empty;
            PlaceMarkCommand = placeMarkCommand;
        }
    }
}

