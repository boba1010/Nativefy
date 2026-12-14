using Avalonia.Controls;
using Avalonia.VisualTree;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Navigation;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Views;

public class FAPage : ContentPage
{
    public FAFrame Frame => this.FindAncestorOfType<FAFrame>()!;

    public FAPage()
    {
        AddHandler(FAFrame.NavigatedToEvent, async (sender, args) => await OnFAFrameNavigatedTo(sender, args));
    }

    protected virtual async Task OnFAFrameNavigatedTo(object? sender, FANavigationEventArgs args) { }
}
