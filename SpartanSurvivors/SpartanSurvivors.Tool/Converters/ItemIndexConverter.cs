using System;
using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Converters
{
    [ValueConversion(typeof(IList), typeof(int))]
    public sealed class ItemIndexConverter : FrameworkContentElement, IValueConverter
    {
        public Object Convert(Object data_item, Type t, Object p, CultureInfo _) =>
            ((IList)DataContext).IndexOf(data_item);

        public Object ConvertBack(Object o, Type t, Object p, CultureInfo _) =>
            throw new NotImplementedException();
    };
}
