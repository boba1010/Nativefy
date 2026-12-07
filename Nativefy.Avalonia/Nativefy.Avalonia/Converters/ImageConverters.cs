using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace Nativefy.Avalonia.Converters;

public sealed class ImageUrlFallbackConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string url && Uri.TryCreate(url, UriKind.Absolute, out _))
            return url;

        // Returning null tells Avalonia to leave Image.Source empty without throwing
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}