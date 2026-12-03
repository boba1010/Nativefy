using Nativefy.Shared.Models.Media;

namespace Nativefy.Uno.Templates;

public partial class HistoryTemplateSelector : DataTemplateSelector
{
    public DataTemplate MediaTemplate { get; set; } = null!;
    public DataTemplate PlaylistTemplate { get; set; } = null!;
    public DataTemplate SearchTemplate { get; set; } = null!;

    protected override DataTemplate SelectTemplateCore(object item)
    {
        if (item is HistoryPlaylist)
            return PlaylistTemplate;
        else if (item is HistoryMediaItem)
            return MediaTemplate;
        else if (item is SearchHistory)
            return SearchTemplate;

        return null!;
    }
}
