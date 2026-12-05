namespace Nativefy.Uno.Views;

public sealed partial class HomePage : Page
{
    public HomeViewModel ViewModel { get; set; }

    public HomePage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<HomeViewModel>();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        try
        {
            await ViewModel.LoadHomeFeedAsync();
        }
        catch (Exception ex)
        {
            var dialog = new ContentDialog()
            {
                XamlRoot = XamlRoot,
                Title = "Error",
                Content = ex,
                CloseButtonText = "OK"
            };

            await dialog.ShowAsync();
        }
    }

    private void VideosView_PlayClicked(Shared.Models.Media.MediaItem media)
    {
        ViewModel.Play(media);
    }
}
