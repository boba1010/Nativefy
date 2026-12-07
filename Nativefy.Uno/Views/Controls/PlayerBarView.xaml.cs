using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Nativefy.Shared.Messages;

namespace Nativefy.Uno.Views.Controls;

public sealed partial class PlayerBarView : UserControl
{
    private bool _isDragging;
    private bool _ignoreNextTap;
    private double _normX = 1.0; // 1.0 = right edge, 0.0 = left edge
    private double _normY = 1.0; // 1.0 = bottom edge, 0.0 = top edge

    public PlayerBarViewModel ViewModel { get; }

    public new event Action? Tapped;

    public PlayerBarView()
    {
        InitializeComponent();

        ViewModel = App.Services.GetRequiredService<PlayerBarViewModel>();

        WeakReferenceMessenger.Default.Register<PlayerBarVisiblityChangedMessage>(this, (_, m) => Show());
    }

    private void RootContainer_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        ApplyNormalizedPosition();
    }

    private void MiniPlayerBox_ManipulationDelta(object sender, ManipulationDeltaRoutedEventArgs e)
    {
        _isDragging = true;

        if (MiniPlayerBox.Parent is not FrameworkElement container)
            return;

        double maxTravelX = Math.Max(0, container.ActualWidth - MiniPlayerBox.ActualWidth - 24);
        double maxTravelY = Math.Max(0, container.ActualHeight - MiniPlayerBox.ActualHeight - 84);

        double newX = Math.Clamp(MiniPlayerTransform.X + e.Delta.Translation.X, -maxTravelX, 0);
        double newY = Math.Clamp(MiniPlayerTransform.Y + e.Delta.Translation.Y, -maxTravelY, 0);

        MiniPlayerTransform.X = newX;
        MiniPlayerTransform.Y = newY;

        // Save position as a 0..1 percentage of available travel space
        _normX = maxTravelX > 0 ? 1.0 + (newX / maxTravelX) : 1.0;
        _normY = maxTravelY > 0 ? 1.0 + (newY / maxTravelY) : 1.0;
    }

    private void MiniPlayerBox_ManipulationCompleted(object sender, ManipulationCompletedRoutedEventArgs e)
    {
        // Snap horizontally to nearest left (0.0) or right (1.0) edge
        _normX = _normX < 0.5 ? 0.0 : 1.0;
        ApplyNormalizedPosition();

        DispatcherQueue.TryEnqueue(() => _isDragging = false);
    }

    private void ApplyNormalizedPosition()
    {
        if (MiniPlayerBox.Parent is not FrameworkElement container)
            return;

        double maxTravelX = Math.Max(0, container.ActualWidth - MiniPlayerBox.ActualWidth - 24);
        double maxTravelY = Math.Max(0, container.ActualHeight - MiniPlayerBox.ActualHeight - 84);

        MiniPlayerTransform.X = -maxTravelX * (1.0 - Math.Clamp(_normX, 0.0, 1.0));
        MiniPlayerTransform.Y = -maxTravelY * (1.0 - Math.Clamp(_normY, 0.0, 1.0));
    }

    private void MiniPlayerBox_Tapped(object sender, TappedRoutedEventArgs e)
    {
        DependencyObject? source = e.OriginalSource as DependencyObject;
        while (source != null && !ReferenceEquals(source, sender))
        {
            if (source is ButtonBase)
                return;
            source = VisualTreeHelper.GetParent(source);
        }

        if (_isDragging)
            return;

        Tapped?.Invoke();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        _ignoreNextTap = true;
        Visibility = Visibility.Collapsed;
        ViewModel.PlaybackController.Pause();
    }

    public void Show()
    {
        _ignoreNextTap = false;
        Visibility = Visibility.Visible;
    }

    public void Hide()
    {
        _ignoreNextTap = true;
        Visibility = Visibility.Collapsed;
    }

    private void IgnoreClick(object sender, RoutedEventArgs e)
    {
        _ignoreNextTap = true;
    }
}
