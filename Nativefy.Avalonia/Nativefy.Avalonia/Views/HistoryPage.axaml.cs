using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Nativefy.Avalonia.Helpers;
using Nativefy.Engine.Search;
using Nativefy.Shared.Messages;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.ViewModels;
using System;
using static System.Net.Mime.MediaTypeNames;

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

    private void HistoryPage_Loaded(object? sender, RoutedEventArgs e)
    {
        ViewModel.LoadHistory();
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

    private void Result_ItemInvoked(object? sender, RoutedEventArgs e)
    {
        var tag = (sender as Button)?.Tag;

        if (tag is HistoryItem historyItem)
        {
            if (historyItem is HistoryPlaylist playlist)
                Frame.Navigate(typeof(PlaylistPage), playlist.Id);
            else if (historyItem is HistoryMediaItem media)
            {
                WeakReferenceMessenger.Default.Send(new PlayItemMessage(new()
                {
                    Id = media.Id,
                    Url = media.Url,
                    Author = media.Author,
                    Duration = media.Duration,
                    ImageUrl = media.ImageUrl,
                    Title = media.Title,
                    AuthorImageUrl = media.AuthorImageUrl,
                    UploadDate = media.UploadDate,
                    Views = media.Views,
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