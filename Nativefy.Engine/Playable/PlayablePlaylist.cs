using TubeSharp.Playlists;

namespace Nativefy.Engine.Playable;

public sealed class PlayablePlaylist(YoutubePlaylist playlist) : IPlayable
{
    public string Id { get; } = playlist.Id;
    public string Title { get; } = playlist.Title;
    public string ImageUrl { get; } = playlist.Thumbnail;
    public string Url { get; } = playlist.Url;
    public string Author { get; } = playlist.Channel?.Name ?? "Unknown Creator";
    public string? Description { get; } = playlist.Description;
}