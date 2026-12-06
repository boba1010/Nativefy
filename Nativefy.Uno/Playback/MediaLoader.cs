using System.Diagnostics;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.Playback;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace Nativefy.Uno.Playback;

public enum MediaReportStage
{
    Loading,

    Downloading,
    
    DownloadProgress,
    
    Downloaded,
    
    Loaded,
    
    Opening,
    
    Opened,
    
    Failed,
    
    Cancelled
}

public sealed record MediaReportMessage(
    MediaItem Item, MediaReportStage Stage, DownloadProgress? Progress = null, Exception? Exception = null);

public sealed class MediaLoader(IStreamingBackend streaming)
{
    public async Task<bool> Exists(MediaItem item, Resolution resolution, CancellationToken cancellationToken = default)
    {
        return await streaming.Exists(item, resolution, cancellationToken);
    }

    public async Task<MediaSource> CreatePlaybackItemAsync(
        MediaItem item,
        IProgress<DownloadProgress>? progress = null,
        Resolution resolution = Resolution.Standard360p,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        string url = await streaming.CreateSourceAsync(item, resolution, progress, cancellationToken);

        var uri = new Uri(url);
        var source = MediaSource.CreateFromUri(uri);

        cancellationToken.ThrowIfCancellationRequested();

        return source;
    }
}
