using Avalonia.Interactivity;
using Nativefy.Shared.ViewModels;
using System.Diagnostics;

namespace Nativefy.Avalonia.Views;

public partial class SettingsPage : FAPage
{
    public SettingsViewModel ViewModel { get; } = null!;

    public SettingsPage()
    {
        ViewModel = AppServices.GetService<SettingsViewModel>();
        DataContext = ViewModel;

        InitializeComponent();
    }

    private void OnGitHubClick(object? sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://github.com/boba1010/Nativefy",
            UseShellExecute = true
        });
    }
}