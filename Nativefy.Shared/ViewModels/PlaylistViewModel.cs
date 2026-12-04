using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Shared.Messages;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.LocalMetadata;
using System.Collections.ObjectModel;

namespace Nativefy.Shared.ViewModels;

public sealed partial class PlaylistViewModel(IPlaylistsService playlistsService, IHistoryService history, ILikedMediaService likedMedia) : BaseViewModel
{
    [ObservableProperty]
    public partial Playlist Playlist { get; set; }

    public ObservableCollection<MediaItem> Items { get; } = [];

    public void LoadPlaylist(string id)
    {
        Playlist = playlistsService.GetPlaylistById(id)!;
        if (Playlist is not null)
        {
            foreach (var item in Playlist.Items)
                Items.Add(item);
            return;
        }

        var historyItem = history.GetById(id);
        if (historyItem is HistoryPlaylist playlist)
        {
            Playlist = new Playlist()
            {
                Id = playlist.Id,
                Author = playlist.Author,
                ImageUrl = playlist.ImageUrl,
                Title = playlist.Title,
                Url = playlist.Url,
            };

            foreach (var item in playlist.Items)
                Items.Add(new(item));
        }
    }

    public void LikeMedia(string id)
    {
        var item = Playlist.Items.FirstOrDefault(i => i.Id == id) ?? throw new InvalidDataException();
        likedMedia.AddToLikes(item);
    }

    [RelayCommand]
    public void PlayPlaylist(string id)
    {
        WeakReferenceMessenger.Default.Send(new PlayPlaylistMessage(Playlist));
    }

    public void PlayItem(MediaItem item)
    {
        WeakReferenceMessenger.Default.Send(new PlayItemMessage(item));
    }
}
