using System.Diagnostics;
using System.Runtime.InteropServices;
using SKNY.PlutoControl.Models;
using AppIdentity = SKNY.PlutoControl.Models.ApplicationIdentity;

namespace SKNY.PlutoControl.Services;

public static class DiagnosticsService
{
    public static string CreateJson(AppConfiguration configuration, MainViewModelState state, IEnumerable<ConsoleEvent> events, string notes, bool includeProfile, double dpiScale)
    {
        var payload = new Dictionary<string, object?>
        {
            ["diagnosticSchema"] = "skny.pluto-control.diagnostics.v1",
            ["application"] = new { name = AppIdentity.Product, publisher = AppIdentity.Publisher, version = AppIdentity.Version, build = AppIdentity.Build },
            ["generatedAt"] = DateTimeOffset.Now.ToString("O"),
            ["runtime"] = new { kind = ".NET 8 WPF native Windows", framework = RuntimeInformation.FrameworkDescription, os = RuntimeInformation.OSDescription, processArchitecture = RuntimeInformation.ProcessArchitecture.ToString(), hardwareAccess = "not implemented", spectrumSource = "simulated", dpiScale, monitorCount = NativeMonitorInfo.Count },
            ["configuration"] = configuration.Receiver,
            ["state"] = state,
            ["reproductionNotes"] = string.IsNullOrWhiteSpace(notes) ? null : notes,
            ["recentEvents"] = events.TakeLast(30).ToArray(),
        };
        if (includeProfile)
        {
            payload["lastValidatedExternalProfile"] = new { model = HardwareProfile.Model, physicalDevice = HardwareProfile.PhysicalDevice, firmware = HardwareProfile.Firmware, libiio = HardwareProfile.LibIio, backend = HardwareProfile.Backend, sdrangel = HardwareProfile.SdrAngel, uri = HardwareProfile.Uri, mode = HardwareProfile.Mode, validatedOn = HardwareProfile.ValidatedOn };
        }
        return System.Text.Json.JsonSerializer.Serialize(payload, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }
}

public sealed record MainViewModelState(bool SimulatedRxRunning, string SelectedPresetId, bool TxCategoryEnabled, bool SimulatedTxArmed, bool SimulatedTxActive, int CustomPresetCount);

internal static class NativeMonitorInfo
{
    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int index);

    public static int Count => GetSystemMetrics(80);
}
