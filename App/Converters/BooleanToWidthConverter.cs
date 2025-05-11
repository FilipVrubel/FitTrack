using Avalonia.Data.Converters;
using System;
using System.Globalization;
using Avalonia.Controls;

namespace App.Converters;

public class BooleanToWidthConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool isLoggedIn && isLoggedIn ? new GridLength(200) : new GridLength(0);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value;  // No need to implement ConvertBack for this case
    }
}