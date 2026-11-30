using Nativefy.Shared.Models.Media;

namespace Nativefy.Shared.Services.LocalMetadata;

public interface IHistoryService
{
    void UpdateOrAdd(HistoryItem item);
    List<HistoryItem> GetItems();
    HistoryItem? GetById(string id);
    void ClearAll();
    void ClearSearch();
    void ClearWatched();
}
