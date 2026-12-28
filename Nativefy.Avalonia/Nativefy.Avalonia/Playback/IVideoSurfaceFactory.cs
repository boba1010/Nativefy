using Avalonia.Controls;
using System;

namespace Nativefy.Avalonia.Playback;

public interface IVideoSurfaceFactory
{
    Control CreateVideoView(
        IMediaPlayer backend,
        Action? onPrevious = null,
        Action? onNext = null,
        Action? onTogglePlay = null,
        Action? onFullscreen = null,
        Action? onClose = null);
}
