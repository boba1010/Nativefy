using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Avalonia.Views;
using Nativefy.Shared.Messages;
using System.Threading.Tasks;

namespace Nativefy.Avalonia;

public partial class MainView : UserControl
{
    private bool _isSyncingNav;

    public MainView()
    {
        InitializeComponent();

        RootFrame.Pushed += RootFrame_Navigated;
        RootFrame.Popped += RootFrame_Navigated;
        RootFrame.PoppedToRoot += RootFrame_Navigated;

        _ = NavigateToAsync(new HomePage(), isRoot: true);
    }

    public async Task NavigateToAsync(ContentPage page, bool isRoot = false)
    {
        NavigationPage.SetHasNavigationBar(page, false);

        if (isRoot)
        {
            if (RootFrame.StackDepth > 1)
                await RootFrame.PopToRootAsync();

            await RootFrame.ReplaceAsync(page);
        }
        else
        {
            await RootFrame.PushAsync(page);
        }

        SyncNavigationState();
    }

    private void RootFrame_Navigated(object? sender, NavigationEventArgs e)
    {
        SyncNavigationState();
    }

    private void SyncNavigationState()
    {
        var currentPage = RootFrame.CurrentPage;

        // Replaces RootFrame.CanGoBack
        BackButton.IsEnabled = RootFrame.StackDepth > 1;

        //BottomNavBarRoot.IsVisible = currentPage is not MediaPlayerPage;

        RadioButton? target = currentPage switch
        {
            HomePage => HomeNav,
            //LikedMediaPage => LikedMediaNav,
            //LikedChannelsPage => LikedChannelsNav,
            //PlaylistsPage => PlaylistsNav,
            HistoryPage => HistoryNav,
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

    private async void SearchBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        var searchQuery = SearchBox.Text;

        if (string.IsNullOrEmpty(searchQuery))
        {
            if (RootFrame.CurrentPage is HomePage)
                return;

            await NavigateToAsync(new HomePage());
            return;
        }

        if (RootFrame.CurrentPage is SearchPage)
        {
            WeakReferenceMessenger.Default.Send(new SearchMessage(searchQuery));
            return;
        }

        await NavigateToAsync(new SearchPage(searchQuery));
    }

    private async void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        if (RootFrame.StackDepth > 1)
            await RootFrame.PopAsync();
    }

    private async void BottomNav_Checked(object? sender, RoutedEventArgs e)
    {
        if (_isSyncingNav || RootFrame is null || sender is not RadioButton { IsChecked: true, Tag: string tag })
            return;

        bool alreadyOnPage = tag switch
        {
            "Home" => RootFrame.CurrentPage is HomePage,
            //"LikedMedia" => RootFrame.CurrentPage is LikedMediaPage,
            //"LikedChannels" => RootFrame.CurrentPage is LikedChannelsPage,
            //"Playlists" => RootFrame.CurrentPage is PlaylistsPage,
            "History" => RootFrame.CurrentPage is HistoryPage,
            _ => true
        };

        if (alreadyOnPage)
            return;

        ContentPage? targetPage = tag switch
        {
            "Home" => new HomePage(),
            //"LikedMedia" => new LikedMediaPage(),
            //"LikedChannels" => new LikedChannelsPage(),
            //"Playlists" => new PlaylistsPage(),
            "History" => new HistoryPage(),
            _ => null
        };

        if (targetPage is not null)
            await NavigateToAsync(targetPage);
    }
}