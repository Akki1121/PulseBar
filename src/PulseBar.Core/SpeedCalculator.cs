namespace PulseBar.Core;

public static class SpeedCalculator
{
    public static NetworkSpeed CalculateSpeed(NetworkSnapshot previousSnapshot, NetworkSnapshot currentSnapshot)
    {
        double seconds = (currentSnapshot.TimestampUtc - previousSnapshot.TimestampUtc).TotalSeconds;
        if (seconds <= 0) return default;

        long down = currentSnapshot.BytesReceived - previousSnapshot.BytesReceived;
        long up = currentSnapshot.BytesSent - previousSnapshot.BytesSent;

        if (down < 0) down = 0;
        if (up < 0) up = 0;

        return new NetworkSpeed(down / seconds, up / seconds);
    }
}
