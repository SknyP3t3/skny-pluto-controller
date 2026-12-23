namespace SKNY.PlutoControl.Models;

public sealed class RxConfiguration
{
    public double FrequencyMHz { get; set; } = 2437;
    public double SampleRateMSs { get; set; } = 4;
    public double BandwidthMHz { get; set; } = 4;
    public double GainDb { get; set; } = 40;

    public RxConfiguration Clone() => (RxConfiguration)MemberwiseClone();

    public static RxConfiguration Default() => new();

    public static IReadOnlyList<double> SampleRates { get; } =
        [2.4, 4, 6, 8, 16, 20, 30.72, 40, 56, 61.44];

    public static IReadOnlyList<double> Bandwidths { get; } =
        [0.2, 1, 2, 4, 8, 16, 40, 56];
}
