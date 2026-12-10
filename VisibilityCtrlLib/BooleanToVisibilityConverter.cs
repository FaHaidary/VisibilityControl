using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace VisibilityCtrlLib
{
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (object)(Visibility)((!(value is bool) || !(bool)value) ? 1 : 0);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is Visibility && (int)(Visibility)value == 0;
        }
    }
}