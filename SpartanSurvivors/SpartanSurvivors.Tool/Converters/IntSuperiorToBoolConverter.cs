using System;
using System.Globalization;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Converters
{
    public class IntSuperiorToBoolConverter : IValueConverter
    {
        public int CompareTo { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int intValue)
            {
                // Display as Visible if the integer value is not zero
                return intValue > CompareTo ? true : false;
            }

            // Return Hidden for non-integer values
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Not needed for this scenario, but you can implement it if required
            throw new NotImplementedException();
        }
    }
}
