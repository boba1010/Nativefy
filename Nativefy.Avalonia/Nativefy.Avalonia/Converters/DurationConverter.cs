using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Nativefy.Shared.Helpers;
using Nativefy.Shared.Models.Media;

namespace Nativefy.Avalonia.Converters;

public class DurationConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is TimeSpan duration ? DurationHelper.FormatDuration(duration) : value?.ToString();

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class PlaylistDurationConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is IEnumerable<MediaItem> items ? DurationHelper.FormatTotalDuration(items) : "invalid";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}