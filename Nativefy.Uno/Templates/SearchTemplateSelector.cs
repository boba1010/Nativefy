namespace Nativefy.Uno.Templates;

public partial class SearchTemplateSelector : DataTemplateSelector
{
    public DataTemplate MediaTemplate { get; set; } = null!;
    public DataTemplate PlaylistTemplate { get; set; } = null!;
    public DataTemplate ChannelTemplate { get; set; } = null!;

    protected override DataTemplate SelectTemplateCore(object item)
    {
        if (item is Engine.Search.Playlist)
            return PlaylistTemplate;
        else if (item is Engine.Search.Channel)
            return ChannelTemplate;

        return MediaTemplate;
    }
}
