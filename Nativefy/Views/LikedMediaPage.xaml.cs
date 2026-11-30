using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Messages;
using Nativefy.Shared.Models.Media;
using System.Diagnostics;

namespace Nativefy.Views;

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

    private void SharePlaylist_Click(object sender, RoutedEventArgs e)
    {
        Debug.WriteLine("SHARE CLICKED");
    }

    private void UnlikeItem_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var id = (string)btn.Tag;
        ViewModel.UnlikeMedia(id);
    }

    private void Play_Click(object sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag;
        if (tag is MediaItem media)
            WeakReferenceMessenger.Default.Send(new PlayItemMessage(media));
    }
}
