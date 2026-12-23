namespace SKNY.PlutoControl.Models;

public sealed class Preset
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "EXPERIMENT";
    public string Purpose { get; set; } = string.Empty;
    public double Frequency { get; set; }
    public double SampleRate { get; set; }
    public double Bandwidth { get; set; }
    public double Gain { get; set; }
    public string Direction { get; set; } = "RX";
    public string Compatibility { get; set; } = string.Empty;
    public string Decoder { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool Custom { get; set; }

    public RxConfiguration ToConfiguration() => new()
    {
        FrequencyMHz = Frequency,
        SampleRateMSs = SampleRate,
        BandwidthMHz = Bandwidth,
        GainDb = Gain,
    };

    public static Preset FromConfiguration(string name, string purpose, RxConfiguration configuration, int number) => new()
    {
        Id = $"custom-{Guid.NewGuid():N}",
        Name = name.Trim(),
        Purpose = purpose.Trim(),
        Category = "EXPERIMENT",
        Code = $"EXP-C{number:00}",
        Frequency = configuration.FrequencyMHz,
        SampleRate = configuration.SampleRateMSs,
        Bandwidth = configuration.BandwidthMHz,
        Gain = configuration.GainDb,
        Direction = "RX",
        Compatibility = "User-defined local simulation preset; hardware limits require separate verification.",
        Decoder = "User-selected external acquisition or analysis tool. Not included.",
        Custom = true,
    };
}
