using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Converters
{
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Display as Visible if the value is not null
            return value != null ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Not needed for this scenario, but you can implement it if required
            throw new NotImplementedException();
        }
    }
}
