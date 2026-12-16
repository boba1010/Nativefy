using FluentAvalonia.UI.Navigation;
using Microsoft.Extensions.DependencyInjection;
using Nativefy.Avalonia.Helpers;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.ViewModels;
using System;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Views;

public partial class OnlinePlaylistPage : FAPage
{
    public OnlinePlaylistViewModel ViewModel { get; } = null!;

    public OnlinePlaylistPage()
    {
        ViewModel = AppServices.Services.GetRequiredService<OnlinePlaylistViewModel>();
        DataContext = ViewModel;

        InitializeComponent();
    }

    protected override async Task OnFAFrameNavigatedTo(object? sender, FANavigationEventArgs args)
    {
        try
        {
            if (args.Parameter is string id && !string.IsNullOrWhiteSpace(id))
                await ViewModel.LoadPlaylistAsync(id);
        }
        catch (Exception ex)
        {
            await DialogHelpers.ShowErrorDialogAsync("Error", ex.ToString(), visual: this);
        }
    }

    private void VideosView_PlayClicked(MediaItem item)
    {
        ViewModel.PlayItem(item);
    }

    private void VideosView_LikeClicked(MediaItem item)
    {
        ViewModel.LikeItem(item.Id);
    }
}