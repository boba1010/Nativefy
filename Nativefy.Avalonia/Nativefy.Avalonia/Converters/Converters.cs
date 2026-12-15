using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Nativefy.Avalonia.Converters;

public sealed class BoolToStringConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isLiked = System.Convert.ToBoolean(value);
        return isLiked ? "Unlike" : "Like";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
