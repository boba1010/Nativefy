using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Avalonia.Views;
using Nativefy.Shared.Messages;
using System;

namespace Nativefy.Avalonia;

public partial class MainView : UserControl
{
    private bool _isSyncingNav;

    public MainView()
    {
        InitializeComponent();

        RootFrame.Navigate(typeof(HomePage));

        RootFrame.Navigated += RootFrame_Navigated;
    }

    private void RootFrame_Navigated(object sender, FluentAvalonia.UI.Navigation.FANavigationEventArgs e)
    {
        BackButton.IsEnabled = RootFrame.CanGoBack;

        if (e.SourcePageType != typeof(MediaPlayerPage))
        {

        }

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

    private void Notifications_Click(object? sender, RoutedEventArgs e)
    {
    }

    private void Settings_Click(object? sender, RoutedEventArgs e)
    {
        RootFrame.Navigate(typeof(SettingsPage));
    }

    private async void SearchBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        var searchQuery = SearchBox.Text;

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

    private async void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        if (RootFrame.CanGoBack)
            RootFrame.GoBack();
    }

    private async void BottomNav_Checked(object? sender, RoutedEventArgs e)
    {
        if (_isSyncingNav || RootFrame is null || sender is not RadioButton radioButton)
            return;

        var isChecked = radioButton.IsChecked.HasValue && radioButton.IsChecked.Value;
        if (!isChecked)
            return;

        Type? targetPage = radioButton.Tag switch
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

    private void OnMiniPlayerClick()
    {
        if (RootFrame.CurrentSourcePageType == typeof(MediaPlayerPage))
            return;

        MiniPlayer.Close();
        RootFrame.Navigate(typeof(MediaPlayerPage));
    }
}