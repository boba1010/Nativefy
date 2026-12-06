using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Engine;
using Nativefy.Shared.Messages;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.LocalMetadata;
using System.Collections.ObjectModel;

namespace Nativefy.Shared.ViewModels;

public sealed partial class OnlinePlaylistViewModel(NativefyEngine nativefy, IPlaylistsService playlists, ILikedMediaService likedMedia) : BaseViewModel
{
    private string? _token;

    [ObservableProperty]
    public partial string Title { get; set; } = null!;

    [ObservableProperty]
    public partial string ImageUrl { get; set; } = "image.png";

    [ObservableProperty]
    public partial int ItemsCount { get; set; }

    [ObservableProperty]
    public partial string FormattedDuration { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsMoreNotLoading))]
    [NotifyPropertyChangedFor(nameof(CanLoadMore))]
    public partial bool IsMoreLoading { get; set; }

    public bool IsMoreNotLoading => !IsMoreLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanLoadMore))]
    public partial bool IsMoreAvailable { get; set; }

    public bool CanLoadMore => IsMoreAvailable && !IsMoreLoading;

    public string Id { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string Author { get; set; } = null!;

    public ObservableCollection<MediaItem> Items { get; } = [];

    public async Task LoadPlaylistAsync(string id)
    {
        IsLoading = true;

        try
        {
            var playlist = await nativefy.Playlist.GetAsync(id);
            var page = await nativefy.Playlist.GetVideosAsync(id);

            Id = playlist.Id;
            Title = playlist.Title;
            ImageUrl = playlist.ImageUrl;

            _token = page.ContinuationToken;
            if (!string.IsNullOrEmpty(_token))
                IsMoreAvailable = true;

            foreach (var video in page.Videos)
                Items.Add(new(video));

            ItemsCount = Items.Count;
            FormattedDuration = FormatTotalDuration();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task LoadMoreAsync()
    {
        IsMoreLoading = true;

        try
        {
            if (string.IsNullOrEmpty(_token))
            {
                IsMoreAvailable = false;
                return;
            }

            var page = await nativefy.Playlist.GetVideosNextPageAsync(_token);
            if (!string.IsNullOrEmpty(page.ContinuationToken))
            {
                _token = page.ContinuationToken;
                IsMoreAvailable = true;
            }
            else
                IsMoreAvailable = false;

            foreach (var video in page.Videos)
                Items.Add(new MediaItem(video));

            ItemsCount = Items.Count;
            FormattedDuration = FormatTotalDuration();
        }
        finally
        {
            IsMoreLoading = false;
        }
    }

    private string FormatTotalDuration()
    {
        var hours = 0;
        var minutes = 0;

        foreach (var item in Items)
        {
            hours += item.Duration.Hours;
            minutes += item.Duration.Minutes;
        }

        if (hours >= 1)
            return $"{hours} hr {minutes} min";

        return $"{minutes} min";
    }

    [RelayCommand]
    public void PlayPlaylist()
    {
        WeakReferenceMessenger.Default.Send(new PlayPlaylistMessage(new()
        {
            Id = Id,
            Items = [.. Items],
            ImageUrl = ImageUrl,
            Title = Title,
            Author = Author,
            Url = Url,
        }));
    }

    public void PlayItem(MediaItem item)
    {
        WeakReferenceMessenger.Default.Send(new PlayItemMessage(item));
    }

    [RelayCommand]
    public async Task LikePlaylistAsync()
    {
        playlists.CreatePlaylist(new()
        {
            Id = Id,
            Title = Title,
            ImageUrl = ImageUrl,
            Author = Author,
            Url = Url,
            Items = [.. Items],
        });

        WeakReferenceMessenger.Default.Send(new RefreshPlaylistsMessage());
    }

    public async Task LikeItemAsync(string id)
    {
        var item = Items.FirstOrDefault(i => i.Id == id) ?? throw new InvalidDataException();
        likedMedia.AddToLikes(item);
    }
}
