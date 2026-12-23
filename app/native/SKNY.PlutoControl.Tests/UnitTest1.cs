using SKNY.PlutoControl.Models;
using SKNY.PlutoControl.Services;

namespace SKNY.PlutoControl.Tests;

public class UnitTest1
{
    [Fact]
    public void DefaultReceiverMatchesValidatedExternalProfile()
    {
        var configuration = RxConfiguration.Default();
        Assert.Equal(2437, configuration.FrequencyMHz);
        Assert.Equal(4, configuration.SampleRateMSs);
        Assert.Equal(4, configuration.BandwidthMHz);
        Assert.Equal(40, configuration.GainDb);
        Assert.True(ConfigurationValidator.TryValidate(configuration, out _));
    }

    [Theory]
    [InlineData(69.999, 4, 4, 40)]
    [InlineData(6000.001, 4, 4, 40)]
    [InlineData(2437, 4, 8, 40)]
    [InlineData(2437, 4, 4, 72)]
    [InlineData(2437, 0, 0.2, 40)]
    public void InvalidReceiverValuesAreRejected(double frequency, double sampleRate, double bandwidth, double gain)
    {
        var configuration = new RxConfiguration { FrequencyMHz = frequency, SampleRateMSs = sampleRate, BandwidthMHz = bandwidth, GainDb = gain };
        Assert.False(ConfigurationValidator.TryValidate(configuration, out var error));
        Assert.NotEmpty(error);
    }

    [Fact]
    public void CatalogRetainsMissionDependenciesAndReceiverDefault()
    {
        Assert.Equal(10, PresetCatalog.BuiltIn.Count);
        Assert.Equal("MAP", PresetCatalog.DefaultPreset.Category);
        Assert.Contains("not implemented", PresetCatalog.DefaultPreset.Decoder, StringComparison.OrdinalIgnoreCase);
        Assert.All(PresetCatalog.BuiltIn, preset => Assert.False(string.IsNullOrWhiteSpace(preset.Compatibility)));
        Assert.All(PresetCatalog.BuiltIn, preset => Assert.False(string.IsNullOrWhiteSpace(preset.Decoder)));
    }

    [Fact]
    public void SimulationProducesBoundedFiniteFrames()
    {
        var first = SignalModel.CreateFrame(RxConfiguration.Default(), 0);
        var later = SignalModel.CreateFrame(RxConfiguration.Default(), 8);
        Assert.Equal(SignalModel.TracePoints, first.Length);
        Assert.All(first, value => { Assert.True(float.IsFinite(value)); Assert.InRange(value, -110, -20); });
        Assert.NotEqual(first, later);
    }
}
