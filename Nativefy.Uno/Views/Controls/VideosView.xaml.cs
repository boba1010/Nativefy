using System.Collections.ObjectModel;
using Nativefy.Shared.Models.Media;

namespace Nativefy.Uno.Views.Controls;

public sealed partial class VideosView : UserControl
{
    public static readonly DependencyProperty VideosProperty = DependencyProperty.Register(
        nameof(Videos), typeof(ObservableCollection<MediaItem>), typeof(VideosView), new(new ObservableCollection<MediaItem>()));

    public ObservableCollection<MediaItem> Videos
    {
        set => SetValue(VideosProperty, value);
        get => (ObservableCollection<MediaItem>)GetValue(VideosProperty);
    }

    public static readonly DependencyProperty EnableLikeButtonProperty = DependencyProperty.Register(
        nameof(EnableLikeButton), typeof(bool), typeof(VideosView), new(false, OnButtonModeChanged));

    public bool EnableLikeButton
    {
        set => SetValue(EnableLikeButtonProperty, value);
        get => (bool)GetValue(EnableLikeButtonProperty);
    }

    public static readonly DependencyProperty EnableUnlikeButtonProperty = DependencyProperty.Register(
        nameof(EnableUnlikeButton), typeof(bool), typeof(VideosView), new(false, OnButtonModeChanged));

    public bool EnableUnlikeButton
    {
        set => SetValue(EnableUnlikeButtonProperty, value);
        get => (bool)GetValue(EnableUnlikeButtonProperty);
    }

    public event Action<MediaItem>? PlayClicked;
    public event Action<MediaItem>? LikeClicked;
    public event Action<MediaItem>? UnlikeClicked;

    public VideosView()
    {
        InitializeComponent();
    }

    private static void OnButtonModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not VideosView view)
            return;

        if (view.EnableLikeButton && view.EnableUnlikeButton)
            throw new InvalidOperationException("Like and Unlike cannot be enabled at the same time");

        view.UpdateRealizedItemButtons();
    }

    private void Play_Clicked(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        PlayClicked?.Invoke((MediaItem)button.Tag);
    }

    private void MediaRepeater_SizeChanged(object sender, SizeChangedEventArgs args)
    {
        double width = args.NewSize.Width;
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

    private void Like_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;

        LikeClicked?.Invoke((MediaItem)btn.Tag);
    }

    private void Unlike_Click(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;

        UnlikeClicked?.Invoke((MediaItem)btn.Tag);
    }

    private void MediaRepeater_ElementPrepared(ItemsRepeater sender, ItemsRepeaterElementPreparedEventArgs args)
    {
        ApplyButtonVisibility(args.Element);
    }

    private void UpdateRealizedItemButtons()
    {
        if (MediaRepeater?.ItemsSourceView is null)
            return;

        int count = MediaRepeater.ItemsSourceView.Count;
        for (int i = 0; i < count; i++)
        {
            if (MediaRepeater.TryGetElement(i) is UIElement element)
                ApplyButtonVisibility(element);
        }
    }

    private void ApplyButtonVisibility(UIElement element)
    {
        if (element is not FrameworkElement root)
            return;

        if (root.FindName("LikeButton") is Button likeButton)
            likeButton.Visibility = EnableLikeButton ? Visibility.Visible : Visibility.Collapsed;

        if (root.FindName("UnlikeButton") is Button unlikeButton)
            unlikeButton.Visibility = EnableUnlikeButton ? Visibility.Visible : Visibility.Collapsed;
    }
}
