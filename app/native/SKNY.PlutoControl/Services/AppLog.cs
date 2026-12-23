using System.Runtime.InteropServices;

namespace SKNY.PlutoControl.Services;

public static class AppLog
{
    private static readonly object Sync = new();
    private static string _path = Path.Combine(Path.GetTempPath(), "SKNY-Pluto-Control-startup.log");

    public static void Initialize(AppPaths paths)
    {
        Directory.CreateDirectory(paths.LogDirectory);
        _path = paths.LogFile;
        Write("INFO", $"SKNY Pluto Control {Models.ApplicationIdentity.Version} / {Models.ApplicationIdentity.Build} started");
    }

    public static void Info(string message) => Write("INFO", message);
    public static void Error(string message, Exception? exception = null) => Write("ERROR", exception is null ? message : $"{message}: {exception}");

    private static void Write(string level, string message)
    {
        lock (Sync)
        {
            try { File.AppendAllText(_path, $"{DateTimeOffset.Now:O} [{level}] {message}{Environment.NewLine}"); }
            catch { /* Logging must never terminate the console. */ }
        }
    }
}

public static class WindowsIdentity
{
    [DllImport("shell32.dll", SetLastError = true)]
    private static extern int SetCurrentProcessExplicitAppUserModelID(string appId);

    public static void Apply() => SetCurrentProcessExplicitAppUserModelID(Models.ApplicationIdentity.AppUserModelId);
}
