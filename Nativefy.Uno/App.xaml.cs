using Nativefy.Engine.DI;
using Nativefy.Shared.DI;
using Nativefy.Uno.Playback;

namespace Nativefy.Uno;

public partial class App : Application
{
    private Window? _window;

    public static IServiceProvider Services { get; private set; } = null!;

    public App()
    {
        InitializeComponent();

        var services = new ServiceCollection();

        ConfigureServices(services);

        Services = services.BuildServiceProvider();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddNativefyEngine();
        services.AddNativefyServices();
        services.AddNativefyViewModels();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<PlaylistsViewModel>();
        services.AddTransient<PlayerBarViewModel>();
        services.AddTransient<PlaybackController>();
        services.AddTransient<PlaybackMediaController>();
        services.AddTransient<MediaLoader>();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();

        _window.SetWindowIcon();

        _window.Activate();
    }
}
