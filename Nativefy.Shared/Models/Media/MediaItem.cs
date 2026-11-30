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
