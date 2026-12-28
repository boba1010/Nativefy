using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Avalonia.Playback;
using Nativefy.Avalonia.ViewModels;
using Nativefy.Shared.Messages;
using System;

namespace Nativefy.Avalonia.Views.Controls;

public partial class MiniPlayerView : UserControl
{
    private long _lastTapTick;

    public PlayerViewModel ViewModel { get; } = null!;

    public event Action? MiniPlayerClick;

    public MiniPlayerView()
    {
        ViewModel = AppServices.GetService<PlayerViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        Loaded += MiniPlayerView_Loaded;

        WeakReferenceMessenger.Default.Register<PlayerBarVisiblityChangedMessage>(this, (_, m) =>
        {
            IsVisible = m.IsVisible;
            if (m.IsVisible)
                AttachVideoHost();
            else
                VideoHostContainer.Child = null;
        });
    }

    private void MiniPlayerView_Tapped(object? sender, TappedEventArgs e)
    {
        //if (e.Source is Visual visual && visual.FindAncestorOfType<Button>(includeSelf: true) is not null)
        //    return;

        //var now = Environment.TickCount64;
        //if (now - _lastTapTick < 150)
        //    return;

        //_lastTapTick = now;
        //e.Handled = true;
        //MiniPlayerClick?.Invoke();
    }

    private void MiniPlayerView_Loaded(object? sender, RoutedEventArgs e)
    {
        AttachVideoHost();
    }

    private void AttachVideoHost()
    {
        if (VideoHostContainer.Child is null)
        {
            var player = AppServices.GetService<IMediaPlayer>();
            var surfaceFactory = AppServices.GetService<IVideoSurfaceFactory>();
            VideoHostContainer.Child = surfaceFactory.CreateVideoView(player);
        }
    }

    public void Close()
    {
        VideoHostContainer.Child = null;
        IsVisible = false;
    }

    private void Close_Click(object? sender, RoutedEventArgs e)
    {
        ViewModel.PlaybackController.Pause();
        Close();
    }
}