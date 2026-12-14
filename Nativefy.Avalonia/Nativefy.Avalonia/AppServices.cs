using Microsoft.Extensions.DependencyInjection;
using Nativefy.Avalonia.ViewModels;
using Nativefy.Engine.DI;
using Nativefy.Shared.DI;
using System;

namespace Nativefy.Avalonia;

public static class AppServices
{
    public static IServiceProvider Services { get; private set; } = null!;

    public static TService GetService<TService>() where TService : notnull
    {
        return Services.GetRequiredService<TService>();
    }

    public static void Build()
    {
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

        services.AddTransient<MainWindow>();
        services.AddTransient<MainView>();
    }
}
