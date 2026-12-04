using Nativefy.Shared.Enums;

namespace Nativefy.Uno.Views.Controls;

public sealed partial class ChannelVideosView : UserControl
{
    public object Videos
    {
        get => GetValue(VideosProperty);
        set => SetValue(VideosProperty, value);
    }

    public static readonly DependencyProperty VideosProperty =
        DependencyProperty.Register(nameof(Videos), typeof(object), typeof(ChannelVideosView), new PropertyMetadata(null));

    public Tab Tab
    {
        get => (Tab)GetValue(TabProperty);
        set => SetValue(TabProperty, value);
    }

    public static readonly DependencyProperty TabProperty =
        DependencyProperty.Register(nameof(Tab), typeof(Tab), typeof(ChannelVideosView), new PropertyMetadata(null));

    public event Action<string>? PlayClick;

    public ChannelVideosView()
    {
        InitializeComponent();
    }

    private void VideosView_PlayClicked(Shared.Models.Media.MediaItem media)
    {
        PlayClick?.Invoke(media.Id);
    }
}
