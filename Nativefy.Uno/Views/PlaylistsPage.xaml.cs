using Nativefy.Shared.Models.Media;
using Nativefy.Uno.Views.Controls;

namespace Nativefy.Uno.Views;

public sealed partial class PlaylistsPage : Page
{
    public PlaylistsViewModel ViewModel { get; }

    public PlaylistsPage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<PlaylistsViewModel>();

        Loaded += PlaylistsPage_Loaded;
    }

    private void PlaylistsPage_Loaded(object sender, RoutedEventArgs e)
    {
        ViewModel.LoadPlaylists();
    }

    private void ItemsRepeater_SizeChanged(object sender, SizeChangedEventArgs args)
    {
        double width = args.NewSize.Width;
        if (width <= 0) return;

        double spacing = MediaLayout.MinColumnSpacing;
        int columns = Math.Max(1,
            (int)((width + spacing) / (MediaLayout.MinItemWidth + spacing)));
        double itemWidth = (width - (columns - 1) * spacing) / columns;

        const double horizontalChrome = 22; // Button padding + border
        const double belowThumbnail = 92;   // padding, border, row spacing, text

        double height = Math.Ceiling((itemWidth - horizontalChrome) * 9 / 16 + belowThumbnail);

        if (Math.Abs(MediaLayout.MinItemHeight - height) > 0.5)
            MediaLayout.MinItemHeight = height;
    }

    private void Playlist_Clicked(object sender, RoutedEventArgs e)
    {
        var tag = ((Button)sender).Tag;

        var playlist = (Playlist)tag;

        Frame.Navigate(typeof(PlaylistPage), playlist.Id);
    }

    private async Task<LocalPlaylist?> ShowCreatePlaylistDialogAsync()
    {
        var dialog = new NewPlaylistDialog
        {
            XamlRoot = Content.XamlRoot,
        };

        var result = await dialog.ShowAsync();

        return result == ContentDialogResult.Primary ? dialog.Playlist : null;
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        var playlist = await ShowCreatePlaylistDialogAsync();
        if (playlist is null)
            return;

        ViewModel.CreatePlaylist(playlist);
        ViewModel.LoadPlaylists();
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        var id = (string)((MenuFlyoutItem)sender).Tag;
        var playlistTitle = ViewModel.Playlists.FirstOrDefault(p => p.Id == id)?.Title;

        var deleteDialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = "Are you sure you want to delete this playlist?",
            Content = $"Playlist: {playlistTitle}",
            PrimaryButtonText = "Delete",
            SecondaryButtonText = "Cancel"
        };

        var result = await deleteDialog.ShowAsync();
        if (result is ContentDialogResult.Secondary)
            return;

        ViewModel.DeletePlaylist(id);
        ViewModel.LoadPlaylists();
    }

    private async void Rename_Click(object sender, RoutedEventArgs e)
    {
        var id = (string)((MenuFlyoutItem)sender).Tag;

        var playlistTitle = ViewModel.Playlists.FirstOrDefault(p => p.Id == id)?.Title;

        TextBox titleBox = new()
        {
            Text = playlistTitle
        };

        var deleteDialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = "Rename playlist",
            Content = titleBox,
            PrimaryButtonText = "Save",
            SecondaryButtonText = "Cancel"
        };

        var result = await deleteDialog.ShowAsync();
        if (result is ContentDialogResult.Secondary)
            return;

        var newName = titleBox.Text;

        if (string.IsNullOrEmpty(newName))
            return;

        ViewModel.RenamePlaylist(id, newName);
        ViewModel.LoadPlaylists();
    }
}
