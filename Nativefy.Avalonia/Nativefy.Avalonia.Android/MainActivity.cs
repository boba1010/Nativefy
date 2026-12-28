using Android.App;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using Android.Views;
using AndroidX.Core.View;
using Avalonia.Android;
using Nativefy.Avalonia.Views;
using System;

namespace Nativefy.Avalonia.Android;

[Activity(
    Label = "Nativefy",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
    private bool _isFullscreen;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        MediaPlayerPage.OnFullscreenOrientationRequested = fullscreen =>
        {
            _isFullscreen = fullscreen;
            ApplySystemBars(fullscreen);

            RequestedOrientation = fullscreen
                ? ScreenOrientation.SensorLandscape
                : ScreenOrientation.Unspecified;

            Window?.DecorView.Post(() => ApplySystemBars(_isFullscreen));
        };
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus && _isFullscreen)
            ApplySystemBars(true);
    }

    public override void OnConfigurationChanged(Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);
        if (_isFullscreen)
            Window?.DecorView.Post(() => ApplySystemBars(true));
    }

    private void ApplySystemBars(bool fullscreen)
    {
        if (Window is null)
            return;

        var insetsController = WindowCompat.GetInsetsController(Window, Window.DecorView);

        if (fullscreen)
        {
            WindowCompat.SetDecorFitsSystemWindows(Window, false);

            if (OperatingSystem.IsAndroidVersionAtLeast(28) && Window.Attributes is not null)
            {
                Window.Attributes.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.ShortEdges;
                Window.Attributes = Window.Attributes;
            }

            Window.AddFlags(WindowManagerFlags.Fullscreen);

            if (insetsController is not null)
            {
                insetsController.SystemBarsBehavior =
                    WindowInsetsControllerCompat.BehaviorShowTransientBarsBySwipe;
                insetsController.Hide(WindowInsetsCompat.Type.SystemBars());
            }
        }
        else
        {
            Window.ClearFlags(WindowManagerFlags.Fullscreen);

            // Restore normal system bar insets so top bar & tab bar stay inside safe area
            WindowCompat.SetDecorFitsSystemWindows(Window, true);

            if (OperatingSystem.IsAndroidVersionAtLeast(28) && Window.Attributes is not null)
            {
                Window.Attributes.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.Default;
                Window.Attributes = Window.Attributes;
            }

            if (insetsController is not null)
                insetsController.Show(WindowInsetsCompat.Type.SystemBars());
        }
    }

    protected override void OnDestroy()
    {
        MediaPlayerPage.OnFullscreenOrientationRequested = null;
        base.OnDestroy();
    }
}