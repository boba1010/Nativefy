using TubeSharp.Videos;

namespace Nativefy.Engine.Playable;

public sealed class PlayableVideo(YoutubeVideo video) : IMedia
{
    public string Id { get; } = video.Id;

    public string Title { get; } = video.Title;

    public string? ImageUrl { get; } = video.Thumbnail ?? "image.png";

    public string Url { get; } = video.Url;

    public string Author { get; } = video.Channel.Name;

    public TimeSpan Duration { get; } = video.Duration;

    public string? Description { get; } = video.Description;

    public string? Views { get; } = video.Views;

    public string AuthorImageUrl { get; } = video.Channel.AvatarUrl;

    public string UploadDate { get; } = video.UploadDate;
}
