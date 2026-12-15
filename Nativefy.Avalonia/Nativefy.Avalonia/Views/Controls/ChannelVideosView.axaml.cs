using Avalonia;
using Avalonia.Controls;
using Nativefy.Shared.Enums;
using Nativefy.Shared.Models.Media;
using System;
using System.Collections.ObjectModel;

namespace Nativefy.Avalonia.Views.Controls;

public partial class ChannelVideosView : UserControl
{
    public static readonly StyledProperty<ObservableCollection<MediaItem>> VideosProperty =
        AvaloniaProperty.Register<ChannelVideosView, ObservableCollection<MediaItem>>(nameof(Videos), defaultValue: []);

    public ObservableCollection<MediaItem> Videos
    {
        get => GetValue(VideosProperty);
        set => SetValue(VideosProperty, value);
    }

    public static readonly StyledProperty<Tab> TabProperty =
        AvaloniaProperty.Register<ChannelVideosView, Tab>(nameof(Tab));

    public Tab Tab
    {
        get => GetValue(TabProperty);
        set => SetValue(TabProperty, value);
    }

    public event Action<string>? PlayClick;

    public ChannelVideosView()
    {
        InitializeComponent();
    }

    private void VideosView_PlayClicked(MediaItem media)
    {
        PlayClick?.Invoke(media.Id);
    }
}