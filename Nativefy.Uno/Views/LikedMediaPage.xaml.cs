using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Shared.Messages;
using Nativefy.Shared.Models.Media;

namespace Nativefy.Uno.Views;

public sealed partial class LikedMediaPage : Page
{
    public LikedMediaViewModel ViewModel { get; }

    public LikedMediaPage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<LikedMediaViewModel>();

        Loading += LikedMediaPage_Loading;
    }

    private void LikedMediaPage_Loading(FrameworkElement sender, object args)
    {
        ViewModel.LoadLikedMediaPlaylist();
    }

    private void UnlikeItem_Click(MediaItem item)
    {
        ViewModel.UnlikeMedia(item.Id);
    }

    private void Play_Click(MediaItem item)
    {
        WeakReferenceMessenger.Default.Send(new PlayItemMessage(item));
    }
}
