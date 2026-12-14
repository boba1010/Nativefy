using AsyncImageLoader.Core.Pipeline;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;

namespace Nativefy.Avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        AppServices.Build();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = AppServices.Services.GetRequiredService<MainWindow>();
        else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime)
            singleViewFactoryApplicationLifetime.MainViewFactory = () => AppServices.Services.GetRequiredService<MainView>();
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
            singleViewPlatform.MainView = AppServices.Services.GetRequiredService<MainView>();

        AsyncImageLoader.ImageLoader.AsyncImageLoader = ImageLoaderPipelineBuilder.Uncached().Build();

        base.OnFrameworkInitializationCompleted();
    }
}