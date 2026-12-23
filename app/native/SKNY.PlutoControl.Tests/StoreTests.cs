using System.Text.Json;
using SKNY.PlutoControl.Models;
using SKNY.PlutoControl.Services;

namespace SKNY.PlutoControl.Tests;

public sealed class StoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "SKNY-Tests-" + Guid.NewGuid().ToString("N"));
    private readonly AppPaths _paths;

    public StoreTests()
    {
        _paths = new AppPaths(Path.Combine(_root, "config"), Path.Combine(_root, "logs"), Path.Combine(_root, "recordings"));
        Directory.CreateDirectory(_paths.ConfigurationDirectory);
    }

    [Fact]
    public async Task ConfigurationRoundTripsAtomically()
    {
        var store = new ConfigurationStore(_paths);
        var expected = new AppConfiguration { Receiver = new RxConfiguration { FrequencyMHz = 1090, SampleRateMSs = 6, BandwidthMHz = 4, GainDb = 38 }, TxSupportEnabled = true, RecordingDirectory = _paths.DefaultRecordingDirectory };
        await store.SaveAsync(expected);
        var actual = store.Load();
        Assert.False(actual.HasWarning);
        Assert.Equal(1090, actual.Value.Receiver.FrequencyMHz);
        Assert.True(actual.Value.TxSupportEnabled);
        Assert.False(File.Exists(_paths.ConfigurationFile + ".tmp"));
    }

    [Fact]
    public void CorruptedConfigurationIsPreservedWithWarning()
    {
        File.WriteAllText(_paths.ConfigurationFile, "{ definitely-not-json");
        var result = new ConfigurationStore(_paths).Load();
        Assert.True(result.HasWarning);
        Assert.Contains("preserved", result.Warning, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(2437, result.Value.Receiver.FrequencyMHz);
        Assert.Single(Directory.GetFiles(_paths.ConfigurationDirectory, "configuration.json.corrupted-*"));
    }

    [Fact]
    public async Task CustomPresetRoundTripsWithoutChangingBuiltIns()
    {
        var store = new PresetStore(_paths);
        var preset = Preset.FromConfiguration("Local beacon", "Observe a test beacon", RxConfiguration.Default(), 1);
        await store.SaveAsync([preset]);
        var result = store.Load();
        var loaded = Assert.Single(result.Value);
        Assert.Equal("Local beacon", loaded.Name);
        Assert.True(loaded.Custom);
        Assert.Equal(10, PresetCatalog.BuiltIn.Count);
    }

    [Fact]
    public void DiagnosticsExcludePersonalNamesAndPaths()
    {
        var json = DiagnosticsService.CreateJson(new AppConfiguration { Receiver = RxConfiguration.Default() }, new MainViewModelState(true, "ism-2400-survey", false, false, false, 0), [new ConsoleEvent { Message = "test event" }], "reproduction note", true, 1.25);
        using var document = JsonDocument.Parse(json);
        Assert.Equal("skny.pluto-control.diagnostics.v1", document.RootElement.GetProperty("diagnosticSchema").GetString());
        Assert.Equal("simulated", document.RootElement.GetProperty("runtime").GetProperty("spectrumSource").GetString());
        Assert.DoesNotContain(Environment.UserName, json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(_root, json, StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
