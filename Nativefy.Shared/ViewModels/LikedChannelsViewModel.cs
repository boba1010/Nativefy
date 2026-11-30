using CommunityToolkit.Mvvm.ComponentModel;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.LocalMetadata;
using System.Collections.ObjectModel;

namespace Nativefy.Shared.ViewModels;

public sealed partial class LikedChannelsViewModel(ILikedChannelsService likedChannels) : ObservableObject
{
    public ObservableCollection<Channel> Channels { get; } = [];

    public void LoadChannels()
    {
        Channels.Clear();

        var channels = likedChannels.GetChannels();
        foreach (var channel in channels)
            Channels.Add(channel);
    }

    public void UnlikeChannel(string id)
    {
        if (likedChannels.TryRemoveFromLikes(id, out _))
            LoadChannels();
    }
}
