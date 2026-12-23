using SKNY.PlutoControl.Models;

namespace SKNY.PlutoControl.Services;

public static class ConfigurationValidator
{
    public static bool TryValidate(RxConfiguration? configuration, out string error)
    {
        error = string.Empty;
        if (configuration is null)
        {
            error = "Receiver configuration is missing.";
            return false;
        }

        if (!double.IsFinite(configuration.FrequencyMHz) || configuration.FrequencyMHz is < 70 or > 6000)
            error = "Enter 70–6000 MHz.";
        else if (!double.IsFinite(configuration.SampleRateMSs) || configuration.SampleRateMSs <= 0 || configuration.SampleRateMSs > 61.44)
            error = "Sample rate must be greater than 0 and no more than 61.44 MS/s.";
        else if (!double.IsFinite(configuration.BandwidthMHz) || configuration.BandwidthMHz < 0.2)
            error = "RF bandwidth must be at least 0.2 MHz.";
        else if (configuration.BandwidthMHz > configuration.SampleRateMSs)
            error = "RF bandwidth cannot exceed the simulated sample rate.";
        else if (!double.IsFinite(configuration.GainDb) || configuration.GainDb is < -3 or > 71)
            error = "Manual gain must be between -3 and 71 dB.";

        return error.Length == 0;
    }

    public static AppConfiguration Sanitize(AppConfiguration? configuration)
    {
        var result = configuration ?? new AppConfiguration();
        result.Receiver ??= RxConfiguration.Default();
        result.Window ??= new WindowConfiguration();
        if (!TryValidate(result.Receiver, out _)) result.Receiver = RxConfiguration.Default();
        if (!double.IsFinite(result.Window.Width) || result.Window.Width < 1060 || result.Window.Width > 10000) result.Window.Width = 1440;
        if (!double.IsFinite(result.Window.Height) || result.Window.Height < 700 || result.Window.Height > 10000) result.Window.Height = 900;
        result.SchemaVersion = 1;
        return result;
    }
}
