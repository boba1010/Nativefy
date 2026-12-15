using Avalonia.Data.Converters;
using Nativefy.Shared.Enums;
using System;
using System.Globalization;

namespace Nativefy.Avalonia.Converters;

public sealed class VideosTabConvertor : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var tab = (Tab?)value;
        return tab == Tab.Videos;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public sealed class HomeTabConvertor : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var tab = (Tab?)value;
        return tab is Tab.Home;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
