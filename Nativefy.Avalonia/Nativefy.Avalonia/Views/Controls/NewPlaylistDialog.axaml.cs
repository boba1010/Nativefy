using FluentAvalonia.UI.Controls;
using Nativefy.Shared.Models.Media;
using System;

namespace Nativefy.Avalonia.Views.Controls;

public partial class NewPlaylistDialog : FAContentDialog
{
    protected override Type StyleKeyOverride => typeof(FAContentDialog);

    public LocalPlaylist? Playlist { get; private set; } = new()
    {
        Author = "You",
        Id = Guid.NewGuid().ToString(),
        CreatedAt = DateTime.Now,
        UpdatedAt = DateTime.Now,
    };

    public NewPlaylistDialog()
    {
        InitializeComponent();
    }

    private void ContentDialog_PrimaryButtonClick(FAContentDialog sender, FAContentDialogButtonClickEventArgs args)
    {
        var name = PlaylistNameBox.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            Playlist = null;
            return;
        }

        Playlist?.Title = name;

        var coverUrl = PlaylistCoverUrlBox.Text?.Trim();
        if (!string.IsNullOrEmpty(coverUrl))
            Playlist?.ImageUrl = coverUrl;
    }

    private void ContentDialog_SecondaryButtonClick(FAContentDialog sender, FAContentDialogButtonClickEventArgs args)
    {
        Playlist = null;
    }
}