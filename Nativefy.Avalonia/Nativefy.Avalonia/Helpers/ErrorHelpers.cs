using Avalonia.Controls;
using FluentAvalonia.UI.Controls;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Helpers;

public static class ErrorHelpers
{
    public static async Task ShowErrorDialogAsync(string title, string message)
    {
        var dialog = new FAContentDialog()
        {
            Title = title,
            Content = new ScrollViewer() { Content = new TextBlock() { Text = message } },
            PrimaryButtonText = "OK",
        };

        await dialog.ShowAsync();
    }
}
