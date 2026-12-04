namespace Nativefy.Uno.Views;

public sealed partial class LikedChannelsPage : Page
{
    public LikedChannelsViewModel ViewModel { get; }

    public LikedChannelsPage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<LikedChannelsViewModel>();

        Loaded += LikedChannelsPage_Loaded;
    }

    private void LikedChannelsPage_Loaded(object sender, RoutedEventArgs e)
    {
        ViewModel.LoadChannels();
    }

    private void LikedChannel_Click(object sender, RoutedEventArgs e)
    {
        var tag = (string)((Button)sender).Tag;
        Frame.Navigate(typeof(ChannelPage), tag);
    }

    private void Unlike_Click(object sender, RoutedEventArgs e)
    {
        var tag = (string)((Button)sender).Tag;
        ViewModel.UnlikeChannel(tag);
    }
}
