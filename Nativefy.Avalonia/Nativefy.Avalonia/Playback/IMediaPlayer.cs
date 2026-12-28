using System;

namespace Nativefy.Avalonia.Playback;

public interface IMediaPlayer : IDisposable
{
    TimeSpan Duration { get; }
    TimeSpan Position { get; }
    double Volume { get; }
    bool IsPlaying { get; }

    event Action? Playing;
    event Action? Paused;
    event Action? Stopped;
    event Action<TimeSpan>? DurationChanged;
    event Action<Exception>? Failed;
    event Action? EOF;
    event Action<TimeSpan>? PositionChanged;
    event Action? SeekCompleted;

    void Play(string audio, string video);
    void Pause();
    void Resume();
    void Stop();
    void SeekTo(TimeSpan position);
    void SetVolume(double value);
}
