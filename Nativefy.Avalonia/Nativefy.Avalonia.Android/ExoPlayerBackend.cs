using Android.Views;
using AndroidX.Media3.Common;
using AndroidX.Media3.DataSource;
using AndroidX.Media3.ExoPlayer;
using AndroidX.Media3.ExoPlayer.Source;
using AndroidX.Media3.UI;
using Avalonia.Threading;
using Nativefy.Avalonia.Playback;
using System;

namespace Nativefy.Avalonia;

public sealed class ExoPlayerMediaPlayer : Java.Lang.Object, IMediaPlayer, IPlayerListener
{
    private const int StateIdle = 1;
    private const int StateBuffering = 2;
    private const int StateReady = 3;
    private const int StateEnded = 4;

    private readonly DispatcherTimer _positionTimer;
    private readonly DefaultHttpDataSource.Factory _httpFactory;
    private int _playGeneration;
    private TextureView? _activeTextureView;
    private AspectRatioFrameLayout? _activeContainer;

    public IExoPlayer Player { get; } = null!;

    public ExoPlayerMediaPlayer()
    {
        var context = global::Android.App.Application.Context;

        _httpFactory = new DefaultHttpDataSource.Factory()
            .SetUserAgent("Mozilla/5.0 (Linux; Android 14) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Mobile Safari/537.36")?
            .SetConnectTimeoutMs(20_000)?
            .SetReadTimeoutMs(20_000)?
            .SetAllowCrossProtocolRedirects(true)!;

        var mediaSourceFactory = new DefaultMediaSourceFactory(context)
            .SetDataSourceFactory(_httpFactory);

        Player = new ExoPlayerBuilder(context)
            .SetMediaSourceFactory(mediaSourceFactory)?
            .Build()!;

        Player.SetWakeMode(C.WakeModeNetwork);
        Player?.AddListener(this);

        // ExoPlayer doesn't emit a continuous position event, so poll on UIThread while playing
        _positionTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(250), DispatcherPriority.Normal, (_, _) =>
        {
            if (IsPlaying)
                PositionChanged?.Invoke(Position);
        });
    }

    public TimeSpan Duration => Player.Duration > 0 ? TimeSpan.FromMilliseconds(Player.Duration) : TimeSpan.Zero;
    public TimeSpan Position => Player.CurrentPosition > 0 ? TimeSpan.FromMilliseconds(Player.CurrentPosition) : TimeSpan.Zero;
    public double Volume => Player.Volume;
    public bool IsPlaying => Player.IsPlaying;
    public bool IsBuffering { get; private set; }

    public event Action? Playing;
    public event Action? Paused;
    public event Action? Stopped;
    public event Action<TimeSpan>? DurationChanged;
    public event Action<Exception>? Failed;
    public event Action? EOF;
    public event Action<TimeSpan>? PositionChanged;
    public event Action? SeekCompleted;
    public event Action<bool>? BufferingChanged;

    public void AttachTextureView(TextureView view, AspectRatioFrameLayout container)
    {
        RunOnUiThread(() =>
        {
            if (view.Handle == IntPtr.Zero || ReferenceEquals(_activeTextureView, view))
                return;

            if (_activeTextureView is { Handle: not 0 })
                Player.ClearVideoTextureView(_activeTextureView);

            _activeTextureView = view;
            _activeContainer = container;
            Player.SetVideoTextureView(view);

            var size = Player.VideoSize;
            if (size?.Width > 0 && size.Height > 0)
                container.SetAspectRatio((size.Width * size.PixelWidthHeightRatio) / size.Height);
        });
    }

    public void DetachTextureView(TextureView view) =>
        RunOnUiThread(() => DetachTextureViewCore(view));

    public void DetachTextureViewImmediate(TextureView view)
    {
        if (Dispatcher.UIThread.CheckAccess())
            DetachTextureViewCore(view);
        else
            Dispatcher.UIThread.Invoke(() => DetachTextureViewCore(view));
    }

    private void DetachTextureViewCore(TextureView view)
    {
        if (!ReferenceEquals(_activeTextureView, view))
            return;

        if (view.Handle != IntPtr.Zero)
            Player.ClearVideoTextureView(view);

        _activeTextureView = null;
        _activeContainer = null;
    }

    public void Play(string audio, string video)
    {
        var generation = System.Threading.Interlocked.Increment(ref _playGeneration);

        RunOnUiThread(() =>
        {
            // Ignore stale Play() calls if Stop() or a newer Play() was called before this ran
            if (generation != _playGeneration)
                return;

            Player.Stop();
            Player.ClearMediaItems();

            if (string.IsNullOrEmpty(audio) || string.Equals(audio, video, StringComparison.Ordinal))
            {
                var target = !string.IsNullOrEmpty(video) ? video : audio;
                Player.SetMediaItem(MediaItem.FromUri(target));
            }
            else
            {
                var videoSource = new ProgressiveMediaSource.Factory(_httpFactory)
                    .CreateMediaSource(MediaItem.FromUri(video));
                var audioSource = new ProgressiveMediaSource.Factory(_httpFactory)
                    .CreateMediaSource(MediaItem.FromUri(audio));

                Player.SetMediaSource(new MergingMediaSource(videoSource!, audioSource!));
            }

            Player.Prepare();
            Player.Play();
        });
    }

    public void Pause() => Dispatcher.UIThread.Post(() => Player.Pause());
    public void Resume() => Dispatcher.UIThread.Post(() => Player.Play());
    public void Stop()
    {
        System.Threading.Interlocked.Increment(ref _playGeneration);

        RunOnUiThread(() =>
        {
            Player.Stop();
            Player.ClearMediaItems();
        });
    }

    public void SeekTo(TimeSpan position)
    {
        Dispatcher.UIThread.Post(() =>
        {
            Player.SeekTo((long)position.TotalMilliseconds);
            SeekCompleted?.Invoke();
        });
    }

    public void SetVolume(double value) =>
        Dispatcher.UIThread.Post(() => Player.Volume = (float)Math.Clamp(value, 0.0, 1.0));

    // --- IPlayerListener callbacks ---
    public void OnIsPlayingChanged(bool isPlaying)
    {
        if (isPlaying)
        {
            _positionTimer.Start();
            Playing?.Invoke();
        }
        else
        {
            _positionTimer.Stop();
            if (Player.PlaybackState != StateEnded)
                Paused?.Invoke();
        }
    }

    public void OnPlaybackStateChanged(int playbackState)
    {
        var buffering = playbackState == StateBuffering;
        if (IsBuffering != buffering)
        {
            IsBuffering = buffering;
            BufferingChanged?.Invoke(buffering);
        }

        switch (playbackState)
        {
            case StateReady:
                DurationChanged?.Invoke(Duration);
                break;
            case StateEnded:
                _positionTimer.Stop();
                EOF?.Invoke();
                break;
            case StateIdle:
                _positionTimer.Stop();
                Stopped?.Invoke();
                break;
        }
    }

    public void OnPlayerError(PlaybackException? error)
    {
        _positionTimer.Stop();
        var details = error?.Cause?.ToString() ?? error?.Message ?? "ExoPlayer playback failed.";
        System.Diagnostics.Debug.WriteLine($"[ExoPlayer Error] Code={error?.ErrorCode}: {details}");
        Failed?.Invoke(new Exception(details));
    }

    public void OnVideoSizeChanged(VideoSize? videoSize)
    {
        if (_activeContainer is { Handle: not 0 } && videoSize?.Width > 0 && videoSize.Height > 0)
            _activeContainer.SetAspectRatio((videoSize.Width * videoSize.PixelWidthHeightRatio) / videoSize.Height);
    }

    private static void RunOnUiThread(Action action)
    {
        if (Dispatcher.UIThread.CheckAccess())
            action();
        else
            Dispatcher.UIThread.Post(action);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _positionTimer.Stop();
            Player.RemoveListener(this);
            Player.Release();
            Player.Dispose();
        }
        base.Dispose(disposing);
    }
}