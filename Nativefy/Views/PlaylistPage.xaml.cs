using Nativefy.Shared.Models.Media;
using System.Diagnostics;

namespace Nativefy.Views;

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

    private void LikeItem_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        ViewModel.LikeMedia((string)btn.Tag);
    }

    private void Play_Click(object sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag;
        if (tag is MediaItem item)
            ViewModel.PlayItem(item);
    }

    private void SharePlaylist_Click(object sender, RoutedEventArgs e)
    {
        Debug.WriteLine("SHARE CLICKED!");
    }
}