using PulseBar.Core;
using System.Windows;

namespace PulseBar.App;

public partial class OverlayWindow : Window
{
    private readonly NetworkMonitor _monitor;
    public OverlayWindow(NetworkMonitor monitor)
    {
        InitializeComponent();

        // Position the overlay when the window has loaded.
        Loaded += (_, _) => PositionOnTaskbar();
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
            NativeMethods.KeepOnTop(this);
        });
    }

    // Distance from the taskbar's right edge
    // This leaves small room for the tray + clock.
    private const double RightOffset = 330;

    private void PositionOnTaskbar()
    {
        if (!NativeMethods.TryGetTaskbarBounds(out var bar)) return;
        if (PresentationSource.FromVisual(this)?.CompositionTarget is not { } target) return;

        // Taskbar bounds are in device pixels; WPF positions in device-independent units.
        var origin = target.TransformFromDevice.Transform(new Point(bar.Left, bar.Top));
        var size = target.TransformFromDevice.Transform(new Point(bar.Width, bar.Height));

        Left = origin.X + size.X - ActualWidth - RightOffset;
        Top = origin.Y + (size.Y - ActualHeight) / 2;
    }
}