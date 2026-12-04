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

    private void VideosView_PlayClicked(Shared.Models.Media.MediaItem media)
    {
        ViewModel.Play(media);
    }
}
