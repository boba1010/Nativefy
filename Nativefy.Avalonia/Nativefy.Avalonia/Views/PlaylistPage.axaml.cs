using Avalonia.Controls;
using Avalonia.Interactivity;
using FluentAvalonia.UI.Navigation;
using Nativefy.Avalonia.Helpers;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.ViewModels;
using System;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Views;

public partial class PlaylistPage : FAPage
{
    public PlaylistViewModel ViewModel { get; } = null!;

    public PlaylistPage()
    {
        ViewModel = AppServices.GetService<PlaylistViewModel>();
        DataContext = ViewModel;

        InitializeComponent();
    }

    protected override async Task OnFAFrameNavigatedTo(object? sender, FANavigationEventArgs args)
    {
        try
        {
            if (args.Parameter is string id && !string.IsNullOrWhiteSpace(id))
                ViewModel.LoadPlaylist(id);
        }
        catch (Exception ex)
        {
            await ErrorHelpers.ShowErrorDialogAsync("Error", ex.ToString());
        }
    }

    private void Play_Click(object? sender, RoutedEventArgs e)
    {
        var item = (sender as Button)?.Tag as MediaItem;
        if (item is null)
            return;

        ViewModel.PlayItem(item);
    }

    private void PlaylistVideosView_PlayItem(MediaItem? item)
    {
        if (item is null)
            return;

        ViewModel.PlayItem(item);
    }
}