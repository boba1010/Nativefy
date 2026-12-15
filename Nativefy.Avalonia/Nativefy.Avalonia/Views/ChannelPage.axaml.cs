using Avalonia.Controls;
using Avalonia.Interactivity;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Navigation;
using Nativefy.Avalonia.Helpers;
using Nativefy.Engine.Channels;
using Nativefy.Shared.ViewModels;
using System;
using System.Threading.Tasks;

namespace Nativefy.Avalonia.Views;

public partial class ChannelPage : FAPage
{
    public ChannelViewModel ViewModel { get; }

    public ChannelPage()
    {
        ViewModel = AppServices.GetService<ChannelViewModel>();
        DataContext = ViewModel;

        InitializeComponent();
    }

    protected override async Task OnFAFrameNavigatedTo(object? sender, FANavigationEventArgs args)
    {
        try
        {
            if (args.Parameter is string id)
                await ViewModel.LoadChannelAsync(id);
        }
        catch (Exception ex)
        {
            await ErrorHelpers.ShowErrorDialogAsync("Error", ex.ToString());
        }
    }

    private void Play_Clicked(string id)
    {
        ViewModel.Play(id);
    }

    private void Description_Click(object sender, RoutedEventArgs e)
    {
        var description = (sender as Button)?.Tag;

        var dialog = new FAContentDialog
        {
            Content = description,
            Title = ViewModel.Title,
            PrimaryButtonText = "Close",
        };

        _ = dialog.ShowAsync();
    }

    private void Tab_Changed(object sender, RoutedEventArgs e)
    {
        var radioBtn = sender as RadioButton;

        var isChecked = radioBtn is not null && radioBtn.IsChecked.HasValue && radioBtn.IsChecked.Value;
        if (!isChecked)
            return;

        if (radioBtn?.Tag is ChannelTab tab)
            ViewModel.SelectedTab = tab;
    }
}