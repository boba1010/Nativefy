namespace Nativefy.Engine.Playable;

public interface IMedia : IPlayable
{
    TimeSpan Duration { get; }

    string? Views { get; }

    public string AuthorImageUrl { get; }

    public string UploadDate { get; }
}
