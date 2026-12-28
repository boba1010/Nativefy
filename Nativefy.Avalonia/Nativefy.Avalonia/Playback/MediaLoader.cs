using Nativefy.Avalonia.Models;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.Playback;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Playback;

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

    public async Task<PlaybackItem> CreatePlaybackItemAsync(
        MediaItem item,
        Resolution resolution = Resolution.Standard360p,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        var (Video, Audio) = await streaming.GetStreamInfo(item.Id, resolution, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        return new PlaybackItem(Audio!, Video, item);
    }
}