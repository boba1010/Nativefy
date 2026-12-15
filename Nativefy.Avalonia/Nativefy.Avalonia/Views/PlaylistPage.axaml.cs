using Avalonia.Controls;
using Avalonia.Controls.Primitives;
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

    private void VideosControl_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (VideosControl.ItemsPanelRoot is not UniformGrid panel)
            return;

        var width = e.NewSize.Width;

        panel.Columns = width switch
        {
            < 600 => 1,
            < 1050 => 2,
            _ => 3
        };
    }

    private void Play_Click(object? sender, RoutedEventArgs e)
    {
        var item = (sender as Button)?.Tag as MediaItem;
        if (item is null)
            return;

        ViewModel.PlayItem(item);
    }
}