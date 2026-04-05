using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Converters
{
    [ValueConversion(typeof(Boolean), typeof(Visibility))]
    public sealed class BoolToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Converts a <seealso cref="Boolean"/> value
        /// into a <seealso cref="Visibility"/> value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool IsInverted = parameter == null ? false : (bool)parameter;
            bool IsVisible = value == null ? false : (bool)value;
            if (IsVisible)
                return IsInverted ? Visibility.Collapsed : Visibility.Visible;
            else
                return IsInverted ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Converts a <seealso cref="Visibility"/> value
        /// into a <seealso cref="Boolean"/> value.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Visibility visiblility = value == null ? Visibility.Collapsed : (Visibility)value;
            bool IsInverted = parameter == null ? false : (bool)parameter;

            return (visiblility == Visibility.Visible) != IsInverted;
        }
    }
}
