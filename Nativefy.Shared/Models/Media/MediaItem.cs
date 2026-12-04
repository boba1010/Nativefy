using Nativefy.Engine;
using Nativefy.Engine.Playable;

namespace Nativefy.Shared.Models.Media;

public sealed class MediaItem
{
    public string Id { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public string AuthorImageUrl { get; set; } = null!;

    public DateTime AddedDate { get; set; } = DateTime.Now;

    public TimeSpan Duration { get; set; }

    public string? Views { get; set; }

    public string UploadDate { get; set; } = null!;

    public MediaItem()
    {
    }

    public MediaItem(HistoryMediaItem item)
    {
        Id = item.Id;
        Url = item.Url;
        ImageUrl = item.ImageUrl ?? "ms-appx:///image.png";
        Title = item.Title;
        Author = item.Author;
        Duration = item.Duration;
        Views = item.Views;
        UploadDate = item.UploadDate;
        AuthorImageUrl = item.AuthorImageUrl;
    }

    public MediaItem(FeedResult feed)
    {
        Id = feed.Id;
        Url = feed.Url;
        ImageUrl = feed.ImageUrl ?? "ms-appx:///image.png";
        Title = feed.Title;
        Author = feed.Author;
        Duration = feed.Duration;
        Views = feed.Views;
        UploadDate = feed.UploadDate;
        AuthorImageUrl = feed.AuthorImageUrl;
    }

    public MediaItem(PlayableVideo video)
    {
        Id = video.Id;
        Url = video.Url;
        ImageUrl = video.ImageUrl ?? "ms-appx:///image.png";
        Title = video.Title;
        Author = video.Author;
        Duration = video.Duration;
        Views = video.Views;
        UploadDate = video.UploadDate;
        AuthorImageUrl = video.AuthorImageUrl;
    }
}
