using System;

namespace Nativefy.Avalonia.Playback;

public interface IVideoSurfaceFactory
{
    IVideoSurface CreateVideoView(
        IMediaPlayer backend,
        bool isFullscreen = false,
        Action? onPrevious = null,
        Action? onNext = null,
        Action? onTogglePlay = null,
        Action? onFullscreen = null,
        Action? onClose = null);
}
