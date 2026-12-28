using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Avalonia.Playback;
using Nativefy.Avalonia.ViewModels;
using Nativefy.Shared.Messages;
using System;

namespace Nativefy.Avalonia.Views;

public partial class MediaPlayerPage : FAPage
{
    private IVideoSurface? _videoSurface;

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

            _videoSurface = surfaceFactory.CreateVideoView(
                player,
                true,
                onTogglePlay: ViewModel.PlayPause,
                onPrevious: ViewModel.SkipBackward,
                onNext: ViewModel.SkipForward,
                onFullscreen: ExitFullScreen);

            _videoSurface.Title = ViewModel.ItemTitle;
            VideoHostContainer.Child = _videoSurface.View;

            ViewModel.PropertyChanged += ViewModel_PropertyChanged;
        }
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PlayerViewModel.ItemTitle) && _videoSurface is not null)
            _videoSurface.Title = ViewModel.ItemTitle;
    }

    private void MediaPlayerPage_Unloaded(object? sender, RoutedEventArgs e)
    {
        ViewModel.PropertyChanged -= ViewModel_PropertyChanged;
        VideoHostContainer.Child = null;
        _videoSurface = null;

        SetImmersiveMode(false);
        WeakReferenceMessenger.Default.Send(new PlayerBarVisiblityChangedMessage(true));
    }

    private void ExitFullScreen()
    {
        if (Frame is { CanGoBack: true })
            Frame.GoBack();
    }

    private static void SetImmersiveMode(bool fullscreen)
    {
        OnFullscreenOrientationRequested?.Invoke(fullscreen);
    }
}