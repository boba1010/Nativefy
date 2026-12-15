using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Nativefy.Shared.Models.Media;
using System;
using System.Collections.ObjectModel;

namespace Nativefy.Avalonia.Views.Controls;

public partial class PlaylistVideosView : UserControl
{
    public static readonly StyledProperty<ObservableCollection<MediaItem>> VideosProperty =
        AvaloniaProperty.Register<VideosView, ObservableCollection<MediaItem>>(nameof(Videos), defaultValue: []);

    public ObservableCollection<MediaItem> Videos
    {
        get => GetValue(VideosProperty);
        set => SetValue(VideosProperty, value);
    }

    public event Action<MediaItem?>? PlayItem;

    public PlaylistVideosView()
    {
        InitializeComponent();
    }

    private async void Video_ItemInvoked(object? sender, RoutedEventArgs e)
    {
        var item = (sender as Button)?.Tag as MediaItem;
        PlayItem?.Invoke(item);
    }
}