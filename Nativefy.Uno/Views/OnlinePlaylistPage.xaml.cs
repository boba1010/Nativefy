using Nativefy.Shared.Models.Media;

namespace Nativefy.Uno.Views;

public sealed partial class OnlinePlaylistPage : Page
{
    public OnlinePlaylistViewModel ViewModel { get; }

    public OnlinePlaylistPage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<OnlinePlaylistViewModel>();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is string id)
            _ = ViewModel.LoadPlaylistAsync(id);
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

    private void Play_Click(object sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag;

        if (tag is MediaItem item)
            ViewModel.PlayItem(item);
    }

    private void SharePlaylist_Click(object sender, RoutedEventArgs e)
    {
    }

    private void LikeItem_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var url = (string)btn.Tag;
        _ = ViewModel.LikeItemAsync(url);
    }
}
