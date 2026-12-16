using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using FluentAvalonia.UI.Controls;
using Nativefy.Avalonia.Helpers;
using Nativefy.Avalonia.ViewModels;
using Nativefy.Avalonia.Views.Controls;
using Nativefy.Shared.Models.Media;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Views;

public partial class PlaylistsPage : FAPage
{
    public PlaylistsViewModel ViewModel { get; } = null!;

    public PlaylistsPage()
    {
        ViewModel = AppServices.GetService<PlaylistsViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        Loaded += PlaylistsPage_Loaded;
    }

    private async void PlaylistsPage_Loaded(object? sender, RoutedEventArgs e)
    {
        ViewModel.LoadPlaylists();
    }

    private void PlaylistsControl_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (PlaylistsControl.ItemsPanelRoot is not UniformGrid panel)
            return;

        var width = e.NewSize.Width;

        panel.Columns = width switch
        {
            < 600 => 1,
            < 1050 => 2,
            _ => 3
        };
    }

    private async void Playlist_Clicked(object? sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag;

        if (tag is not Playlist playlist)
        {
            await DialogHelpers.ShowErrorDialogAsync("Something wrong has happened", "", visual: this);
            return;
        }

        Frame.Navigate(typeof(PlaylistPage), playlist.Id);
    }

    private void MoreButton_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
    }


    private async Task<LocalPlaylist?> ShowCreatePlaylistDialogAsync()
    {
        var dialog = new NewPlaylistDialog();

        FAContentDialogResult result = FAContentDialogResult.None;

        if (TopLevel.GetTopLevel(this) is TopLevel topLevel)
            result = await dialog.ShowAsync(topLevel);

        return result == FAContentDialogResult.Primary ? dialog.Playlist : null;
    }

    private async void Add_Click(object? sender, RoutedEventArgs e)
    {
        var playlist = await ShowCreatePlaylistDialogAsync();
        if (playlist is null)
            return;

        ViewModel.CreatePlaylist(playlist);
        ViewModel.LoadPlaylists();
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        string id = (sender as FAMenuFlyoutItem)?.Tag as string ?? "";
        if (string.IsNullOrEmpty(id))
            return;

        var playlistTitle = ViewModel.Playlists.FirstOrDefault(p => p.Id == id)?.Title;
        if (string.IsNullOrEmpty(playlistTitle))
            return;

       var result = await DialogHelpers.ShowContentDialogAsync("Are you sure you want to delete this playlist?", $"Playlist: {playlistTitle}", "Delete", "Cancel", visual: this);

        if (result is FAContentDialogResult.Secondary)
            return;

        ViewModel.DeletePlaylist(id);
        ViewModel.LoadPlaylists();
    }

    private async void Rename_Click(object? sender, RoutedEventArgs e)
    {
        string id = (sender as FAMenuFlyoutItem)?.Tag as string ?? "";
        if (string.IsNullOrEmpty(id))
            return;

        var playlistTitle = ViewModel.Playlists.FirstOrDefault(p => p.Id == id)?.Title;
        if (string.IsNullOrEmpty(playlistTitle))
            return;

        TextBox titleBox = new()
        {
            Text = playlistTitle
        };

        var result = await DialogHelpers.ShowContentDialogAsync("Rename Playlist", titleBox, "Save", "Cancel", visual: this);

        if (result is FAContentDialogResult.Secondary)
            return;

        var newName = titleBox.Text;

        if (string.IsNullOrEmpty(newName))
            return;

        ViewModel.RenamePlaylist(id, newName);
        ViewModel.LoadPlaylists();
    }
}