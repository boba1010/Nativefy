using Avalonia.Input;
using Avalonia.Interactivity;
using Nativefy.Avalonia.ViewModels;

namespace Nativefy.Avalonia.Views;

public partial class MediaPlayerPage : FAPage
{
    public PlayerViewModel ViewModel { get; } = null!;

    public MediaPlayerPage()
    {
        ViewModel = AppServices.GetService<PlayerViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        Loaded += MediaPlayerPage_Loaded;
    }

    private void MediaPlayerPage_Loaded(object? sender, RoutedEventArgs e)
    {
    }

    private void VideoView_Tapped(object? sender, TappedEventArgs e)
    {
        ViewModel.PlayPause();
    }
}