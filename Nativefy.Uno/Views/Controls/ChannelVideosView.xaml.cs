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

    private void Play_Clicked(object sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag;
        if (tag is null)
            return;

        PlayClick?.Invoke((string)tag);
    }

    private void MediaRepeater_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        double width = e.NewSize.Width;
        if (width <= 0) return;

        double spacing = MediaLayout.MinColumnSpacing;
        int columns = Math.Max(1,
            (int)((width + spacing) / (MediaLayout.MinItemWidth + spacing)));
        double itemWidth = (width - (columns - 1) * spacing) / columns;

        const double horizontalChrome = 22; // Button padding + border
        const double belowThumbnail = 92;   // padding, border, row spacing, text

        double height = Math.Ceiling(
            (itemWidth - horizontalChrome) * 9 / 16 + belowThumbnail);

        if (Math.Abs(MediaLayout.MinItemHeight - height) > 0.5)
            MediaLayout.MinItemHeight = height;
    }
}
