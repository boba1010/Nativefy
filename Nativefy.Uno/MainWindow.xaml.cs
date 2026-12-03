using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Shared.Messages;

namespace Nativefy.Uno;

public sealed record class TabItem(string Tag, string Glyph);

public sealed partial class MainWindow : Window
{
    public List<TabItem> TabItems { get; } =
    [
        new("Home", "\uE80F"),          // Home
        new("LikedMedia", "\uEB51"),    // Heart (Like)
        new("LikedChannels", "\uE728"), // FavoriteList (Star + List)
        new("Playlists", "\uE8FD"),     // BulletedList (or "\uE90B" for Music/Media List)
        new("History", "\uE81C")        // History (Clock with back arrow)
    ];

    public MainWindow()
    {
        InitializeComponent();

        RootFrame.Navigate(typeof(HomePage));

        RootFrame.Navigated += RootFrame_Navigated;
    }

    private void RootFrame_Navigated(object sender, NavigationEventArgs e)
    {
        BackButton.IsEnabled = RootFrame.CanGoBack;

        if (e.SourcePageType == typeof(HomePage))
            BottomTabBar.SelectedIndex = 0;
        else if (e.SourcePageType == typeof(HistoryPage))
            BottomTabBar.SelectedIndex = 4;
        else
            BottomTabBar.SelectedIndex = -1;
    }

    private void Searchbox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        var searchQuery = args.QueryText;

        if (string.IsNullOrEmpty(searchQuery))
        {
            if (RootFrame.CurrentSourcePageType == typeof(HomePage))
                return;

            RootFrame.Navigate(typeof(HomePage));
            return;
        }

        if (RootFrame.CurrentSourcePageType == typeof(SearchPage))
        {
            WeakReferenceMessenger.Default.Send<SearchMessage>(new(searchQuery));
            return;
        }

        RootFrame.Navigate(typeof(SearchPage), searchQuery);
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (RootFrame.CanGoBack)
            RootFrame.GoBack();
    }

    private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BottomTabBar.SelectedIndex < 0)
            return;

        var item = (TabItem)BottomTabBar.SelectedValue;

        switch (item.Tag)
        {
            case "Home":
                if (RootFrame.CurrentSourcePageType == typeof(HomePage))
                    return;

                RootFrame.Navigate(typeof(HomePage));
                break;

            case "LikedMedia":
                break;

            case "LikedChannels":
                break;

            case "Playlists":
                //if (RootFrame.CurrentSourcePageType == typeof(PlaylistsPage))
                //    return;

                //RootFrame.Navigate(typeof(PlaylistsPage));
                break;

            case "History":
                if (RootFrame.CurrentSourcePageType == typeof(HistoryPage))
                    return;

                RootFrame.Navigate(typeof(HistoryPage));
                break;
        }
    }
}
