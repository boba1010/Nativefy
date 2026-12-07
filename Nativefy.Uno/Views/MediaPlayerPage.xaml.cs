using Nativefy.Uno.Playback;

namespace Nativefy.Uno.Views;

public sealed partial class MediaPlayerPage : Page
{
    private readonly PlaybackController _controller;

    public MediaPlayerPage()
    {
        InitializeComponent();

        _controller = App.Services.GetRequiredService<PlaybackController>();

        Content = _controller.Session.PlayerElement;
    }
}
