using Nativefy.Engine.Playable;
using TubeSharp;

namespace Nativefy.Engine;

public sealed class PlaylistEngine(YoutubeClient youtube)
{
    public async Task<PlayablePlaylist> GetAsync(string id)
    {
        var ytPlaylist = await youtube.Playlists.GetPlaylistAsync(id);
        return new(ytPlaylist);
    }

    public async Task<PlaylistVideosPage> GetVideosAsync(string id)
    {
        var page = await youtube.Playlists.GetVideosAsync(id);

        var videos = page.Videos.Select(v => new PlayableVideo(v)).ToList();

        return new(videos, page.ContinuationToken);
    }

    public async Task<PlaylistVideosPage> GetVideosNextPageAsync(string continuationToken)
    {
        var page = await youtube.Playlists.GetNextVideosPageAsync(continuationToken);

        var videos = page.Videos.Select(v => new PlayableVideo(v)).ToList();

        return new(videos, page.ContinuationToken);
    }

    public async IAsyncEnumerable<PlayableVideo> GetVideosRangedAsync(string id)
    {
        await foreach (var video in youtube.Playlists.GetVideosRangedAsync(id))
            yield return new(video);
    }
}
