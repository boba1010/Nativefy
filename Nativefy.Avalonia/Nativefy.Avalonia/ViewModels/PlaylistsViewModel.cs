using CommunityToolkit.Mvvm.ComponentModel;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.LocalMetadata;
using System.Collections.ObjectModel;

namespace Nativefy.Avalonia.ViewModels;

public sealed partial class PlaylistsViewModel(IPlaylistsService playlistsService) : ObservableObject
{
    public ObservableCollection<Playlist> Playlists { get; } = [];

    public void LoadPlaylists()
    {
        Playlists.Clear();

        var playlists = playlistsService.GetPlaylistsMetadata();

        foreach (var playlist in playlists)
            Playlists.Add(playlist);
    }

    public void CreatePlaylist(LocalPlaylist playlist)
    {
        playlistsService.CreatePlaylist(playlist);
    }

    public void DeletePlaylist(string id)
    {
        playlistsService.DeletePlaylist(id);
    }

    public void RenamePlaylist(string id, string newTitle)
    {
        newTitle = newTitle.Trim();

        if (string.IsNullOrEmpty(newTitle))
            return;

        var playlist = playlistsService.GetPlaylistById(id);
        if (playlist is null)
            return;

        playlist.Title = newTitle;

        playlistsService.UpdatePlaylist(playlist);
    }
}
