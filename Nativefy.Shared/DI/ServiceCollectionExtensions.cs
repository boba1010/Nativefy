using Microsoft.Extensions.DependencyInjection;
using Nativefy.Shared.Services.Cache;
using Nativefy.Shared.Services.Feed;
using Nativefy.Shared.Services.LocalMetadata;
using Nativefy.Shared.Services.OnlineMetadata;
using Nativefy.Shared.Services.Playback;
using Nativefy.Shared.Storage;
using Nativefy.Shared.ViewModels;

namespace Nativefy.Shared.DI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNativefyServices(this IServiceCollection services)
    {
        NativefyDatabaseProvider.InitializeDatabase();
        NativefyDatabaseProvider.LoadDatabases();

        services.AddSingleton<IPlaylistsService, PlaylistsService>();
        services.AddSingleton<IOnlinePlaylistService, OnlinePlaylistService>();
        services.AddSingleton<ILikedMediaService, LikedMediaService>();
        services.AddSingleton<IStreamingBackend, StreamingBackend>();
        services.AddSingleton<IFeedService, HomeFeedService>();
        services.AddSingleton<IHistoryService, HistoryService>();
        services.AddSingleton<ISearchQueriesService, SearchQueriesService>();
        services.AddSingleton<ILikedChannelsService, LikedChannelsService>();
        services.AddSingleton<MediaCache>();

        return services;
    }

    public static IServiceCollection AddNativefyViewModels(this IServiceCollection services)
    {
        services.AddTransient<PlaylistViewModel>();
        services.AddTransient<SearchViewModel>();
        services.AddTransient<LikedMediaViewModel>();
        services.AddTransient<OnlinePlaylistViewModel>();
        services.AddTransient<HistoryViewModel>();
        services.AddTransient<ChannelViewModel>();
        services.AddTransient<LikedChannelsViewModel>();
        services.AddSingleton<SettingsViewModel>();

        return services;
    }
}
