namespace Nativefy.Uno.Views;

public sealed partial class HomePage : Page
{
    public HomeViewModel ViewModel { get; set; }

    public HomePage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<HomeViewModel>();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        _ = ViewModel.LoadHomeFeedAsync();
    }

    private void OnFilterRadioButtonClick(object sender, RoutedEventArgs e)
    {
        // TODO
    }

    private void Play_Clicked(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        ViewModel.Play((string)button.Tag);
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
