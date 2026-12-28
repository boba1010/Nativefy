using Avalonia.Data.Converters;
using FluentIcons.Common;
using System;
using System.Globalization;

namespace Nativefy.Avalonia.Converters;

public sealed class PlayStateConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool isPlaying ? !isPlaying ? Symbol.Play : Symbol.Pause : value;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
