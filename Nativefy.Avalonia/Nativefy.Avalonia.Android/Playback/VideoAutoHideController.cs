using Android.OS;
using Android.Views;
using System;

namespace Nativefy.Avalonia.Playback;

internal sealed class VideoAutoHideController : IDisposable
{
    private const long AutoHideDelayMs = 3000;

    private readonly View?[] _targets;
    private readonly Func<bool> _canAutoHide;
    private Handler? _handler;
    private Java.Lang.Runnable? _hideRunnable;
    private bool _isVisible = true;

    public VideoAutoHideController(View tapTarget, Func<bool> canAutoHide, params View?[] targets)
    {
        _targets = targets;
        _canAutoHide = canAutoHide;
        _handler = new Handler(Looper.MainLooper!);
        _hideRunnable = new Java.Lang.Runnable(() => SetVisible(false, animate: true));

        tapTarget.Clickable = true;
        tapTarget.Click += (_, _) =>
        {
            if (_isVisible)
                SetVisible(false, animate: true);
            else
            {
                SetVisible(true, animate: true);
                ResetTimer();
            }
        };

        ResetTimer();
    }

    public void ResetTimer()
    {
        if (_handler is null || _hideRunnable is null)
            return;

        _handler.RemoveCallbacks(_hideRunnable);
        if (_canAutoHide())
            _handler.PostDelayed(_hideRunnable, AutoHideDelayMs);
    }

    public void CancelTimer()
    {
        if (_handler is not null && _hideRunnable is not null)
            _handler.RemoveCallbacks(_hideRunnable);
    }

    public void ShowAndHold()
    {
        SetVisible(true, animate: true);
        CancelTimer();
    }

    public void SetVisible(bool visible, bool animate)
    {
        if (_isVisible == visible)
            return;

        _isVisible = visible;
        var alpha = visible ? 1f : 0f;
        var duration = animate ? 200L : 0L;

        foreach (var view in _targets)
            AnimateView(view, visible, alpha, duration);
    }

    private static void AnimateView(View? view, bool visible, float targetAlpha, long duration)
    {
        if (view is not { Handle: not 0 })
            return;

        view.Animate()?.Cancel();

        if (visible)
        {
            view.Visibility = ViewStates.Visible;
            view.Animate()?.Alpha(targetAlpha).SetDuration(duration).WithEndAction(null).Start();
        }
        else
        {
            view.Animate()?.Alpha(targetAlpha).SetDuration(duration).WithEndAction(
                new Java.Lang.Runnable(() =>
                {
                    if (view.Handle != IntPtr.Zero)
                        view.Visibility = ViewStates.Gone;
                })).Start();
        }
    }

    public void Dispose()
    {
        CancelTimer();
        _hideRunnable?.Dispose();
        _hideRunnable = null;
        _handler?.Dispose();
        _handler = null;
    }
}
