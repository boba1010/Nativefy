using Nativefy.Shared.Storage;
using Nativefy.Shared.Models.Media;

namespace Nativefy.Shared.Services.LocalMetadata;

internal sealed class PlaylistsService : IPlaylistsService
{
    private const string FallbackImageUrl = "music.png";

    public void CreatePlaylist(LocalPlaylist playlist)
    {
        if (string.IsNullOrEmpty(playlist.Title))
            throw new InvalidDataException("Playlist Name must not be null");

        if (string.IsNullOrEmpty(playlist.ImageUrl))
            playlist.ImageUrl = FallbackImageUrl;

        if (NativefyDatabaseProvider.Playlists.Any(p => p.Id == playlist.Id))
            return;

        NativefyDatabaseProvider.Playlists.Add(playlist);
        NativefyDatabaseProvider.SaveChanges();
    }

    public void DeletePlaylist(string id)
    {
        var playlist = NativefyDatabaseProvider.Playlists.FirstOrDefault(p => p.Id == id)
            ?? throw new InvalidOperationException($"Playlist with Id {id} not found");
        NativefyDatabaseProvider.Playlists.Remove(playlist);
        NativefyDatabaseProvider.SaveChanges();
    }

    public bool Exists(string id)
    {
        return NativefyDatabaseProvider.Playlists.FirstOrDefault(p => p.Id == id) != null;
    }

    public LocalPlaylist? GetPlaylistById(string id)
    {
        var playlist = NativefyDatabaseProvider.Playlists.FirstOrDefault(playlist => playlist.Id == id);
        if (playlist is null)
            return null;

        return playlist;
    }

    public List<LocalPlaylist> GetPlaylists()
    {
        var playlists = NativefyDatabaseProvider.Playlists.ToList();
        return playlists;
    }

    public List<LocalPlaylist> GetPlaylistsMetadata()
    {
        var metadata = NativefyDatabaseProvider.Playlists.Select(p => new LocalPlaylist()
        {
            Id = p.Id,
            Author = p.Author,
            CreatedAt = p.CreatedAt,
            ImageUrl = p.ImageUrl,
            Items = [],
            Title = p.Title,
            UpdatedAt = p.UpdatedAt,
            Url = p.Url,
        }).ToList();

        return metadata;
    }

    public void UpdatePlaylist(LocalPlaylist playlist)
    {
        if (string.IsNullOrEmpty(playlist.Title))
            throw new InvalidDataException("Playlist Name must not be null");

        var storedPlaylist = NativefyDatabaseProvider.Playlists.FirstOrDefault(p => p.Id == playlist.Id)
            ?? throw new InvalidOperationException($"Playlist with Id {playlist.Id} not found");

        storedPlaylist.Title = playlist.Title;
        storedPlaylist.ImageUrl = playlist.ImageUrl;
        storedPlaylist.Author = playlist.Author;
        storedPlaylist.Url = playlist.Url;
        storedPlaylist.UpdatedAt = DateTime.UtcNow;

        storedPlaylist.Items.Clear();
        if (playlist.Items is { Count: > 0 })
            storedPlaylist.Items.AddRange(playlist.Items);

        NativefyDatabaseProvider.SaveChanges();
    }

}
