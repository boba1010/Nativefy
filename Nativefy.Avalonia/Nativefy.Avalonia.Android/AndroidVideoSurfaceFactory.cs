using Avalonia.Controls;
using Nativefy.Avalonia.Playback;
using System;

namespace Nativefy.Avalonia;

public sealed class AndroidVideoSurfaceFactory : IVideoSurfaceFactory
{
    public IVideoSurface CreateVideoView(
        IMediaPlayer backend, 
        bool isFullscreen = false,
        Action? onPrevious = null, 
        Action? onNext = null, 
        Action? onTogglePlay = null, 
        Action? onFullscreen = null,
        Action? onClose = null)
    {
        if (backend is not ExoPlayerMediaPlayer exoBackend)
            throw new InvalidOperationException("Expected an ExoPlayerBackend instance on Android.");

        var host = new AndroidVideoHost(exoBackend, isFullscreen, onTogglePlay, onPrevious, onNext, onFullscreen, onClose);

        return new VideoSurface(host);
    }
}

public sealed class VideoSurface(AndroidVideoHost host) : IVideoSurface
{
    public Control View => host;

    public string Title
    {
        get => host.VideoTitle;
        set => host.VideoTitle = value;
    }
}