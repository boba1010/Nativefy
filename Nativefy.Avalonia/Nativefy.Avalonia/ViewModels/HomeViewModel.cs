using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Shared.Messages;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.Feed;
using Nativefy.Shared.ViewModels;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.ViewModels;

public sealed partial class HomeViewModel(IFeedService feedService) : BaseViewModel
{
    public ObservableCollection<MediaItem> Feed { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFeedNotEmpty))]
    public partial bool IsFeedEmpty { get; set; } = false;

    public bool IsFeedNotEmpty => !IsFeedEmpty;

    public async Task LoadHomeFeedAsync()
    {
        IsLoading = true;
        try
        {
            Feed.Clear();

            var feed = await feedService.GetFeedAsync();

            IsFeedEmpty = feed.Count == 0;

            if (feed.Count < 8)
            {
                IsFeedEmpty = true;
                return;
            }

            foreach (var feedResult in feed)
                Feed.Add(new(feedResult));
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void Play(MediaItem media)
    {
        WeakReferenceMessenger.Default.Send(new PlayItemMessage(media));
    }
}
