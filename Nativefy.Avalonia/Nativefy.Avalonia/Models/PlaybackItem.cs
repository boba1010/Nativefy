using LibVLCSharp.Shared;
using Nativefy.Shared.Models.Media;
using System;

namespace Nativefy.Avalonia.Models;

public sealed class PlaybackItem(Media media, MediaItem metadata) : IDisposable
{
    public Media Media { get; } = media;
    public MediaItem Metadata { get; } = metadata;

    public void Dispose() => Media.Dispose();
}
