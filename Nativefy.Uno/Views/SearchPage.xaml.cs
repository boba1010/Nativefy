using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Engine.Search;
using Nativefy.Shared.Messages;

namespace Nativefy.Uno.Views;

public sealed partial class SearchPage : Page
{
    public SearchViewModel ViewModel { get; }

    public SearchPage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<SearchViewModel>();

        WeakReferenceMessenger.Default.Register<SearchMessage>(this, (r, m) =>
        {
            _ = ViewModel.ExecuteSearchAsync(m.Query);
        });
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is string searchQuery)
            await SearchAsync(searchQuery);
    }

    public async Task SearchAsync(string query)
    {
        try
        {
            await ViewModel.ExecuteSearchAsync(query);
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

    private void MediaRepeater_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        double width = e.NewSize.Width;
        if (width <= 0) return;

        double spacing = MediaLayout.MinColumnSpacing;
        int columns = Math.Max(1,
            (int)((width + spacing) / (MediaLayout.MinItemWidth + spacing)));
        double itemWidth = (width - (columns - 1) * spacing) / columns;

        const double horizontalChrome = 22; // Button padding + border
        const double belowThumbnail = 92;   // padding, border, row spacing, text

        double height = Math.Ceiling((itemWidth - horizontalChrome) * 9 / 16 + belowThumbnail);

        if (Math.Abs(MediaLayout.MinItemHeight - height) > 0.5)
            MediaLayout.MinItemHeight = height;
    }

    private void Result_ItemInvoked(object sender, RoutedEventArgs e)
    {
        var result = (sender as Button)?.Tag as ISearchResult;

        if (result is IPlayableSearchResult playable)
        {
            if (playable is Playlist playlist)
                Frame.Navigate(typeof(OnlinePlaylistPage), playlist.Id);
            else if (playable is Video video)
            {
                WeakReferenceMessenger.Default.Send(new PlayItemMessage(new()
                {
                    Id = video.Id,
                    Url = video.Url,
                    Author = video.Author,
                    Duration = video.Duration,
                    ImageUrl = video.ImageUrl,
                    Title = video.Title,
                    AuthorImageUrl = video.AuthorImageUrl,
                    UploadDate = video.PublishedTime,
                    Views = video.Views,
                }));
            }
        }
        else if (result is Channel channel)
            Frame.Navigate(typeof(ChannelPage), channel.Id);
    }

    private void Like_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        _ = ViewModel.LikeMediaAsync((string)btn.Tag);
    }
}
