namespace PulseBar.Core;

public readonly record struct NetworkSnapshot(long BytesReceived, long BytesSent, DateTime TimestampUtc);
public readonly record struct NetworkSpeed(double DownloadBytesPerSecond, double UploadBytesPerSecond);
public readonly record struct AdapterInfo(string Id, string Name);