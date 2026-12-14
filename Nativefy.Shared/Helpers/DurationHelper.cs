using Nativefy.Shared.Models.Media;

namespace Nativefy.Shared.Helpers;

public static partial class DurationHelper
{
    public static string FormatDuration(TimeSpan? duration)
    {
        if (!duration.HasValue)
            return "";

        var value = duration.Value;

        return value.TotalHours >= 1 ? $"{(int)value.TotalHours:D2}:{value.Minutes:D2}:{value.Seconds:D2}" : value.ToString(@"mm\:ss");
    }

    public static string FormatDuration(TimeSpan duration) =>
        duration.TotalHours >= 1 ? $"{(int)duration.TotalHours}:{duration.Minutes:D2}:{duration.Seconds:D2}" : duration.ToString(@"m\:ss");

    public static string FormatTotalDuration(IEnumerable<MediaItem>? items)
    {
        if (items is null)
            return "0 mins";

        var total = TimeSpan.Zero;
        foreach (var item in items)
        {
            if (item.Duration > TimeSpan.Zero)
                total += item.Duration;
        }

        var hours = (int)total.TotalHours;
        var minutes = total.Minutes;

        // Show "< 1 min" instead of "0 min" when a playlist only has short clips
        if (hours == 0 && minutes == 0 && total.TotalSeconds > 0)
            return "< 1 min";

        var hrLabel = hours == 1 ? "hr" : "hrs";
        var minLabel = minutes == 1 ? "min" : "mins";

        if (hours >= 1)
            return minutes > 0 ? $"{hours} {hrLabel} {minutes} {minLabel}" : $"{hours} {hrLabel}";

        return $"{minutes} {minLabel}";
    }
}
