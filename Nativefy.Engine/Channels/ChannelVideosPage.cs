using Nativefy.Engine.Playable;

namespace Nativefy.Engine.Channels;

public sealed record ChannelVideosPage(IReadOnlyList<PlayableVideo> Videos, string? ContinuationToken = null);