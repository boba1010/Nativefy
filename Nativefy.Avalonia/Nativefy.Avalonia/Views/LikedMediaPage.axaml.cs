using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Shared.Messages;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.ViewModels;

namespace Nativefy.Avalonia.Views;

public partial class LikedMediaPage : FAPage
{
    public LikedMediaViewModel ViewModel { get; } = null!;

    public LikedMediaPage()
    {
        ViewModel = AppServices.GetService<LikedMediaViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        Loaded += LikedMediaPage_Loaded;
    }

    private void LikedMediaPage_Loaded(object? sender, RoutedEventArgs e)
    {
        ViewModel.LoadLikedMediaPlaylist();
    }

    private void PlaylistVideosView_PlayItem(MediaItem? item)
    {
        if (item is not null)
            WeakReferenceMessenger.Default.Send(new PlayItemMessage(item));
    }
}