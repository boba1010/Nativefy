using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using FluentAvalonia.UI.Navigation;
using Microsoft.Extensions.DependencyInjection;
using Nativefy.Avalonia.Helpers;
using Nativefy.Engine.Search;
using Nativefy.Shared.Messages;
using Nativefy.Shared.ViewModels;
using System;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Views;

public partial class SearchPage : FAPage
{
    public SearchViewModel ViewModel { get; }

    public SearchPage()
    {
        ViewModel = AppServices.Services.GetRequiredService<SearchViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        WeakReferenceMessenger.Default.Register<SearchMessage>(this, (r, m) =>
        {
            _ = ViewModel.ExecuteSearchAsync(m.Query);
        });
    }

    protected override async Task OnFAFrameNavigatedTo(object? sender, FANavigationEventArgs args)
    {
        try
        {
            if (args.Parameter is string query && !string.IsNullOrEmpty(query))
                await ViewModel.ExecuteSearchAsync(query);
        }
        catch (Exception ex)
        {
            await ErrorHelpers.ShowErrorDialogAsync("Error", ex.ToString());
        }
    }

    protected override void OnNavigatedFrom(NavigatedFromEventArgs e)
    {
        base.OnNavigatedFrom(e);

        if (e.NavigationType == NavigationType.Pop)
            WeakReferenceMessenger.Default.UnregisterAll(this);
    }

    private void ResultsControl_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (ResultsControl.ItemsPanelRoot is not UniformGrid panel)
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
            if (playable is Playlist playlist)
                Frame.Navigate(typeof(OnlinePlaylistPage), playlist.Id);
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
        //else if (result is Channel channel && Navigation is not null)
        //    await Navigation.PushAsync(new ChannelPage(channel.Id));
    }

    private void Like_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is null)
            return;

        var btn = (Button)sender;
        if (btn.Tag is null)
            return;

        _ = ViewModel.LikeMediaAsync((string)btn.Tag);
    }
}