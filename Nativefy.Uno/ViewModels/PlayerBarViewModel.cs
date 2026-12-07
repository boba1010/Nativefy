using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Dispatching;
using Nativefy.Shared.Messages;
using Nativefy.Shared.Models;
using Nativefy.Shared.Models.Media;
using Nativefy.Shared.Services.LocalMetadata;
using Nativefy.Uno.Playback;

namespace Nativefy.Uno.ViewModels;

public enum DownloadStatus
{
    Downloading,

    Downloaded,

    Failed,

    Canceled,
}

public sealed partial class PlayerBarViewModel : ObservableObject
{
    private readonly DispatcherQueue _dispatcherQueue;
    private readonly IHistoryService _history;

    private Notification _downloadedNotification = new() { Severity = Severity.Info };
    private Notification _downloadProgressNotification = new() { Severity = Severity.Info };
    private Notification _downloadFailedNotification = new() { Severity = Severity.Failure };
    private Notification _downloadCanceledNotification = new() { Severity = Severity.Warning };

    private string? _itemTitle;

    [ObservableProperty]
    public partial string ImageUrl { get; set; } = "ms-appx:///image.png";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlayPauseGlyph))]
    public partial bool IsPlaying { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsForwardEnabled))]
    [NotifyPropertyChangedFor(nameof(IsBackwardEnabled))]
    public partial uint CurrentIndex { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsForwardEnabled))]
    public partial uint QueueCount { get; set; }

    public bool IsForwardEnabled => QueueCount > 0 && CurrentIndex < QueueCount - 1;
    public bool IsBackwardEnabled => QueueCount > 0 && CurrentIndex > 0;
    public string PlayPauseGlyph => IsPlaying ? "\uE769" : "\uE768";

    public PlaybackController PlaybackController { get; }

    [ObservableProperty]
    public partial double DownloadProgress { get; set; }

    public string DownloadSpeed { get; set; } = string.Empty;

    public string DownloadEta { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DownloadStatus DownloadStatus { get; set; }

    public PlayerBarViewModel(PlaybackController controller, IHistoryService history)
    {
        PlaybackController = controller;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        _history = history;

        WeakReferenceMessenger.Default.Register<PlayPlaylistMessage>(this, async (r, m) =>
        {
            var playlist = m.Playlist;

            if (playlist.Items.Count <= 0)
                return;

            PlaybackController.ClearQueue();

            var firstItem = playlist.Items[0];
            _itemTitle = firstItem.Title;
            ImageUrl = firstItem.ImageUrl;

            Show();

            _history.UpdateOrAdd(new HistoryPlaylist()
            {
                Id = playlist.Id,
                Title = playlist.Title,
                Author = playlist.Author,
                ImageUrl = playlist.ImageUrl,
                Url = playlist.Url,
                Items = [.. playlist.Items.Select(i => new HistoryMediaItem(i.Id, i.Url, i.ImageUrl, i.Title, i.Author,
                    i.AuthorImageUrl, i.Views, i.UploadDate, i.Duration))]
            });

            await PlaybackController.PlayPlaylistAsync(playlist);
        });

        WeakReferenceMessenger.Default.Register<PlayItemMessage>(this, async (r, m) =>
        {
            var item = m.Item;

            PlaybackController.ClearQueue();

            item.Duration = item.Duration.Subtract(new(0, 0, 1));
            _itemTitle = item.Title;
            ImageUrl = item.ImageUrl;
            Show();

            _history.UpdateOrAdd(new HistoryMediaItem(item.Id, item.Url, item.ImageUrl, item.Title, item.Author, item.AuthorImageUrl,
                item.Views, item.UploadDate, item.Duration));

            await PlaybackController.PlayItemAsync(item);
        });

        WeakReferenceMessenger.Default.Register<MediaReportMessage>(
            this,
            (r, m) =>
            {
                _dispatcherQueue.TryEnqueue(() =>
                {
                    switch (m.Stage)
                    {
                        case MediaReportStage.Downloading:
                            DownloadStatus = DownloadStatus.Downloading;
                            DownloadProgress = 0;

                            UpdateNotifications();

                            _downloadProgressNotification.Title = $"Downloading '{_itemTitle}'";
                            WeakReferenceMessenger.Default.Send(new NotificationMessage(_downloadProgressNotification));
                            break;

                        case MediaReportStage.DownloadProgress:
                            if (m.Progress is not { } progress)
                                break;

                            DownloadProgress = progress.Percentage;
                            DownloadSpeed = progress.BytesPerSecond is { } speed ? $"{speed / 1024 / 1024:F2} MB/s" : string.Empty;
                            DownloadEta = progress.EstimatedRemaining is { } eta ? eta.ToString(@"mm\:ss") : string.Empty;

                            var message = $"Progress: {progress.Percentage:F1}%\n";
                            message += $"Speed: {DownloadSpeed}\n";
                            message += $"ETA: {DownloadEta}";

                            _downloadProgressNotification.Message = message;
                            WeakReferenceMessenger.Default.Send(new NotificationMessage(_downloadProgressNotification));
                            break;

                        case MediaReportStage.Downloaded:
                            DownloadStatus = DownloadStatus.Downloaded;
                            DownloadProgress = 100;
                            DownloadSpeed = string.Empty;
                            DownloadEta = string.Empty;

                            _downloadedNotification.Title = $"Downloaded '{_itemTitle}' Successfully";
                            WeakReferenceMessenger.Default.Send(new NotificationMessage(_downloadedNotification));
                            break;

                        case MediaReportStage.Loaded:
                            DownloadStatus = DownloadStatus.Downloaded;
                            break;

                        case MediaReportStage.Cancelled:
                            DownloadStatus = DownloadStatus.Canceled;
                            DownloadProgress = 100;
                            DownloadSpeed = string.Empty;
                            DownloadEta = string.Empty;

                            _downloadCanceledNotification.Title = $"Download '{_itemTitle}' Canceled";
                            WeakReferenceMessenger.Default.Send(new NotificationMessage(_downloadCanceledNotification));
                            break;
                        case MediaReportStage.Failed:
                            DownloadStatus = DownloadStatus.Failed;
                            DownloadProgress = 100;
                            DownloadSpeed = string.Empty;
                            DownloadEta = string.Empty;

                            _downloadFailedNotification.Title = $"Download '{_itemTitle}' Failed with {m.Exception}";
                            WeakReferenceMessenger.Default.Send(new NotificationMessage(_downloadFailedNotification));
                            break;
                    }
                });
            });

        PlaybackController.QueueChanged += () =>
        {
            _dispatcherQueue.TryEnqueue(UpdateQueueState);
        };

        PlaybackController.CurrentItemChanged += item =>
        {
            _dispatcherQueue.TryEnqueue(() =>
            {
                _itemTitle = item.Title;
                ImageUrl = item.ImageUrl;
            });

            _dispatcherQueue.TryEnqueue(UpdateQueueState);
        };

        PlaybackController.StateChanged += Player_StateChanged;
    }

    private static void Show()
    {
        WeakReferenceMessenger.Default.Send<PlayerBarVisiblityChangedMessage>(new(true));
    }

    private void UpdateNotifications()
    {
        _downloadedNotification = new() { Severity = Severity.Success };
        _downloadProgressNotification = new() { Severity = Severity.Info };
        _downloadFailedNotification = new() { Severity = Severity.Failure };
        _downloadCanceledNotification = new() { Severity = Severity.Warning };
    }

    private void Player_StateChanged(PlayerState state)
    {
        _dispatcherQueue.TryEnqueue(() =>
        {
            if (state is PlayerState.Paused)
                IsPlaying = false;
            else
                IsPlaying = true;
        });
    }

    [RelayCommand]
    public void SkipBackward()
    {
        DownloadStatus = DownloadStatus.Downloaded;
        PlaybackController.SkipPrevious();
    }

    [RelayCommand]
    public void TogglePlay() => PlaybackController.TogglePlay();

    [RelayCommand]
    public void SkipForward()
    {
        DownloadStatus = DownloadStatus.Downloaded;
        PlaybackController.SkipNext();
    }

    [RelayCommand]
    public void CancelDownload() => PlaybackController.CancelDownload();

    private void UpdateQueueState()
    {
        QueueCount = PlaybackController.QueueCount;
        CurrentIndex = PlaybackController.CurrentIndex;
    }
}
