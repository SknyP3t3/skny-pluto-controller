using System.Diagnostics;

namespace SKNY.PlutoControl.Services;

public sealed class ProcessSupervisor : IDisposable
{
    private readonly object _sync = new();
    private readonly List<Process> _processes = [];
    private bool _disposed;

    public Process StartSupervised(string executable, string arguments = "", string? workingDirectory = null)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = executable,
                Arguments = arguments,
                WorkingDirectory = workingDirectory ?? string.Empty,
                UseShellExecute = false,
                CreateNoWindow = false,
            },
            EnableRaisingEvents = true,
        };
        if (!process.Start()) throw new InvalidOperationException("The external process did not start.");
        lock (_sync) _processes.Add(process);
        process.Exited += (_, _) => { lock (_sync) _processes.Remove(process); process.Dispose(); };
        return process;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Process[] processes;
        lock (_sync) processes = _processes.ToArray();
        foreach (var process in processes)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.CloseMainWindow();
                    if (!process.WaitForExit(700)) process.Kill(true);
                }
            }
            catch (Exception exception) { AppLog.Error("External process cleanup failed", exception); }
            finally { process.Dispose(); }
        }
        lock (_sync) _processes.Clear();
    }
}
