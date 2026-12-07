using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Nativefy.Engine.Search;
using Nativefy.Shared.Messages;
using Nativefy.Shared.ViewModels;
using System;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Views;

public partial class SearchPage : ContentPage
{
    private readonly string? _initialQuery;
    private bool _hasSearched;

    public SearchViewModel ViewModel { get; }

    public SearchPage() : this("") { }

    public SearchPage(string searchQuery)
    {
        ViewModel = AppServices.Services.GetRequiredService<SearchViewModel>();
        DataContext = ViewModel;

        InitializeComponent();

        _initialQuery = searchQuery;

        WeakReferenceMessenger.Default.Register<SearchMessage>(this, (r, m) =>
        {
            _ = ViewModel.ExecuteSearchAsync(m.Query);
        });
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (_hasSearched || string.IsNullOrWhiteSpace(_initialQuery))
            return;

        _hasSearched = true;

        try
        {
            await ViewModel.ExecuteSearchAsync(_initialQuery);
        }
        catch (Exception ex)
        {
            await ShowErrorDialogAsync("Error", ex.ToString());
        }
    }

    protected override void OnNavigatedFrom(NavigatedFromEventArgs e)
    {
        base.OnNavigatedFrom(e);

        if (e.NavigationType == NavigationType.Pop)
            WeakReferenceMessenger.Default.UnregisterAll(this);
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
            //if (playable is Playlist playlist && Navigation is not null)
            //    await Navigation.PushAsync(new OnlinePlaylistPage(playlist.Id));
            //else if (playable is Video video)
            //{
            //    WeakReferenceMessenger.Default.Send(new PlayItemMessage(new()
            //    {
            //        Id = video.Id,
            //        Url = video.Url,
            //        Author = video.Author,
            //        Duration = video.Duration,
            //        ImageUrl = video.ImageUrl,
            //        Title = video.Title,
            //        AuthorImageUrl = video.AuthorImageUrl,
            //        UploadDate = video.PublishedTime,
            //        Views = video.Views,
            //    }));
            //}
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