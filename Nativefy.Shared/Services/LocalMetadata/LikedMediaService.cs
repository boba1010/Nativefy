using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Storage;

namespace Nativefy.Shared.Services.LocalMetadata;

public sealed class LikedMediaService : ILikedMediaService
{
    public void AddToLikes(MediaItem item)
    {
        var playlist = NativefyDatabaseProvider.LikedMedia;
        if (playlist == null)
            return;

        if (!playlist.Items.Exists(x => x.Id == item.Id))
        {
            playlist.Items.Add(item);
            playlist.UpdatedAt = DateTime.UtcNow;

            NativefyDatabaseProvider.SaveLikedMediaChanges();
        }
    }

    public LikedMediaPlaylist? GetLikedMedia()
    {
        var playlist = NativefyDatabaseProvider.LikedMedia;
        return playlist;
    }

    public void RemoveFromLiked(string id)
    {
        var playlist = NativefyDatabaseProvider.LikedMedia;

        if (playlist != null)
        {
            int removedCount = playlist.Items.RemoveAll(x => x.Id == id);
            if (removedCount > 0)
            {
                playlist.UpdatedAt = DateTime.UtcNow;
                NativefyDatabaseProvider.SaveChanges();
            }
        }
    }
}
