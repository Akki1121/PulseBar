using System.Net.NetworkInformation;

namespace PulseBar.Core;

public sealed class NetworkMonitor : IDisposable
{
    private readonly Timer _timer;
    private NetworkSnapshot? _previous;
    private string? _adapterId;

    public NetworkMonitor() => _timer = new Timer(OnTick);

    /// <summary>null = auto (all active adapters combined).</summary>
    
    public string? AdapterId
    {
        get => _adapterId;
        set
        {
            _adapterId = value;
            _previous = null; // reset so we don't get a spike
        }
    }

    public event EventHandler<NetworkSpeed>? SpeedUpdated;

    public void Start() => _timer.Change(TimeSpan.Zero, TimeSpan.FromSeconds(1));

    public static IReadOnlyList<AdapterInfo> GetAdapters() =>
        NetworkInterface.GetAllNetworkInterfaces()
        .Where(IsUsable)
        .Select(nic => new AdapterInfo(nic.Id, nic.Name))
        .ToList();

    private static bool IsUsable(NetworkInterface nic) =>
        nic.OperationalStatus == OperationalStatus.Up &&
        nic.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel);

    private void OnTick(object? state)
    {
        var current = TakeSnapshot();
        if (_previous is { } previous)
            SpeedUpdated?.Invoke(this, SpeedCalculator.CalculateSpeed(previous, current));
        _previous = current;
    }

    private NetworkSnapshot TakeSnapshot()
    {
        long received = 0, sent = 0;
        string? id = _adapterId;

        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (!IsUsable(nic)) continue;
            if (id is not null && nic.Id != id) continue;
            var stats = nic.GetIPv4Statistics();
            received += stats.BytesReceived;
            sent += stats.BytesSent;
        }
        return new NetworkSnapshot(received, sent, DateTime.UtcNow);
    }

    public void Dispose() => _timer.Dispose();
}
