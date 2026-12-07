using System.Windows;
using PulseBar.Core;

namespace PulseBar.App;

public partial class App : Application
{
    private NetworkMonitor? _monitor;
    private OverlayWindow? _overlay;
    private Mutex? _singleInstance;
    private TrayIconService? _trayIcon;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _singleInstance = new Mutex(true, "PulseBar.SingleInstance", out bool isFirst);
        if (!isFirst)
        {
            // MessageBox.Show("PulseBar is already running.", "PulseBar", MessageBoxButton.OK, MessageBoxImage.Information);
            Shutdown();
            return;
        }

        _monitor = new NetworkMonitor();
        _overlay = new OverlayWindow(_monitor);
        _trayIcon = new TrayIconService(_monitor, () => Shutdown());

        _overlay.Show();
        _monitor.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _trayIcon?.Dispose();
        _monitor?.Dispose();
        base.OnExit(e);
    }
}