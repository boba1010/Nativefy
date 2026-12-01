using CommunityToolkit.Mvvm.Messaging;
using Nativefy.Shared.Messages;

namespace Nativefy.Uno;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        RootFrame.Navigate(typeof(HomePage));
        RootFrame.Navigated += RootFrame_Navigated;
    }

    private void RootFrame_Navigated(object sender, NavigationEventArgs e)
    {
        BackButton.IsEnabled = RootFrame.CanGoBack;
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
}
