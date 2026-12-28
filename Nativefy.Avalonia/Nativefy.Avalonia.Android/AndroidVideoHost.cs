using Android.Content;
using Android.Content.Res;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;
using AndroidX.Media3.UI;
using Avalonia;
using Avalonia.Android;
using Avalonia.Controls;
using Avalonia.Platform;
using System;
using AndroidApp = Android.App.Application;
using ResourceDrawable = Android.Resource.Drawable;
using WidgetOrientation = Android.Widget.Orientation;

namespace Nativefy.Avalonia;

public sealed class AndroidVideoHost(
    ExoPlayerMediaPlayer player,
    Action? onPlayPause = null,
    Action? onPrevious = null,
    Action? onNext = null,
    Action? onFullscreen = null,
    Action? onClose = null) : NativeControlHost
{
    private FrameLayout? _root;
    private AspectRatioFrameLayout? _aspectContainer;
    private TextureView? _textureView;
    private LinearLayout? _controlsRow;
    private ImageButton? _playPauseButton;
    private ImageButton? _fullscreenButton;
    private ImageButton? _closeButton;
    private readonly ExoPlayerMediaPlayer _mediaPlayer = player;

    protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
    {
        var context = AndroidApp.Context;
        var isMini = onPrevious is null && onNext is null;

        _root = new FrameLayout(context);

        // 1. Aspect-ratio video container (bottom layer)
        _aspectContainer = new AspectRatioFrameLayout(context)
        {
            ResizeMode = AspectRatioFrameLayout.ResizeModeFit
        };

        _textureView = new TextureView(context);
        _aspectContainer.AddView(_textureView, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.MatchParent,
            GravityFlags.Center));

        _root.AddView(_aspectContainer, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.MatchParent,
            GravityFlags.Center));

        // 2. Top-left Fullscreen button (flush at 0,0)
        if (onFullscreen is not null)
        {
            var cornerSize = isMini ? 26 : 32;
            _fullscreenButton = CreateCircleButton(context, ResourceDrawable.IcMenuCrop, cornerSize);
            _fullscreenButton.Click += (_, _) => onFullscreen();

            _root.AddView(_fullscreenButton, new FrameLayout.LayoutParams(
                _fullscreenButton.LayoutParameters!.Width,
                _fullscreenButton.LayoutParameters.Height,
                GravityFlags.Top | GravityFlags.Start));
        }

        // 3. Top-right Close button (flush at top-right)
        if (onClose is not null)
        {
            var cornerSize = isMini ? 26 : 32;
            _closeButton = CreateCircleButton(context, ResourceDrawable.IcMenuCloseClearCancel, cornerSize);
            _closeButton.Click += (_, _) => onClose();

            _root.AddView(_closeButton, new FrameLayout.LayoutParams(
                _closeButton.LayoutParameters!.Width,
                _closeButton.LayoutParameters.Height,
                GravityFlags.Top | GravityFlags.End));
        }

        // 4. Bottom playback controls (flush at bottom-center)
        if (onPlayPause is not null || onPrevious is not null || onNext is not null)
        {
            _controlsRow = BuildBottomControls(context, isMini);
            _root.AddView(_controlsRow, new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.WrapContent,
                ViewGroup.LayoutParams.WrapContent,
                GravityFlags.Bottom | GravityFlags.CenterHorizontal));
        }

        if (IsEffectivelyVisible)
            _mediaPlayer.AttachTextureView(_textureView, _aspectContainer);

        return new AndroidViewControlHandle(_root);
    }

    private LinearLayout BuildBottomControls(Context context, bool isMini)
    {
        var row = new LinearLayout(context)
        {
            Orientation = WidgetOrientation.Horizontal
        };
        row.SetGravity(GravityFlags.Center);

        var density = context.Resources!.DisplayMetrics!.Density;
        var spacing = (int)((isMini ? 12 : 18) * density);
        var sideSize = isMini ? 28 : 36;
        var playSize = isMini ? 32 : 42;

        if (onPrevious is not null)
        {
            var prevBtn = CreateCircleButton(context, ResourceDrawable.IcMediaPrevious, sideSize);
            prevBtn.Click += (_, _) => onPrevious();
            row.AddView(prevBtn, new LinearLayout.LayoutParams(prevBtn.LayoutParameters!.Width, prevBtn.LayoutParameters.Height));
        }

        if (onPlayPause is not null)
        {
            _playPauseButton = CreateCircleButton(
                context,
                _mediaPlayer.IsPlaying ? ResourceDrawable.IcMediaPause : ResourceDrawable.IcMediaPlay,
                playSize);

            _playPauseButton.Click += (_, _) =>
            {
                onPlayPause();
                UpdatePlayPauseIcon();
            };

            var centerParams = new LinearLayout.LayoutParams(
                _playPauseButton.LayoutParameters!.Width,
                _playPauseButton.LayoutParameters.Height);

            if (onPrevious is not null) centerParams.LeftMargin = spacing;
            if (onNext is not null) centerParams.RightMargin = spacing;

            row.AddView(_playPauseButton, centerParams);

            _mediaPlayer.Playing += UpdatePlayPauseIcon;
            _mediaPlayer.Paused += UpdatePlayPauseIcon;
        }

        if (onNext is not null)
        {
            var nextBtn = CreateCircleButton(context, ResourceDrawable.IcMediaNext, sideSize);
            nextBtn.Click += (_, _) => onNext();
            row.AddView(nextBtn, new LinearLayout.LayoutParams(nextBtn.LayoutParameters!.Width, nextBtn.LayoutParameters.Height));
        }

        return row;
    }

    private void UpdatePlayPauseIcon()
    {
        if (_playPauseButton is { Handle: not 0 })
            _playPauseButton.SetImageResource(_mediaPlayer.IsPlaying
                ? ResourceDrawable.IcMediaPause
                : ResourceDrawable.IcMediaPlay);
    }

    private static ImageButton CreateCircleButton(Context context, int iconResId, int sizeDp)
    {
        var density = context.Resources!.DisplayMetrics!.Density;
        var px = (int)(sizeDp * density);
        var pad = (int)(sizeDp * 0.24f * density);

        var bg = new GradientDrawable();
        bg.SetShape(ShapeType.Oval);
        bg.SetColor(Color.Argb(155, 18, 18, 18));

        var btn = new ImageButton(context)
        {
            Background = bg,
            ImageTintList = ColorStateList.ValueOf(Color.White),
            LayoutParameters = new ViewGroup.LayoutParams(px, px)
        };
        btn.SetPadding(pad, pad, pad, pad);
        btn.SetScaleType(ImageView.ScaleType.FitCenter);
        btn.SetImageResource(iconResId);
        return btn;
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
        _mediaPlayer.Playing -= UpdatePlayPauseIcon;
        _mediaPlayer.Paused -= UpdatePlayPauseIcon;

        if (_textureView is not null)
        {
            if (_textureView.Handle != IntPtr.Zero)
            {
                _mediaPlayer.DetachTextureViewImmediate(_textureView);
                _textureView.Dispose();
            }
            _textureView = null;
        }

        _controlsRow?.Dispose();
        _controlsRow = null;
        _playPauseButton?.Dispose();
        _playPauseButton = null;
        _fullscreenButton?.Dispose();
        _fullscreenButton = null;
        _closeButton?.Dispose();
        _closeButton = null;
        _aspectContainer?.Dispose();
        _aspectContainer = null;
        _root?.Dispose();
        _root = null;
        base.DestroyNativeControlCore(control);
    }
}