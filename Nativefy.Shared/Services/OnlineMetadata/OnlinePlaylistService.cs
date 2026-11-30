using Nativefy.Engine;
using Nativefy.Shared.Models.Media;
using System.Threading.Tasks;

namespace Nativefy.Shared.Services.OnlineMetadata;

public sealed class OnlinePlaylistService(NativefyEngine nativefy) : IOnlinePlaylistService
{
    public async Task<Playlist> GetPlaylistAsync(string id)
    {
        var playlist = await nativefy.Playlist.GetAsync(id);

        var videos = await nativefy.Playlist.GetVideosRangedAsync(id).Take(200).ToListAsync();

        return new()
        {
            Id = playlist.Id,
            Title = playlist.Title,
            ImageUrl = playlist.ImageUrl,
            Url = playlist.Url,
            Author = playlist.Author,
            Items = [.. videos.Select(v => new MediaItem(v))]
        };
    }
}
