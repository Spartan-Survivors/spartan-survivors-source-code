using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Converters
{
    public class IsNullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Display as Visible if the value is not null
            return value != null ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Not needed for this scenario, but you can implement it if required
            throw new NotImplementedException();
        }
    }
}
