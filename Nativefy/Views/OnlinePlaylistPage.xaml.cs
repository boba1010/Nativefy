using Nativefy.Shared.Models.Media;

namespace Nativefy.Views;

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
