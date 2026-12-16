using Avalonia.Interactivity;
using Microsoft.Extensions.DependencyInjection;
using Nativefy.Avalonia.Helpers;
using Nativefy.Avalonia.ViewModels;
using Nativefy.Shared.Models.Media;
using System;

namespace Nativefy.Avalonia.Views;

public partial class HomePage : FAPage
{
    public HomeViewModel ViewModel { get; set; }

    public HomePage()
    {
        ViewModel = AppServices.Services.GetRequiredService<HomeViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        Loaded += HomePage_Loaded;
    }

    private async void HomePage_Loaded(object? sender, RoutedEventArgs e)
    {
        try
        {
            await ViewModel.LoadHomeFeedAsync();
        }
        catch (Exception ex)
        {
            await DialogHelpers.ShowErrorDialogAsync("Error", ex.ToString(), visual: this);
        }
    }

    private void VideosView_PlayItem(MediaItem? media)
    {
        if (media is null)
            return;
        ViewModel.Play(media);
    }
}