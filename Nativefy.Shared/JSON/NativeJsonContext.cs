using Nativefy.Shared.Models.Media;
using System.Text.Json.Serialization;

namespace Nativefy.Shared.JSON;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(HistoryMediaItem))]
[JsonSerializable(typeof(HistoryPlaylist))]
[JsonSerializable(typeof(LikedMediaPlaylist))]
[JsonSerializable(typeof(List<Playlist>))]
[JsonSerializable(typeof(List<LocalPlaylist>))]
[JsonSerializable(typeof(List<MediaItem>))]
[JsonSerializable(typeof(List<HistoryItem>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(List<Channel>))]
public sealed partial class NativefyJsonContext : JsonSerializerContext
{
}
