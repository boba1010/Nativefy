using Microsoft.UI.Xaml.Input;

namespace Nativefy.Uno.Views;

public sealed partial class MediaPlayerPage : Page
{
    public MediaPlayerPage()
    {
        InitializeComponent();
    }

    private void MediaPlayerElement_PointerReleased(object sender, PointerRoutedEventArgs e)
    {
        //if (_controller.Context.IsPlaying)
        //    _controller.Pause();
        //else
        //    _controller.Play();
    }
}
