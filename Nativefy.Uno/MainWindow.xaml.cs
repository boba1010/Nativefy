using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Shared.Messages;

namespace Nativefy.Uno;

public sealed partial class MainWindow : Window
{
    private bool _isSyncingNav;
    
    public MainWindow()
    {
        InitializeComponent();

        RootFrame.Navigate(typeof(HomePage));

        RootFrame.Navigated += RootFrame_Navigated;
    }

    private void RootFrame_Navigated(object sender, NavigationEventArgs e)
    {
        BackButton.IsEnabled = RootFrame.CanGoBack;

        if (e.SourcePageType == typeof(MediaPlayerPage))
            BottomNavBarRoot.Visibility = Visibility.Collapsed;
        else
            BottomNavBarRoot.Visibility = Visibility.Visible;

        RadioButton? target = e.SourcePageType switch
        {
            var t when t == typeof(HomePage) => HomeNav,
            var t when t == typeof(LikedMediaPage) => LikedMediaNav,
            var t when t == typeof(LikedChannelsPage) => LikedChannelsNav,
            var t when t == typeof(PlaylistsPage) => PlaylistsNav,
            var t when t == typeof(HistoryPage) => HistoryNav,
            _ => null // Sub-pages like VideoPlayerPage or ChannelPage uncheck all tabs
        };

        _isSyncingNav = true;
        try
        {
            if (target is not null)
            {
                target.IsChecked = true;
            }
            else
            {
                HomeNav.IsChecked = false;
                LikedMediaNav.IsChecked = false;
                LikedChannelsNav.IsChecked = false;
                PlaylistsNav.IsChecked = false;
                HistoryNav.IsChecked = false;
            }
        }
        finally
        {
            _isSyncingNav = false;
        }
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

    private void BottomNav_Checked(object sender, RoutedEventArgs e)
    {
        if (_isSyncingNav || RootFrame is null || sender is not RadioButton { Tag: string tag })
            return;

        Type? targetPage = tag switch
        {
            "Home" => typeof(HomePage),
            "LikedMedia" => typeof(LikedMediaPage),
            "LikedChannels" => typeof(LikedChannelsPage),
            "Playlists" => typeof(PlaylistsPage),
            "History" => typeof(HistoryPage),
            _ => null
        };

        if (targetPage is not null && RootFrame.CurrentSourcePageType != targetPage)
            RootFrame.Navigate(targetPage);
    }

    private void PlayerBarView_Tapped()
    {
        RootFrame.Navigate(typeof(MediaPlayerPage));
        PlayerBar.Hide();
    }
}
