using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using Microsoft.Extensions.DependencyInjection;
using Nativefy.Avalonia.Playback;

namespace Nativefy.Avalonia.Android;

[Application]
public class Application : AvaloniaAndroidApplication<App>
{
    protected Application(nint javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
    {
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        AppServices.ConfiguringServices += services =>
        {
            services.AddSingleton<IMediaPlayer, ExoPlayerMediaPlayer>();
            services.AddSingleton<IVideoSurfaceFactory, AndroidVideoSurfaceFactory>();
        };

        return base.CustomizeAppBuilder(builder).WithInterFont();
    }
}
