using Nativefy.Shared.Models.Media;

namespace Nativefy.Uno.Views;

public sealed partial class OnlinePlaylistPage : Page
{
    public OnlinePlaylistViewModel ViewModel { get; }

    public OnlinePlaylistPage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<OnlinePlaylistViewModel>();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        
        try
        {
            if (e.Parameter is string id)
                await ViewModel.LoadPlaylistAsync(id);
        }
        catch (Exception ex)
        {
            var dialog = new ContentDialog()
            {
                XamlRoot = XamlRoot,
                Title = "Error",
                Content = new ScrollViewer
                {
                    Content = new TextBlock
                    {
                        Text = ex.ToString(),
                        TextWrapping = TextWrapping.Wrap,
                        IsTextSelectionEnabled = true
                    }
                },
                CloseButtonText = "OK"
            };

            await dialog.ShowAsync();
        }
    }

    private void SharePlaylist_Click(object sender, RoutedEventArgs e)
    {
    }

    private void LikeItem_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var url = (string)btn.Tag;
        _ = ViewModel.LikeItemAsync(url);
    }

    private void VideosView_PlayClicked(MediaItem item)
    {
        ViewModel.PlayItem(item);
    }
}
