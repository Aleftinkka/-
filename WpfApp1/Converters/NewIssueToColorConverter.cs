using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace WpfApp1.Converters
{
    public class NewIssueToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool hasNewIssues && hasNewIssues)
            {
                return new SolidColorBrush(Color.FromRgb(0xA1, 0x26, 0x26)); // Красный
            }
            return new SolidColorBrush(Color.FromRgb(0x00, 0x7A, 0xCC)); // Синий
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}