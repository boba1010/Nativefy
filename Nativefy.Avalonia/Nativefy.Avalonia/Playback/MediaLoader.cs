using LibVLCSharp.Shared;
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

public sealed class MediaLoader(IStreamingBackend streaming, LibVLC libVLC)
{
    public async Task<bool> Exists(MediaItem item, Resolution resolution, CancellationToken cancellationToken = default)
    {
        return await streaming.Exists(item, resolution, cancellationToken);
    }

    public async Task<PlaybackItem> CreatePlaybackItemAsync(
        MediaItem item,
        IProgress<DownloadProgress>? progress = null,
        Resolution resolution = Resolution.Standard360p,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        string path = await streaming.CreateSourceAsync(item, resolution, progress, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        var fromType = Uri.TryCreate(path, UriKind.Absolute, out var uri) && !uri.IsFile
            ? FromType.FromLocation
            : FromType.FromPath;

        var media = new Media(libVLC, path, fromType);

        return new PlaybackItem(media, item);
    }
}