using Android.Content;
using Android.Content.Res;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Text;
using Android.Views;
using Android.Widget;
using AndroidX.Media3.UI;
using Avalonia;
using Avalonia.Android;
using Avalonia.Controls;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using AndroidApp = Android.App.Application;
using WidgetOrientation = Android.Widget.Orientation;
using AndroidProgressBar = Android.Widget.ProgressBar;

namespace Nativefy.Avalonia.Playback;

public sealed class AndroidVideoHost(
    ExoPlayerMediaPlayer player,
    bool isFullscreen = false,
    Action? onPlayPause = null,
    Action? onPrevious = null,
    Action? onNext = null,
    Action? onFullscreen = null,
    Action? onClose = null) : NativeControlHost
{
    private readonly ExoPlayerMediaPlayer _mediaPlayer = player;
    private readonly List<Java.Lang.Object> _nativeViews = [];

    private FrameLayout? _root;
    private AspectRatioFrameLayout? _aspectContainer;
    private TextureView? _textureView;
    private AndroidProgressBar? _loadingSpinner;
    private TextView? _titleText;
    private ImageButton? _playPauseButton;
    private SeekBar? _seekBar;
    private TextView? _positionText;
    private TextView? _durationText;
    private VideoAutoHideController? _autoHide;
    private bool _isScrubbing;
    private string _videoTitle = string.Empty;

    public string VideoTitle
    {
        get => _videoTitle;
        set
        {
            _videoTitle = value ?? string.Empty;
            if (_titleText is { Handle: not 0 })
                _titleText.Text = _videoTitle;
        }
    }

    protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
    {
        var context = AndroidApp.Context;
        var density = context.Resources!.DisplayMetrics!.Density;

        _root = Track(new FrameLayout(context)
        {
            Background = new ColorDrawable(Color.Black)
        });

        _aspectContainer = Track(new AspectRatioFrameLayout(context)
        {
            ResizeMode = AspectRatioFrameLayout.ResizeModeFit
        });

        _textureView = Track(new TextureView(context));
        _aspectContainer.AddView(_textureView, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.MatchParent,
            GravityFlags.Center));

        _root.AddView(_aspectContainer, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.MatchParent,
            GravityFlags.Center));

        var spinnerSize = (int)((isFullscreen ? 44 : 26) * density);
        _loadingSpinner = Track(new AndroidProgressBar(context)
        {
            Indeterminate = true,
            IndeterminateTintList = ColorStateList.ValueOf(Color.White),
            Visibility = _mediaPlayer.IsBuffering ? ViewStates.Visible : ViewStates.Gone
        });
        _root.AddView(_loadingSpinner, new FrameLayout.LayoutParams(spinnerSize, spinnerSize, GravityFlags.Center));

        if (isFullscreen)
            BuildFullscreenHud(context, density);
        else
            BuildMiniHud(context);

        _mediaPlayer.Playing += OnPlaybackStateUpdated;
        _mediaPlayer.Paused += OnPlaybackStateUpdated;
        _mediaPlayer.BufferingChanged += OnBufferingChanged;
        _mediaPlayer.PositionChanged += OnPositionChanged;
        _mediaPlayer.DurationChanged += OnDurationChanged;

        if (IsEffectivelyVisible)
            _mediaPlayer.AttachTextureView(_textureView, _aspectContainer);

        return new AndroidViewControlHandle(_root);
    }

    private void BuildMiniHud(Context context)
    {
        if (_root is null) return;

        if (onFullscreen is not null)
        {
            var expandBtn = Track(VideoOverlayIcons.CreateCircleButton(context, VideoOverlayIcons.DrawExpand, 28));
            expandBtn.Click += (_, _) => onFullscreen();
            _root.AddView(expandBtn, new FrameLayout.LayoutParams(
                expandBtn.LayoutParameters!.Width,
                expandBtn.LayoutParameters.Height,
                GravityFlags.Top | GravityFlags.Start));
        }

        if (onClose is not null)
        {
            var closeBtn = Track(VideoOverlayIcons.CreateCircleButton(context, VideoOverlayIcons.DrawClose, 28));
            closeBtn.Click += (_, _) => onClose();
            _root.AddView(closeBtn, new FrameLayout.LayoutParams(
                closeBtn.LayoutParameters!.Width,
                closeBtn.LayoutParameters.Height,
                GravityFlags.Top | GravityFlags.End));
        }

        if (onPlayPause is not null)
        {
            _playPauseButton = Track(VideoOverlayIcons.CreateCircleButton(
                context,
                (c, p, s) => { if (_mediaPlayer.IsPlaying) VideoOverlayIcons.DrawPause(c, p, s); else VideoOverlayIcons.DrawPlay(c, p, s); },
                32));
            _playPauseButton.Visibility = _mediaPlayer.IsBuffering ? ViewStates.Gone : ViewStates.Visible;
            _playPauseButton.Click += (_, _) =>
            {
                onPlayPause();
                OnPlaybackStateUpdated();
            };

            _root.AddView(_playPauseButton, new FrameLayout.LayoutParams(
                _playPauseButton.LayoutParameters!.Width,
                _playPauseButton.LayoutParameters.Height,
                GravityFlags.Bottom | GravityFlags.CenterHorizontal));
        }
    }

    private void BuildFullscreenHud(Context context, float density)
    {
        if (_root is null) return;

        var topScrim = BuildTopBar(context, density);
        var bottomScrim = BuildBottomBar(context, density);

        _root.AddView(topScrim, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent,
            GravityFlags.Top));

        _root.AddView(bottomScrim, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent,
            GravityFlags.Bottom));

        _autoHide = new VideoAutoHideController(
            _root,
            () => _mediaPlayer.IsPlaying && !_isScrubbing,
            topScrim,
            bottomScrim);
    }

    private LinearLayout BuildTopBar(Context context, float density)
    {
        var topScrim = Track(new LinearLayout(context)
        {
            Orientation = WidgetOrientation.Horizontal,
            Background = new GradientDrawable(
                GradientDrawable.Orientation.TopBottom,
                [Color.Argb(200, 0, 0, 0), Color.Transparent])
        });
        topScrim.SetGravity(GravityFlags.CenterVertical);

        var titleMargin = (int)(12 * density);

        if (onFullscreen is not null)
        {
            var collapseBtn = Track(VideoOverlayIcons.CreateCircleButton(context, VideoOverlayIcons.DrawCollapse, 36));
            collapseBtn.Click += (_, _) => onFullscreen();
            topScrim.AddView(collapseBtn);
        }

        _titleText = Track(new TextView(context)
        {
            Text = _videoTitle,
            TextSize = 15f,
            Ellipsize = TextUtils.TruncateAt.End
        });
        _titleText.SetSingleLine(true);
        _titleText.SetTypeface(Typeface.DefaultBold, TypefaceStyle.Bold);
        _titleText.SetTextColor(Color.White);

        topScrim.AddView(_titleText, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
        {
            LeftMargin = titleMargin,
            RightMargin = titleMargin
        });

        if (onClose is not null)
        {
            var closeBtn = Track(VideoOverlayIcons.CreateCircleButton(context, VideoOverlayIcons.DrawClose, 36));
            closeBtn.Click += (_, _) => onClose();
            topScrim.AddView(closeBtn);
        }

        return topScrim;
    }

    private LinearLayout BuildBottomBar(Context context, float density)
    {
        var bottomScrim = Track(new LinearLayout(context)
        {
            Orientation = WidgetOrientation.Vertical,
            Background = new GradientDrawable(
                GradientDrawable.Orientation.BottomTop,
                [Color.Argb(215, 0, 0, 0), Color.Transparent])
        });

        var seekRow = Track(new LinearLayout(context) { Orientation = WidgetOrientation.Horizontal });
        seekRow.SetGravity(GravityFlags.CenterVertical);

        var sidePad = (int)(12 * density);
        seekRow.SetPadding(sidePad, (int)(12 * density), sidePad, 0);

        _positionText = Track(CreateTimeLabel(context, FormatTime(_mediaPlayer.Position)));
        _durationText = Track(CreateTimeLabel(context, FormatTime(_mediaPlayer.Duration)));

        _seekBar = Track(new SeekBar(context)
        {
            Max = Math.Max(1, (int)_mediaPlayer.Duration.TotalMilliseconds),
            Progress = Math.Max(0, (int)_mediaPlayer.Position.TotalMilliseconds),
            ProgressTintList = ColorStateList.ValueOf(Color.White),
            ThumbTintList = ColorStateList.ValueOf(Color.White),
            ProgressBackgroundTintList = ColorStateList.ValueOf(Color.Argb(90, 255, 255, 255))
        });

        _seekBar.StartTrackingTouch += (_, _) =>
        {
            _isScrubbing = true;
            _autoHide?.CancelTimer();
        };
        _seekBar.ProgressChanged += (_, e) =>
        {
            if (e.FromUser && _positionText is not null)
                _positionText.Text = FormatTime(TimeSpan.FromMilliseconds(e.Progress));
        };
        _seekBar.StopTrackingTouch += (_, _) =>
        {
            _isScrubbing = false;
            _mediaPlayer.SeekTo(TimeSpan.FromMilliseconds(_seekBar.Progress));
            _autoHide?.ResetTimer();
        };

        seekRow.AddView(_positionText);
        seekRow.AddView(_seekBar, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
        seekRow.AddView(_durationText);

        var transportRow = Track(new LinearLayout(context) { Orientation = WidgetOrientation.Horizontal });
        transportRow.SetGravity(GravityFlags.Center);
        transportRow.SetPadding(0, (int)(4 * density), 0, (int)(6 * density));

        var gap = (int)(18 * density);

        if (onPrevious is not null)
        {
            var prevBtn = Track(VideoOverlayIcons.CreateCircleButton(context, VideoOverlayIcons.DrawPrevious, 38));
            prevBtn.Click += (_, _) =>
            {
                onPrevious();
                _autoHide?.ResetTimer();
            };
            transportRow.AddView(prevBtn);
        }

        if (onPlayPause is not null)
        {
            _playPauseButton = Track(VideoOverlayIcons.CreateCircleButton(
                context,
                (c, p, s) => { if (_mediaPlayer.IsPlaying) VideoOverlayIcons.DrawPause(c, p, s); else VideoOverlayIcons.DrawPlay(c, p, s); },
                46));
            _playPauseButton.Click += (_, _) =>
            {
                onPlayPause();
                OnPlaybackStateUpdated();
            };

            var lp = new LinearLayout.LayoutParams(
                _playPauseButton.LayoutParameters!.Width,
                _playPauseButton.LayoutParameters.Height);
            if (onPrevious is not null) lp.LeftMargin = gap;
            if (onNext is not null) lp.RightMargin = gap;
            transportRow.AddView(_playPauseButton, lp);
        }

        if (onNext is not null)
        {
            var nextBtn = Track(VideoOverlayIcons.CreateCircleButton(context, VideoOverlayIcons.DrawNext, 38));
            nextBtn.Click += (_, _) =>
            {
                onNext();
                _autoHide?.ResetTimer();
            };
            transportRow.AddView(nextBtn);
        }

        bottomScrim.AddView(seekRow);
        bottomScrim.AddView(transportRow);
        return bottomScrim;
    }

    private void OnPlaybackStateUpdated()
    {
        _playPauseButton?.Invalidate();

        if (!isFullscreen)
            return;

        if (_mediaPlayer.IsPlaying)
            _autoHide?.ResetTimer();
        else
            _autoHide?.ShowAndHold();
    }

    private void OnBufferingChanged(bool isBuffering)
    {
        if (_loadingSpinner is { Handle: not 0 })
            _loadingSpinner.Visibility = isBuffering ? ViewStates.Visible : ViewStates.Gone;

        if (!isFullscreen && _playPauseButton is { Handle: not 0 })
            _playPauseButton.Visibility = isBuffering ? ViewStates.Gone : ViewStates.Visible;
    }

    private void OnDurationChanged(TimeSpan duration)
    {
        if (_seekBar is { Handle: not 0 })
            _seekBar.Max = Math.Max(1, (int)duration.TotalMilliseconds);
        if (_durationText is { Handle: not 0 })
            _durationText.Text = FormatTime(duration);
    }

    private void OnPositionChanged(TimeSpan position)
    {
        if (_isScrubbing) return;
        if (_seekBar is { Handle: not 0 })
        {
            if (_seekBar.Max <= 1 && _mediaPlayer.Duration > TimeSpan.Zero)
                _seekBar.Max = (int)_mediaPlayer.Duration.TotalMilliseconds;
            _seekBar.Progress = Math.Max(0, (int)position.TotalMilliseconds);
        }
        if (_positionText is { Handle: not 0 })
            _positionText.Text = FormatTime(position);
    }

    private static TextView CreateTimeLabel(Context context, string initial)
    {
        var tv = new TextView(context)
        {
            Text = initial,
            TextSize = 12f
        };
        tv.SetTextColor(Color.Argb(220, 255, 255, 255));
        return tv;
    }

    private static string FormatTime(TimeSpan ts) =>
        ts.TotalHours >= 1 ? ts.ToString(@"h\:mm\:ss") : ts.ToString(@"m\:ss");

    private T Track<T>(T view) where T : Java.Lang.Object
    {
        _nativeViews.Add(view);
        return view;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsVisibleProperty &&
            _textureView is { Handle: not 0 } &&
            _aspectContainer is not null)
        {
            if (IsEffectivelyVisible)
                _mediaPlayer.AttachTextureView(_textureView, _aspectContainer);
            else
                _mediaPlayer.DetachTextureView(_textureView);
        }
    }

    protected override void DestroyNativeControlCore(IPlatformHandle control)
    {
        _mediaPlayer.Playing -= OnPlaybackStateUpdated;
        _mediaPlayer.Paused -= OnPlaybackStateUpdated;
        _mediaPlayer.BufferingChanged -= OnBufferingChanged;
        _mediaPlayer.PositionChanged -= OnPositionChanged;
        _mediaPlayer.DurationChanged -= OnDurationChanged;

        _autoHide?.Dispose();
        _autoHide = null;

        if (_textureView is { Handle: not 0 })
            _mediaPlayer.DetachTextureViewImmediate(_textureView);

        for (var i = _nativeViews.Count - 1; i >= 0; i--)
        {
            if (_nativeViews[i].Handle != IntPtr.Zero)
                _nativeViews[i].Dispose();
        }
        _nativeViews.Clear();

        _textureView = null;
        _aspectContainer = null;
        _root = null;
        base.DestroyNativeControlCore(control);
    }
}
