using System.Windows.Forms;
using PulseBar.Core;
using System.Drawing;

namespace PulseBar.App;

public sealed class TrayIconService : IDisposable
{
    private readonly NotifyIcon _icon;
    private readonly NetworkMonitor _monitor;
    private readonly ToolStripMenuItem _adapterMenu = new("Network Adapters");

    public TrayIconService(NetworkMonitor monitor, Action exit)
    {
        _monitor = monitor;

        var startupItem = new ToolStripMenuItem("Run at StartUp")
        {
            CheckOnClick = true,
            Checked = StartupManager.IsEnabled
        };

        startupItem.CheckedChanged += (_, _) => StartupManager.SetEnabled(startupItem.Checked);

        var menu = new ContextMenuStrip();
        menu.Opening += (_, _) => RebuildAdapterMenu();
        menu.Items.Add(_adapterMenu);
        menu.Items.Add(startupItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => exit());

        _icon = new NotifyIcon
        {
            Icon = SystemIcons.Application, // TODO: Replace with a custom icon (Placeholder for now)
            ContextMenuStrip = menu,
            Text = "PulseBar",
            Visible = true,
        };
    }

    private void RebuildAdapterMenu()
    {
        _adapterMenu.DropDownItems.Clear();
        AddItem("Auto (all active)", null);

        foreach (var adapter in NetworkMonitor.GetAdapters())
            AddItem(adapter.Name, null);

        void AddItem(string txt, string? id)
        {
            var item = new ToolStripMenuItem(txt)
            {
                Checked = _monitor.AdapterId == id
            };

            item.Click += (_, _) => _monitor.AdapterId = id;
            _adapterMenu.DropDownItems.Add(item);
        }
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();     
    }   
}