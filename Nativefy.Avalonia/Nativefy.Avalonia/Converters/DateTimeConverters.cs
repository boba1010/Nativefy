using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Nativefy.Avalonia.Converters;

public sealed class DateTimeToEnglishConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var dateTime = (DateTime)value!;

        DateTime now = DateTime.Now;
        TimeSpan difference = now - dateTime;

        if (difference.TotalMinutes < 1)
            return "Just now";

        if (difference.TotalHours < 1)
            return $"{(int)difference.TotalMinutes} minutes ago";

        if (difference.TotalDays < 1)
            return $"{(int)difference.TotalHours} hours ago";

        if (difference.TotalDays < 2)
            return "Yesterday";

        if (difference.TotalDays < 7)
            return $"{(int)difference.TotalDays} days ago";

        return dateTime.ToString("MMMM d, yyyy", CultureInfo.GetCultureInfo("en-US"));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}