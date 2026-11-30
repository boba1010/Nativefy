using Nativefy.Engine.DI;
using Nativefy.Playback;
using Nativefy.Services.Playback;
using Nativefy.Shared.DI;
using Nativefy.ViewModels.Shell;
using System.Runtime.InteropServices;

namespace Nativefy;

public partial class App : Application
{
    private Window? _window;

    public static IServiceProvider Services { get; set; } = null!;

    public App()
    {
        InitializeComponent();
        UnhandledException += Application_UnhandledException;

        var services = new ServiceCollection();

        ConfigureServices(services);

        Services = services.BuildServiceProvider();
    }

    private static void ConfigureServices(ServiceCollection services)
    {
        services.AddNativefyServices();
        services.AddNativefyEngine();
        services.AddSingleton<MediaLoader>();
        services.AddSingleton<PlaybackController>();
        services.AddSingleton<PlaybackMediaController>();

        services.AddSingleton<ShellViewModel>();
        services.AddSingleton<PlayerBarViewModel>();
        services.AddSingleton<SettingsViewModel>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<PlaylistViewModel>();
        services.AddTransient<SearchViewModel>();
        services.AddTransient<LikedMediaViewModel>();
        services.AddTransient<OnlinePlaylistViewModel>();
        services.AddTransient<HistoryViewModel>();
        services.AddTransient<ChannelViewModel>();
        services.AddTransient<LikedChannelsViewModel>();
    }

    /// <summary>
    /// Invoked when the application is launched.
    /// </summary>
    /// <param name="args">Details about the launch request and process.</param>
    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }

    [LibraryImport("user32.dll", EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int MessageBoxW(nint hWnd, string text, string caption, uint type);

    private void Application_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        e.Handled = true;

        MessageBoxW(0, e.Exception.ToString(), "Nativefy - Unexpected Error", 0x10 | 0x0);

        Current.Exit();
    }
}
