namespace SKNY.PlutoControl.Models;

public sealed class AppConfiguration
{
    public int SchemaVersion { get; set; } = 1;
    public RxConfiguration Receiver { get; set; } = RxConfiguration.Default();
    public WindowConfiguration Window { get; set; } = new();
    public bool TxSupportEnabled { get; set; }
    public string RecordingDirectory { get; set; } = string.Empty;
}

public sealed class WindowConfiguration
{
    public double? Left { get; set; }
    public double? Top { get; set; }
    public double Width { get; set; } = 1440;
    public double Height { get; set; } = 900;
    public bool Maximized { get; set; }
}

public sealed class ConsoleEvent
{
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.Now;
    public string Message { get; set; } = string.Empty;
}
