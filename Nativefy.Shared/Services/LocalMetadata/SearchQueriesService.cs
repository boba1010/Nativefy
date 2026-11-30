using Nativefy.Shared.Storage;

namespace Nativefy.Shared.Services.LocalMetadata;

public sealed class SearchQueriesService : ISearchQueriesService
{
    public void Clear()
    {
        NativefyDatabaseProvider.SearchQueries.Clear();
        NativefyDatabaseProvider.SaveSearchQueriesChanges();
    }

    public string[] GetQueries()
    {
        return [.. NativefyDatabaseProvider.SearchQueries];
    }

    public void SaveQuery(string query)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);

        query = query.Trim();

        if (NativefyDatabaseProvider.SearchQueries.Contains(query, StringComparer.OrdinalIgnoreCase))
            return;

        NativefyDatabaseProvider.SearchQueries.Add(query);
        NativefyDatabaseProvider.SaveSearchQueriesChanges();
    }
}
