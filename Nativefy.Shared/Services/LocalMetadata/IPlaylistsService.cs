using Nativefy.Shared.Models.Media;

namespace Nativefy.Shared.Services.LocalMetadata;

public interface IPlaylistsService
{
    public List<LocalPlaylist> GetPlaylists();
    public List<LocalPlaylist> GetPlaylistsMetadata();
    public LocalPlaylist? GetPlaylistById(string id);
    public void CreatePlaylist(LocalPlaylist playlist);
    public void DeletePlaylist(string id);
    public void UpdatePlaylist(LocalPlaylist playlist);
    public bool Exists(string id);
}
