using Android.App;
using Android.Content.PM;
using Android.OS;
using Avalonia.Android;
using LibVLCSharp.Shared;

namespace Nativefy.Avalonia.Android;

[Activity(
    Label = "Nativefy",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        Core.Initialize();
        base.OnCreate(savedInstanceState);
    }
}
