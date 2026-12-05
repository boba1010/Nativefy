using Nativefy.Engine.Channels;

namespace Nativefy.Uno.Views;

public sealed partial class ChannelPage : Page
{
    public ChannelViewModel ViewModel { get; }

    public ChannelPage()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<ChannelViewModel>();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        try
        {
            if (e.Parameter is string id)
                await ViewModel.LoadChannelAsync(id);
        }
        catch (Exception ex)
        {
            var dialog = new ContentDialog()
            {
                XamlRoot = XamlRoot,
                Title = "Error",
                Content = new ScrollViewer
                {
                    Content = new TextBlock
                    {
                        Text = ex.ToString(),
                        TextWrapping = TextWrapping.Wrap,
                        IsTextSelectionEnabled = true
                    }
                },
                CloseButtonText = "OK"
            };

            await dialog.ShowAsync();
        }
    }

    private void Play_Clicked(string id)
    {
        ViewModel.Play(id);
    }

    private void Description_Click(object sender, RoutedEventArgs e)
    {
        var description = (sender as Button)?.Tag;

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Content = description,
            Title = ViewModel.Title,
            PrimaryButtonText = "Close",
        };

        _ = dialog.ShowAsync();
    }

    private void Tab_Changed(object sender, RoutedEventArgs e)
    {
        var radioBtn = sender as RadioButton;

        if (radioBtn?.Tag is ChannelTab tab)
            ViewModel.SelectedTab = tab;
    }
}
