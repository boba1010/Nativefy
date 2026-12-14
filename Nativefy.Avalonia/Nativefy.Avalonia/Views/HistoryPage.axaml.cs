using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Nativefy.Avalonia.Helpers;
using Nativefy.Engine.Search;
using Nativefy.Shared.Messages;
using Nativefy.Shared.ViewModels;
using System;

namespace Nativefy.Avalonia.Views;

public partial class HistoryPage : FAPage
{
    public HistoryViewModel ViewModel { get; }

    public HistoryPage()
    {
        ViewModel = AppServices.Services.GetRequiredService<HistoryViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        Loaded += HistoryPage_Loaded;
    }

    private async void HistoryPage_Loaded(object? sender, RoutedEventArgs e)
    {
        try
        {
            ViewModel.LoadHistory();
        }
        catch (Exception ex)
        {
            await ErrorHelpers.ShowErrorDialogAsync("Error", ex.ToString());
        }
    }

    private void HistoryControl_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (HistoryControl.ItemsPanelRoot is not UniformGrid panel)
            return;

        var width = e.NewSize.Width;

        panel.Columns = width switch
        {
            < 600 => 1,
            < 1050 => 2,
            _ => 3
        };
    }

    private async void Result_ItemInvoked(object? sender, RoutedEventArgs e)
    {
        var result = (sender as Button)?.Tag as ISearchResult;

        if (result is IPlayableSearchResult playable)
        {
            if (playable is Playlist playlist && Navigation is not null)
                Frame.Navigate(typeof(PlaylistPage), playlist.Id);
            else if (playable is Video video)
            {
                WeakReferenceMessenger.Default.Send(new PlayItemMessage(new()
                {
                    Id = video.Id,
                    Url = video.Url,
                    Author = video.Author,
                    Duration = video.Duration,
                    ImageUrl = video.ImageUrl,
                    Title = video.Title,
                    AuthorImageUrl = video.AuthorImageUrl,
                    UploadDate = video.PublishedTime,
                    Views = video.Views,
                }));
            }
        }
    }

    private void Like_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is null)
            return;

        var btn = (Button)sender;
        if (btn.Tag is null)
            return;

        ViewModel.LikeMedia((string)btn.Tag);
    }

    private void OnRadioFilterButtonChecked(object? sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton { IsChecked: true, Tag: string tag })
            return;

        ViewModel.Filter(tag);
    }
}