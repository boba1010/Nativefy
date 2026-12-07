using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Nativefy.Shared.Models.Media;
using System;
using System.Collections.ObjectModel;

namespace Nativefy.Avalonia.Views.Controls;

public partial class VideosView : UserControl
{
    public static readonly StyledProperty<ObservableCollection<MediaItem>> VideosProperty =
        AvaloniaProperty.Register<VideosView, ObservableCollection<MediaItem>>(nameof(Videos), defaultValue: []);

    public ObservableCollection<MediaItem> Videos
    {
        get => GetValue(VideosProperty);
        set => SetValue(VideosProperty, value);
    }

    public static readonly StyledProperty<bool> EnableLikeButtonProperty = 
        AvaloniaProperty.Register<VideosView, bool>(nameof(EnableLikeButton), defaultValue: false);

    public bool EnableLikeButton
    {
        set => SetValue(EnableLikeButtonProperty, value);
        get => (bool)GetValue(EnableLikeButtonProperty);
    }

    public static readonly StyledProperty<bool> EnableUnlikeButtonProperty =
        AvaloniaProperty.Register<VideosView, bool>(nameof(EnableUnlikeButton), defaultValue: false);

    public bool EnableUnlikeButton
    {
        set => SetValue(EnableUnlikeButtonProperty, value);
        get => (bool)GetValue(EnableUnlikeButtonProperty);
    }

    public event Action<MediaItem?>? PlayItem;
    public event Action<MediaItem?>? LikeItem;
    public event Action<MediaItem?>? UnlikeClicked;

    public VideosView()
    {
        InitializeComponent();

        EnableLikeButtonProperty.Changed.AddClassHandler<VideosView>((view, e) => view.OnButtonModeChanged());
        EnableUnlikeButtonProperty.Changed.AddClassHandler<VideosView>((view, e) => view.OnButtonModeChanged());
    }

    private void OnButtonModeChanged()
    {
        if (EnableLikeButton && EnableUnlikeButton)
            throw new InvalidOperationException("Like and Unlike cannot be enabled at the same time");
    }

    private void ResultsControl_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (ResultsControl.ItemsPanelRoot is not UniformGrid panel)
            return;

        var width = e.NewSize.Width;

        panel.Columns = width switch
        {
            < 600 => 1,
            < 1050 => 2,
            _ => 3
        };
    }

    private async void Result_ItemInvoked(object? sender, RoutedEventArgs e)
    {
        var item = (sender as Button)?.Tag as MediaItem;
        PlayItem?.Invoke(item);
    }

    private void Like_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is null)
            return;

        var btn = (Button)sender;
        if (btn.Tag is null)
            return;

        LikeItem?.Invoke(btn.Tag as MediaItem);
    }

    private void Unlike_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is null)
            return;

        var btn = (Button)sender;
        if (btn.Tag is null)
            return;

        UnlikeClicked?.Invoke(btn.Tag as MediaItem);
    }
}