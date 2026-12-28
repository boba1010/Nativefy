using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Avalonia.Playback;
using Nativefy.Avalonia.ViewModels;
using Nativefy.Shared.Messages;
using System;

namespace Nativefy.Avalonia.Views.Controls;

public partial class MiniPlayerView : UserControl
{
    public PlayerViewModel ViewModel { get; } = null!;

    public event Action? OnFullscreenClick;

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
                Close();
        });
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

            var surface = surfaceFactory.CreateVideoView(player,
                onTogglePlay: ViewModel.PlayPause,
                onPrevious: ViewModel.SkipBackward,
                onNext: ViewModel.SkipForward,
                onClose: Close,
                onFullscreen: Fullscreen);

            VideoHostContainer.Child = surface.View;
        }
    }

    private void Fullscreen() => OnFullscreenClick?.Invoke();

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