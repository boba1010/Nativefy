using Nativefy.Shared.Models.Media;

namespace Nativefy.Uno.Views;

public sealed partial class PlaylistPage : Page
{
    public PlaylistViewModel ViewModel { get; }

    public PlaylistPage()
    {
        InitializeComponent();
        ViewModel = App.Services.GetRequiredService<PlaylistViewModel>();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is string id)
            ViewModel.LoadPlaylist(id);
    }

    private void LikeItem_Click(MediaItem item)
    {
        ViewModel.LikeMedia(item.Id);
    }

    private void Play_Click(MediaItem item)
    {
        ViewModel.PlayItem(item);
    }

    private void SharePlaylist_Click(object sender, RoutedEventArgs e)
    {
    }
}
