using Nativefy.Avalonia.Models;
using Nativefy.Shared.Models.Media;
using System;
using System.Diagnostics;

namespace Nativefy.Avalonia.Playback;

public sealed partial class PlaybackSession : IDisposable
{
    private PlaybackItem? _currentItem;
    private bool _isSeeking;
    private bool _disposed;
    private IMediaPlayer _player;

    public PlaybackQueue Queue { get; } = new();

    public double Volume
    {
        get => Math.Clamp(_player.Volume / 100.0, 0.0, 1.0);
        set => _player.SetVolume((int)Math.Round(Math.Clamp(value, 0.0, 1.0) * 100.0));
    }

    public bool IsPlaying => _player.IsPlaying;

    public TimeSpan NaturalDuration => _player.Duration;

    public event Action<MediaItem?>? CurrentItemChanged;
    public event Action? MediaOpened;
    public event Action<Exception?>? MediaFailed;
    public event Action? MediaEnded;

    public event Action<bool>? PlaybackStateChanged;
    public event Action<TimeSpan>? PositionChanged;
    public event Action<TimeSpan>? DurationChanged;
    public event Action? SeekCompleted;

    public PlaybackSession(IMediaPlayer mediaPlayer)
    {
        _player = mediaPlayer;

        _player.Playing += () =>
        {
            PlaybackStateChanged?.Invoke(true);
            MediaOpened?.Invoke();
        };
        _player.Paused += () => PlaybackStateChanged?.Invoke(false);
        _player.Stopped += () => PlaybackStateChanged?.Invoke(false);
        _player.DurationChanged += duration =>
        {
            DurationChanged?.Invoke(duration);
        };
        _player.Failed += ex =>
        {
            Debug.WriteLine("LibVLC playback error encountered.");
            MediaFailed?.Invoke(new InvalidOperationException("LibVLC encountered a playback error."));
        };
        _player.EOF += () => MediaEnded?.Invoke();

        _player.PositionChanged += position =>
        {
            PositionChanged?.Invoke(position);

            if (_isSeeking)
            {
                _isSeeking = false;
                SeekCompleted?.Invoke();
            }
        };

        _player.SeekCompleted += () =>
        {
            if (_isSeeking)
            {
                _isSeeking = false;
                SeekCompleted?.Invoke();
            }
        };
    }

    public void Enqueue(PlaybackItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        Queue.Items.Add(item);
        _currentItem = item;
        CurrentItemChanged?.Invoke(item.Metadata);
    }

    public void ClearQueue()
    {
        _player.Stop();

        Queue.Items.Clear();
        _currentItem = null;
        CurrentItemChanged?.Invoke(null);
    }

    public void Play()
    {
        if (_currentItem is null)
            return;

        _player.Resume();
    }

    public void Play(string audioUrl, string videoUrl)
    {
        _player.Play(audioUrl, videoUrl);
    }

    public void Pause()
    {
        if (IsPlaying)
            _player.Pause();
    }

    public void Stop() => _player.Stop();

    public void Seek(TimeSpan position)
    {
        _isSeeking = true;
        _player.SeekTo(position);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        ClearQueue();
        _player.Dispose();
    }
}