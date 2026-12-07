using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Microsoft.Extensions.DependencyInjection;
using Nativefy.Avalonia.ViewModels;
using System;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Views;

public partial class HomePage : ContentPage
{
    public HomeViewModel ViewModel { get; set; }

    public HomePage()
    {
        ViewModel = AppServices.Services.GetRequiredService<HomeViewModel>();
        DataContext = ViewModel;

        InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        try
        {
            await ViewModel.LoadHomeFeedAsync();
        }
        catch (Exception ex)
        {
            await ShowErrorDialogAsync("Error", ex.ToString());
        }
    }

    private async Task ShowErrorDialogAsync(string title, string message)
    {
        var okButton = new Button
        {
            Content = "OK",
            HorizontalAlignment = HorizontalAlignment.Right,
            MinWidth = 80
        };

        var dialog = new Window
        {
            Title = title,
            Width = 420,
            Height = 280,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = true,
            Content = new Grid
            {
                RowDefinitions = new("*,Auto"),
                Margin = new Thickness(16),
                RowSpacing = 12,
                Children =
                {
                    new ScrollViewer
                    {
                        Content = new SelectableTextBlock
                        {
                            Text = message,
                            TextWrapping = TextWrapping.Wrap
                        }
                    },
                    okButton
                }
            }
        };

        Grid.SetRow(okButton, 1);
        okButton.Click += (_, _) => dialog.Close();

        if (TopLevel.GetTopLevel(this) is Window owner)
            await dialog.ShowDialog(owner);
        else
            dialog.Show();
    }

    private void VideosView_PlayItem(Nativefy.Shared.Models.Media.MediaItem? media)
    {
        if (media is null)
            return;
        ViewModel.Play(media);
    }
}