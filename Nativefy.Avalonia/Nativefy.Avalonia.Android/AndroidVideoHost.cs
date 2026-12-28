using Android.App;
using Android.Views;
using AndroidX.Media3.UI;
using Avalonia.Android;
using Avalonia.Controls;
using Avalonia.Platform;
using System;

namespace Nativefy.Avalonia;

public sealed class AndroidVideoHost(ExoPlayerMediaPlayer backend, bool useController) : NativeControlHost
{
    private PlayerView? _playerView;

    protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
    {
        _playerView = new PlayerView(Application.Context)
        {
            Player = backend.Player,
            UseController = useController,
            Clickable = useController,
            ResizeMode = AspectRatioFrameLayout.ResizeModeFit,
            Focusable = useController,
            DescendantFocusability = useController
                ? DescendantFocusability.AfterDescendants
                : DescendantFocusability.BlockDescendants,
        };
        return new AndroidViewControlHandle(_playerView);
    }

    protected override void DestroyNativeControlCore(IPlatformHandle control)
    {
        if (_playerView is not null)
        {
            if (_playerView.Handle != IntPtr.Zero)
            {
                _playerView.Player = null;
                _playerView.Dispose();
            }
            _playerView = null;
        }
        base.DestroyNativeControlCore(control);
    }
}
