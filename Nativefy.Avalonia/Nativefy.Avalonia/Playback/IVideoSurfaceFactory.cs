using Avalonia.Controls;

namespace Nativefy.Avalonia.Playback;

public interface IVideoSurfaceFactory
{
    Control CreateVideoView(IMediaPlayer backend, bool useController = false);
}
