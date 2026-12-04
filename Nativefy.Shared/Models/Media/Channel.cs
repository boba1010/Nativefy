using System.Reflection.Metadata;

namespace Nativefy.Shared.Models.Media;

public sealed class Channel()
{
    public string Id { get; init; } = null!;
    
    public string Title { get; init; } = null!;
    
    public string ImageUrl { get; init; } = null!;
    
    public string Url { get; init; } = null!;
    
    public DateTime AddedDate { get; init; } = DateTime.Now;
    
    public string Subscribers { get; init; } = "";
    
    public string Handle { get; init; } = null!;

    public string Description { get; init; } = "";

    public Channel(string id, string title, string imageUrl, string url, string subscribers, string handle, string description) : this()
    {
        Id = id;
        Title = title;
        ImageUrl = imageUrl;
        Url = url;
        Subscribers = subscribers;
        Handle = handle;
        Description = description;
    }

    public Channel(Engine.Channels.Channel channel) : this()
    {
        Id = channel.Id;
        Title = channel.Title;
        ImageUrl = channel.ImageUrl;
        Url = channel.Url;
    }
}