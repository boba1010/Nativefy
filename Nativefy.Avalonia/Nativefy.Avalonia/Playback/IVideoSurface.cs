using Avalonia.Controls;

namespace Nativefy.Avalonia.Playback;

public interface IVideoSurface
{
    Control View { get; }
    string Title { get; set; }
}
