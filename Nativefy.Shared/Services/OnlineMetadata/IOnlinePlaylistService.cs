using Nativefy.Shared.Models.Media;
using System.Threading.Tasks;

namespace Nativefy.Shared.Services.OnlineMetadata;

public interface IOnlinePlaylistService
{
    public Task<Playlist> GetPlaylistAsync(string id);
}
