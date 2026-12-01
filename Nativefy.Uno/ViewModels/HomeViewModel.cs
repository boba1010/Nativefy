using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Engine;
using Nativefy.Shared.Messages;
using Nativefy.Shared.Services.Feed;

namespace Nativefy.Uno.ViewModels;

public sealed partial class HomeViewModel(IFeedService feedService) : BaseViewModel
{
    public ObservableCollection<FeedResult> Feed { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFeedNotEmpty))]
    public partial bool IsFeedEmpty { get; set; } = false;

    public bool IsFeedNotEmpty => !IsFeedEmpty;

    public async Task LoadHomeFeedAsync()
    {
        IsLoading = true;
        try
        {
            var feed = await feedService.GetFeedAsync();

            IsFeedEmpty = feed.Count == 0;

            if (feed.Count < 8)
            {
                IsFeedEmpty = true;
                return;
            }

            foreach (var feedResult in feed)
                Feed.Add(feedResult);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void Play(string id)
    {
        var selectedItem = Feed.FirstOrDefault(f => f.Id == id) ?? throw new InvalidDataException();

        WeakReferenceMessenger.Default.Send(new PlayItemMessage(new()
        {
            Id = id,
            Author = selectedItem.Author,
            ImageUrl = selectedItem.ImageUrl,
            Title = selectedItem.Title,
            Url = selectedItem.Url,
            Duration = selectedItem.Duration,
            AddedDate = DateTime.Now,
        }));
    }
}
