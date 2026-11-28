namespace PulseBar.Core;

public static class SpeedFormatter
{
    private static readonly string[] Units = ["B/s", "KB/s", "MB/s", "GB/s" /*, "TB/s", "PB/s"*/]; // TB and PB? Let's get Mbps working before we start dreaming that big.

    public static string Format(double bytesPerSecond)
    {
        double value = bytesPerSecond;
        int unit = 0;

        while (value >= 1024 && unit < Units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        //return $"{value:F2} {Units[unit]}";
        return unit == 0 ? $"{value:0} {Units[unit]}" : $"{value:0.0} {Units[unit]}";
    }
}
