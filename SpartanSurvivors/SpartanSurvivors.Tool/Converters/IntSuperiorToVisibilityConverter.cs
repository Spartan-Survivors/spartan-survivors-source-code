using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Converters
{
    public class IntSuperiorToVisibilityConverter : IValueConverter
    {
        public int CompareTo { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int intValue)
            {
                // Display as Visible if the integer value is not zero
                return intValue > CompareTo ? Visibility.Visible : Visibility.Collapsed;
            }

            // Return Hidden for non-integer values
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Not needed for this scenario, but you can implement it if required
            throw new NotImplementedException();
        }
    }
}
