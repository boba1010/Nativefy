namespace Nativefy.Engine.Playable;

public sealed record PlaylistVideosPage(List<PlayableVideo> Videos, string? ContinuationToken);
