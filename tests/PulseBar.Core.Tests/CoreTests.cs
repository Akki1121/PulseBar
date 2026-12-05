namespace PulseBar.Core.Tests;

public class CoreTests
{
    private static readonly DateTime T0 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Calculate_bytes_per_second()
    {
        var a = new NetworkSnapshot(1000, 500, T0);
        var b = new NetworkSnapshot(3000, 1500, T0.AddSeconds(2));

        var speed = SpeedCalculator.CalculateSpeed(a, b);

        Assert.Equal(1000, speed.DownloadBytesPerSecond);
        Assert.Equal(500, speed.UploadBytesPerSecond);
    }

    [Fact]
    public void Counter_reset_gives_zer0_not_negative()
    {
        var a = new NetworkSnapshot(5000, 5000, T0);
        var b = new NetworkSnapshot(100, 100, T0.AddSeconds(1));

        var speed = SpeedCalculator.CalculateSpeed(a, b);

        Assert.Equal(0, speed.DownloadBytesPerSecond);
        Assert.Equal(0, speed.UploadBytesPerSecond);
    }

    [Theory]
    [InlineData(0, "0 B/s")]
    [InlineData(1536, "1.5 KB/s")]
    [InlineData(5 * 1024 * 1024, "5.0 MB/s")]
    public void Format_speed(double bytesPerSecond, string expected) => 
        Assert.Equal(expected, SpeedFormatter.Format(bytesPerSecond));
}
