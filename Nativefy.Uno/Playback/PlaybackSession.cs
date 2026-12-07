using System.Diagnostics;
using Nativefy.Shared.Models.Media;
using Nativefy.Uno.Views.Controls;
using Windows.Media.Core;
using Windows.Media.Playback;
using WinMediaPlayer = Windows.Media.Playback.MediaPlayer;

namespace Nativefy.Uno.Playback;

/// <summary>
/// Single-item player. The controller owns the queue, so no MediaPlaybackList,
/// no Source.CustomProperties and no PlaybackSession.SeekCompleted
/// (none of them are implemented in Uno's MediaPlayer).
/// </summary>
public sealed partial class PlaybackSession : IDisposable
{
    private static readonly TimeSpan SeekTolerance = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan SeekTimeout = TimeSpan.FromSeconds(1.5);

    private bool _disposed;
    private TimeSpan? _pendingSeek;
    private CancellationTokenSource? _seekTimeoutCts;

    private PlayerTransportControls _transportControls = new();

    public MediaPlayerElement PlayerElement { get; } = new()
    {
        VerticalAlignment = VerticalAlignment.Stretch,
        HorizontalAlignment = HorizontalAlignment.Stretch,
        Stretch = Stretch.Uniform,
        AreTransportControlsEnabled = true,
        AutoPlay = true,
    };

    public WinMediaPlayer Player { get; } = new();

    /// <summary>The item currently loaded (replaces Source.CustomProperties["Metadata"]).</summary>
    public MediaItem? CurrentItem { get; private set; }

    public bool HasSource => Player.Source is not null;

    public double Volume
    {
        get => Player.Volume;
        set => Player.Volume = value;
    }

    public bool IsPlaying => Player.PlaybackSession.PlaybackState is MediaPlaybackState.Playing;

    public TimeSpan NaturalDuration => Player.PlaybackSession.NaturalDuration;

    public event Action<MediaItem?>? CurrentItemChanged;
    public event Action? MediaOpened;
    public event Action<Exception?>? MediaFailed;
    public event Action? MediaEnded;

    public event Action<bool>? PlaybackStateChanged;
    public event Action<TimeSpan>? PositionChanged;
    public event Action<TimeSpan>? DurationChanged;
    public event Action? SeekCompleted;

    public PlaybackSession()
    {
        Player.PlaybackSession.PositionChanged += PlaybackSession_PositionChanged;
        Player.PlaybackSession.PlaybackStateChanged += PlaybackSession_PlaybackStateChanged;

        Player.MediaOpened += Player_MediaOpened;
        Player.MediaFailed += Player_MediaFailed;
        Player.MediaEnded += Player_MediaEnded;

        PlayerElement.TransportControls = _transportControls;
        PlayerElement.SetMediaPlayer(Player);
    }

    /// <summary>Loads one item. Replaces Enqueue + Queue.CurrentItemChanged.</summary>
    public void Load(MediaItem item, MediaSource source)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(source);

        CancelPendingSeek();

        CurrentItem = item;
        Player.Source = source;

        _transportControls.Duration = item.Duration;
        CurrentItemChanged?.Invoke(item);
    }

    /// <summary>Unloads the current item. Replaces ClearQueue.</summary>
    public void Clear()
    {
        CancelPendingSeek();

        bool hadItem = CurrentItem is not null || Player.Source is not null;

        Player.Source = null;
        CurrentItem = null;

        if (hadItem)
            CurrentItemChanged?.Invoke(null);
    }

    public void Play() => Player.Play();

    public void Pause() => Player.Pause();

    /// <summary>
    /// Seeks and raises SeekCompleted once the position lands near the target,
    /// or after a short timeout (Uno may not raise PositionChanged while paused).
    /// </summary>
    public void Seek(TimeSpan position)
    {
        CancelPendingSeek();

        _pendingSeek = position;
        _seekTimeoutCts = new CancellationTokenSource();
        var token = _seekTimeoutCts.Token;

        Player.PlaybackSession.Position = position;

        _ = Task.Delay(SeekTimeout, token).ContinueWith(
            _ => CompleteSeek(),
            token,
            TaskContinuationOptions.OnlyOnRanToCompletion,
            TaskScheduler.Default);
    }

    private void CompleteSeek()
    {
        if (_pendingSeek is null)
            return;

        CancelPendingSeek();
        SeekCompleted?.Invoke();
    }

    private void CancelPendingSeek()
    {
        _pendingSeek = null;
        _seekTimeoutCts?.Cancel();
        _seekTimeoutCts?.Dispose();
        _seekTimeoutCts = null;
    }

    private void Player_MediaOpened(WinMediaPlayer sender, object args)
    {
        DurationChanged?.Invoke(sender.PlaybackSession.NaturalDuration);
        MediaOpened?.Invoke();
    }

    private void Player_MediaFailed(WinMediaPlayer sender, MediaPlayerFailedEventArgs args)
    {
        Debug.WriteLine($"Playback error: {args.Error}");
        Debug.WriteLine($"Extended error: {args.ExtendedErrorCode}");
        Debug.WriteLine($"Message: {args.ErrorMessage}");

        CancelPendingSeek();
        MediaFailed?.Invoke(args.ExtendedErrorCode);
    }

    private void Player_MediaEnded(WinMediaPlayer sender, object args)
    {
        MediaEnded?.Invoke();
    }

    private void PlaybackSession_PlaybackStateChanged(MediaPlaybackSession sender, object args)
    {
        PlaybackStateChanged?.Invoke(sender.PlaybackState is MediaPlaybackState.Playing);
    }

    private void PlaybackSession_PositionChanged(MediaPlaybackSession sender, object args)
    {
        var position = sender.Position;

        if (_pendingSeek is { } target && (position - target).Duration() <= SeekTolerance)
            CompleteSeek();

        PositionChanged?.Invoke(position);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        CancelPendingSeek();

        Player.PlaybackSession.PositionChanged -= PlaybackSession_PositionChanged;
        Player.PlaybackSession.PlaybackStateChanged -= PlaybackSession_PlaybackStateChanged;

        Player.MediaOpened -= Player_MediaOpened;
        Player.MediaFailed -= Player_MediaFailed;
        Player.MediaEnded -= Player_MediaEnded;

        Player.Dispose();
    }
}
