using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Nativefy.Engine.Channels;
using Nativefy.Shared.Enums;
using System;
using System.Collections.ObjectModel;

namespace Nativefy.Avalonia.Views.Controls;

public partial class ChannelHomeView : UserControl
{
    public static readonly StyledProperty<ObservableCollection<ChannelHomeShelf>> ShelvesProperty =
        AvaloniaProperty.Register<ChannelHomeView, ObservableCollection<ChannelHomeShelf>>(nameof(Shelves));

    public ObservableCollection<ChannelHomeShelf> Shelves
    {
        get => GetValue(ShelvesProperty);
        set => SetValue(ShelvesProperty, value);
    }

    public static readonly StyledProperty<Tab> TabProperty =
        AvaloniaProperty.Register<ChannelHomeView, Tab>(nameof(Tab));

    public Tab Tab
    {
        get => GetValue(TabProperty);
        set => SetValue(TabProperty, value);
    }

    public event Action<string>? PlayClick;

    public ChannelHomeView()
    {
        InitializeComponent();
    }

    private void Play_Clicked(object sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag;
        if (tag is null)
            return;

        PlayClick?.Invoke((string)tag);
    }
}