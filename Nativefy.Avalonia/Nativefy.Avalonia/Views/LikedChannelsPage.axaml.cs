using Avalonia.Controls;
using Avalonia.Interactivity;
using Nativefy.Shared.ViewModels;

namespace Nativefy.Avalonia.Views;

public partial class LikedChannelsPage : FAPage
{
    public LikedChannelsViewModel ViewModel { get; } = null!;

    public LikedChannelsPage()
    {
        ViewModel = AppServices.GetService<LikedChannelsViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        Loaded += LikedChannelsPage_Loaded;
    }

    private void LikedChannelsPage_Loaded(object? sender, RoutedEventArgs e)
    {
        ViewModel.LoadChannels();
    }

    private void LikedChannel_Click(object sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag as string;
        Frame.Navigate(typeof(ChannelPage), tag);
    }

    private void Unlike_Click(object sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag as string;
        if (!string.IsNullOrEmpty(tag))
            ViewModel.UnlikeChannel(tag);
    }
}