using LibVLCSharp.Shared;
using Nativefy.Avalonia.Models;
using Nativefy.Shared.Models.Media;
using System;
using System.Diagnostics;

namespace Nativefy.Avalonia.Playback;

public sealed partial class PlaybackSession : IDisposable
{
    private readonly LibVLC _libVlc;
    private readonly bool _ownsLibVlc;
    private PlaybackItem? _currentItem;
    private bool _isSeeking;
    private bool _disposed;

    public MediaPlayer Player { get; }
    public PlaybackQueue Queue { get; } = new();

    public double Volume
    {
        get => Math.Clamp(Player.Volume / 100.0, 0.0, 1.0);
        set => Player.Volume = (int)Math.Round(Math.Clamp(value, 0.0, 1.0) * 100.0);
    }

    public bool IsPlaying => Player.IsPlaying;

    public TimeSpan NaturalDuration => Player.Length > 0
        ? TimeSpan.FromMilliseconds(Player.Length)
        : TimeSpan.Zero;

    public event Action<MediaItem?>? CurrentItemChanged;
    public event Action? MediaOpened;
    public event Action<Exception?>? MediaFailed;
    public event Action? MediaEnded;

    public event Action<bool>? PlaybackStateChanged;
    public event Action<TimeSpan>? PositionChanged;
    public event Action<TimeSpan>? DurationChanged;
    public event Action? SeekCompleted;

    public PlaybackSession() : this(new LibVLC("--no-video-title-show"), ownsLibVlc: true) { }

    public PlaybackSession(LibVLC libVlc, bool ownsLibVlc = false)
    {
        _libVlc = libVlc ?? throw new ArgumentNullException(nameof(libVlc));
        _ownsLibVlc = ownsLibVlc;
        Player = new MediaPlayer(_libVlc);

        Player.Playing += (_, _) =>
        {
            PlaybackStateChanged?.Invoke(true);
            MediaOpened?.Invoke();
        };
        Player.Paused += (_, _) => PlaybackStateChanged?.Invoke(false);
        Player.Stopped += (_, _) => PlaybackStateChanged?.Invoke(false);
        Player.LengthChanged += (_, e) =>
        {
            if (e.Length > 0)
                DurationChanged?.Invoke(TimeSpan.FromMilliseconds(e.Length));
        };
        Player.EncounteredError += (_, _) =>
        {
            Debug.WriteLine("LibVLC playback error encountered.");
            MediaFailed?.Invoke(new InvalidOperationException("LibVLC encountered a playback error."));
        };
        Player.EndReached += (_, _) => MediaEnded?.Invoke();

        Player.TimeChanged += (_, e) =>
        {
            if (e.Time >= 0)
                PositionChanged?.Invoke(TimeSpan.FromMilliseconds(e.Time));

            if (_isSeeking)
            {
                _isSeeking = false;
                SeekCompleted?.Invoke();
            }
        };

        Player.SeekableChanged += (_, e) =>
        {
            if (e.Seekable != 0 && _isSeeking)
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
        Player.Stop();

        foreach (var item in Queue.Items)
            item.Dispose();

        Queue.Items.Clear();
        _currentItem = null;
        CurrentItemChanged?.Invoke(null);
    }

    public void Play()
    {
        if (_currentItem is null)
            return;

        // If stopped or ended (e.g. RepeatOne), pass Media explicitly to restart cleanly
        if (Player.State is VLCState.Ended or VLCState.Stopped or VLCState.NothingSpecial)
            Player.Play(_currentItem.Media);
        else
            Player.Play();
    }

    public void Pause() => Player.Pause();

    public void Seek(TimeSpan position)
    {
        if (!Player.IsSeekable)
            return;

        _isSeeking = true;
        Player.Time = Math.Max(0, (long)position.TotalMilliseconds);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        ClearQueue();
        Player.Dispose();

        if (_ownsLibVlc)
            _libVlc.Dispose();
    }
}