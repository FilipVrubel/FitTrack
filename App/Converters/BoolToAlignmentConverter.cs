using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Layout;

namespace App.Converters
{
    public class BoolToAlignmentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Console.WriteLine(value);
            var isLoggedIn = value as bool? ?? false;
            return isLoggedIn ? HorizontalAlignment.Stretch : HorizontalAlignment.Center;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}