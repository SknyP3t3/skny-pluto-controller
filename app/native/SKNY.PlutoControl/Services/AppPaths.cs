namespace SKNY.PlutoControl.Services;

public sealed class AppPaths
{
    public AppPaths()
    {
        var roaming = Environment.GetEnvironmentVariable("APPDATA");
        var local = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        ConfigurationDirectory = Path.Combine(string.IsNullOrWhiteSpace(roaming) ? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) : roaming, "SKNY Labs", "SKNY Pluto Control");
        LogDirectory = Path.Combine(string.IsNullOrWhiteSpace(local) ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) : local, "SKNY Labs", "SKNY Pluto Control");
        DefaultRecordingDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SKNY Pluto Control", "Recordings");
    }

    public AppPaths(string configurationDirectory, string logDirectory, string recordingDirectory)
    {
        ConfigurationDirectory = configurationDirectory;
        LogDirectory = logDirectory;
        DefaultRecordingDirectory = recordingDirectory;
    }

    public string ConfigurationDirectory { get; }
    public string LogDirectory { get; }
    public string DefaultRecordingDirectory { get; }
    public string ConfigurationFile => Path.Combine(ConfigurationDirectory, "configuration.json");
    public string PresetsFile => Path.Combine(ConfigurationDirectory, "custom-presets.json");
    public string LogFile => Path.Combine(LogDirectory, "skny-pluto-control.log");
}
