using Microsoft.Extensions.DependencyInjection;
using Nativefy.Shared.Services.Cache;
using Nativefy.Shared.Services.Feed;
using Nativefy.Shared.Services.LocalMetadata;
using Nativefy.Shared.Services.OnlineMetadata;
using Nativefy.Shared.Services.Playback;
using Nativefy.Shared.Storage;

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
}
