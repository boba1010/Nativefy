namespace Nativefy.Uno.Views.Controls;

public sealed partial class PlayerTransportControls : MediaTransportControls
{
    private TextBlock? _timeElapsed;
    private TextBlock? _timeRemaining;
    private Slider? _progressSlider;

    public TimeSpan Duration
    {
        get => (TimeSpan)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public static readonly DependencyProperty DurationProperty =
        DependencyProperty.Register(
            nameof(Duration),
            typeof(TimeSpan),
            typeof(PlayerTransportControls),
            new PropertyMetadata(TimeSpan.Zero, (d, _) => ((PlayerTransportControls)d).UpdateTimeUI()));

    public PlayerTransportControls()
    {
        DefaultStyleKey = typeof(MediaTransportControls);
    }

    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _timeElapsed = GetTemplateChild("TimeElapsedElement") as TextBlock;
        _timeRemaining = GetTemplateChild("TimeRemainingElement") as TextBlock;
        _progressSlider = GetTemplateChild("ProgressSlider") as Slider;
        UpdateTimeUI();
    }

    public void UpdateTimeUI(TimeSpan? currentPosition = null)
    {
        if (Duration <= TimeSpan.Zero) return;

        var pos = currentPosition ?? TimeSpan.Zero;
        if (pos < TimeSpan.Zero) pos = TimeSpan.Zero;
        var remaining = Duration - pos;
        if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;

        if (_progressSlider is not null)
        {
            _progressSlider.Maximum = Duration.TotalSeconds;
            _progressSlider.Value = pos.TotalSeconds;
        }

        if (_timeElapsed is not null)
            _timeElapsed.Text = pos.ToString(@"h\:mm\:ss");

        if (_timeRemaining is not null)
            _timeRemaining.Text = "-" + remaining.ToString(@"h\:mm\:ss");
    }
}
