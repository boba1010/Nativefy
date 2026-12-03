using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Nativefy.Shared.Models.Media;

namespace Nativefy.Uno.Views;

public sealed partial class HistoryPage : Page
{
    public HistoryViewModel ViewModel { get; }

    public HistoryPage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<HistoryViewModel>();

        Loaded += HistoryPage_Loaded;
    }

    private void HistoryPage_Loaded(object sender, RoutedEventArgs e)
    {
        ViewModel.LoadHistory();
    }

    private void OnRadioFilterButtonChecked(object sender, RoutedEventArgs e)
    {
        var btn = (RadioButton)sender;
        ViewModel?.Filter((string)btn.Tag);
    }

    private void Like_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;

        ViewModel.LikeMedia((string)btn.Tag);
    }

    private void OnItemInvoked(object sender, RoutedEventArgs e)
    {
        DependencyObject? source = e.OriginalSource as DependencyObject;
        while (source != null && !ReferenceEquals(source, sender))
        {
            if (source is ButtonBase)
                return;
            source = VisualTreeHelper.GetParent(source);
        }

        var tag = (sender as ItemContainer)?.Tag;

        if (tag is HistoryItem historyItem)
        {
            if (historyItem is HistoryPlaylist playlist)
                Frame.Navigate(typeof(PlaylistPage), playlist.Id);
            else if (historyItem is HistoryMediaItem media)
                ViewModel.Play(media);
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
}
