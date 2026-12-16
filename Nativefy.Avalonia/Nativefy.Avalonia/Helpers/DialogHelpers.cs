using Avalonia;
using Avalonia.Controls;
using FluentAvalonia.UI.Controls;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Helpers;

public static class DialogHelpers
{
    public static async Task ShowErrorDialogAsync(string title, string message, Visual? visual = null)
    {
        var dialog = new FAContentDialog()
        {
            Title = title,
            Content = new ScrollViewer() { Content = new TextBlock() { Text = message } },
            PrimaryButtonText = "OK",
        };

        var toplevel = TopLevel.GetTopLevel(visual);
        if (toplevel is not null)
            await dialog.ShowAsync(toplevel);
    }

    public static async Task<FAContentDialogResult> ShowContentDialogAsync(string title, object? content = null, string primaryText = "OK", string? secondaryText = null, Visual? visual = null)
    {
        var dialog = new FAContentDialog()
        {
            Title = title,
            Content = new ScrollViewer() { Content = content },
            PrimaryButtonText = primaryText,
            SecondaryButtonText = secondaryText,
        };

        var toplevel = TopLevel.GetTopLevel(visual);
        if (toplevel is not null)
            return await dialog.ShowAsync(toplevel);

        return FAContentDialogResult.None;
    }
}
