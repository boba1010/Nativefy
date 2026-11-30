using Nativefy.Engine;
using Nativefy.Shared.Services.LocalMetadata;
using System.Threading.Tasks;

namespace Nativefy.Shared.Services.Feed;

public sealed class HomeFeedService(NativefyEngine nativefy, ISearchQueriesService savedSearch) : IFeedService
{
    public async Task<List<FeedResult>> GetFeedAsync()
    {
        var queries = savedSearch.GetQueries();

        return await nativefy.Feed.GenerateFeedAsync(queries);
    }
}
