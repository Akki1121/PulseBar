using PulseBar.Core;
using System.Windows;

namespace PulseBar.App;

public partial class App : Application
{
    private NetworkMonitor? _monitor;
    private OverlayWindow? _overlay;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _monitor = new NetworkMonitor();
        _overlay = new OverlayWindow(_monitor);
        _overlay.Show();
        _monitor.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _monitor?.Dispose();
        base.OnExit(e);
    }
}