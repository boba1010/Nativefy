using Nativefy.Shared.Models.Media;

namespace Nativefy.Shared.Services.LocalMetadata;

public interface ILikedMediaService
{
    public LikedMediaPlaylist? GetLikedMedia();
    public void AddToLikes(MediaItem item);
    public void RemoveFromLiked(string id);
}
