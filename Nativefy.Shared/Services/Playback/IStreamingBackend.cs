using Nativefy.Shared.Models.Media;

namespace Nativefy.Shared.Services.Playback;

public enum Resolution
{
    Low144p,
    Low240p,
    Standard360p,
    Standard480p,
    HD720p,
    FullHD1080p,

    QHD1440p,
}

public interface IStreamingBackend
{
    Task<string> CreateSourceAsync(
        MediaItem item,
        Resolution resolution,
        IProgress<DownloadProgress>? progress = null,
        CancellationToken cancellationToken = default);

    Task<(string Video, string? Audio)> GetStreamInfo(string id, Resolution resolution, CancellationToken cancellationToken = default);

    Task<bool> Exists(MediaItem item, Resolution resolution, CancellationToken cancellationToken = default);
}

public readonly record struct DownloadProgress(
    double Percentage,
    long DownloadedBytes,
    long? TotalBytes,
    double? BytesPerSecond,
    TimeSpan? EstimatedRemaining);