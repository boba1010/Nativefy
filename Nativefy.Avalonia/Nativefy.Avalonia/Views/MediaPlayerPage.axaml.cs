using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Avalonia.Playback;
using Nativefy.Avalonia.ViewModels;
using Nativefy.Shared.Messages;
using System;

namespace Nativefy.Avalonia.Views;

public partial class MediaPlayerPage : FAPage
{
    public static Action<bool>? OnFullscreenOrientationRequested { get; set; }

    public PlayerViewModel ViewModel { get; } = null!;

    public MediaPlayerPage()
    {
        ViewModel = AppServices.GetService<PlayerViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        Loaded += MediaPlayerPage_Loaded;
        Unloaded += MediaPlayerPage_Unloaded;
    }

    private void MediaPlayerPage_Loaded(object? sender, RoutedEventArgs e)
    {
        WeakReferenceMessenger.Default.Send(new PlayerBarVisiblityChangedMessage(false));

        SetImmersiveMode(true);

        if (VideoHostContainer.Child is null)
        {
            var player = AppServices.GetService<IMediaPlayer>();
            var surfaceFactory = AppServices.GetService<IVideoSurfaceFactory>();

            VideoHostContainer.Child = surfaceFactory.CreateVideoView(
                player,
                onTogglePlay: ViewModel.PlayPause,
                onPrevious: ViewModel.SkipBackward,
                onNext: ViewModel.SkipForward,
                onFullscreen: ExitFullScreen);
        }
    }

    private void MediaPlayerPage_Unloaded(object? sender, RoutedEventArgs e)
    {
        VideoHostContainer.Child = null;

        SetImmersiveMode(false);

        WeakReferenceMessenger.Default.Send(new PlayerBarVisiblityChangedMessage(true));
    }

    private void ExitFullScreen()
    {
        if (Frame is { CanGoBack: true })
            Frame.GoBack();
    }

    private void SetImmersiveMode(bool fullscreen)
    {
        OnFullscreenOrientationRequested?.Invoke(fullscreen);
    }
}