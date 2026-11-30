using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Messages;
using Nativefy.Shared.Models;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.LocalMetadata;
using System.Collections.ObjectModel;

namespace Nativefy.ViewModels;

public sealed partial class ShellViewModel : ObservableObject
{
    private readonly IPlaylistsService playlistsService;

    public ObservableCollection<SidebarMenuItem> MenuItems { get; } = [];

    public ObservableCollection<Notification> Notifications { get; } = [];

    [ObservableProperty]
    public partial int NotificationCount { get; set; }

    [ObservableProperty]
    public partial bool IsPlayerbarVisible { get; set; }

    [ObservableProperty]
    public partial bool IsNotificationsCenterOpen { get; set; }

    public ShellViewModel(IPlaylistsService playlistsService)
    {
        this.playlistsService = playlistsService;

        WeakReferenceMessenger.Default.Register<PlayerBarVisiblityChangedMessage>(this, (r, m) => IsPlayerbarVisible = m.IsVisible);
        WeakReferenceMessenger.Default.Register<NotificationMessage>(this, (r, m) => 
        {
            foreach (var notification in Notifications)
            {
                if (notification.Id == m.Notification.Id)
                {
                    notification.Message = m.Notification.Message;
                    notification.Title = m.Notification.Title;
                    return;
                }
            }

            Notifications.Insert(0, m.Notification);

            int count = 0;

            foreach (var notification in Notifications)
            {
                if (IsNotificationsCenterOpen)
                {
                    notification.Read = true;
                    count++;
                }
                else if (!notification.Read)
                    count++;
            }

            NotificationCount = count;
        });
    }

    public void ClearUnreadCount()
    {
        foreach (var notification in Notifications)
            notification.Read = true;

        NotificationCount = 0;
    }

    public void LoadPlaylists()
    {
        MenuItems.Clear();
        var playlists = playlistsService.GetPlaylists();

        foreach (var playlist in playlists)
        {
            MenuItems.Add(new()
            {
                Text = playlist.Title,
                ImageUrl = playlist.ImageUrl,
                Tag = playlist.Id,
            });
        }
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