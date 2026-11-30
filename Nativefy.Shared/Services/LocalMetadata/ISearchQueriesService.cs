namespace Nativefy.Shared.Services.LocalMetadata;

public interface ISearchQueriesService
{
    void SaveQuery(string query);
    string[] GetQueries();
    void Clear();
}
