using SKNY.PlutoControl.Models;

namespace SKNY.PlutoControl.Services;

public static class SignalModel
{
    public const int TracePoints = 384;

    public static float[] CreateFrame(RxConfiguration configuration, int tick)
    {
        var frame = new float[TracePoints];
        for (var index = 0; index < frame.Length; index++)
            frame[index] = SignalValue(index, tick, configuration);
        return frame;
    }

    public static float SignalValue(int index, int tick, RxConfiguration configuration)
    {
        var x = (double)index / (TracePoints - 1);
        var seed = configuration.FrequencyMHz / 97;
        ReadOnlySpan<double> centers = [0.18 + seed % 0.05, 0.48 + seed % 0.025, 0.77 - seed % 0.04];
        ReadOnlySpan<double> widths = [0.006, 0.018, 0.009];
        ReadOnlySpan<double> strengths = [50, 34, 43];
        var value = -101 + configuration.GainDb * 0.085;
        value += Math.Sin(index * 1.73 + tick * 0.31) * 1.6 + Math.Sin(index * 0.19 + tick * 0.12) * 1.1;
        for (var peak = 0; peak < centers.Length; peak++)
        {
            var drift = Math.Sin(tick * 0.035 + peak * 2.1) * 0.004;
            var distance = x - centers[peak] - drift;
            var strength = strengths[peak] + Math.Sin(tick * 0.11 + peak) * 3;
            value += strength * Math.Exp(-(distance * distance) / (2 * widths[peak] * widths[peak]));
            value += 5 * Math.Exp(-(distance * distance) / (2 * 0.06 * 0.06));
        }
        return (float)Math.Max(-110, Math.Min(-20, value));
    }
}
