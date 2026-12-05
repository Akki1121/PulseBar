using PulseBar.Core;
using System.Windows;

namespace PulseBar.App;

public partial class OverlayWindow : Window
{
    private readonly NetworkMonitor _monitor;
    public OverlayWindow(NetworkMonitor monitor)
    {
        InitializeComponent();
        _monitor = monitor;
        _monitor.SpeedUpdated += OnSpeedUpdated;

        MouseLeftButtonDown += (_, _) => DragMove(); //dreg to reposition
    }

    protected override void OnClosed(EventArgs e)
    {
        _monitor.SpeedUpdated -= OnSpeedUpdated;
        base.OnClosed(e);
    }

    private void OnSpeedUpdated(object? sender, NetworkSpeed speed)
    {
        // The monitor ticks on a background thread; UI updates must go through the Dispatcher.

        Dispatcher.InvokeAsync(() =>
        {
            DownText.Text = $"↓ {SpeedFormatter.Format(speed.DownloadBytesPerSecond)}";
            UpText.Text = $"↑ {SpeedFormatter.Format(speed.UploadBytesPerSecond)}";
        });
    }
}