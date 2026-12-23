using SKNY.PlutoControl.Models;

namespace SKNY.PlutoControl.Services;

public static class PresetCatalog
{
    public static IReadOnlyList<Preset> BuiltIn { get; } =
    [
        new() { Id="fm-broadcast", Name="FM Broadcast", Category="OBSERVE", Code="OBS-01", Purpose="Tune a local FM broadcast carrier for external demodulation.", Frequency=98.9, SampleRate=2.4, Bandwidth=2, Gain=40, Direction="RX", Compatibility="AD9361-compatible profile; above 70 MHz RX minimum.", Decoder="External FM demodulator, such as SDRangel. Not included." },
        new() { Id="airband-am", Name="Airband AM", Category="OBSERVE", Code="OBS-02", Purpose="Monitor aeronautical AM activity with an external AM decoder.", Frequency=123.45, SampleRate=2.4, Bandwidth=2, Gain=45, Direction="RX", Compatibility="AD9361-compatible RX; antenna and local reception determine results.", Decoder="External AM demodulator. No audio decoding in this build." },
        new() { Id="noaa-apt", Name="NOAA Weather Satellite", Category="OBSERVE", Code="OBS-03", Purpose="Configure a weather-satellite APT downlink monitoring starting point.", Frequency=137.62, SampleRate=2.4, Bandwidth=2, Gain=42, Direction="RX", Compatibility="Requires a suitable antenna, pass prediction, and receiver setup.", Decoder="SatDump or noaa-apt externally. Satellite decoding is not built in." },
        new() { Id="ism-monitor", Name="ISM General Monitor", Category="OBSERVE", Code="OBS-04", Purpose="General-purpose monitoring around the 433 MHz ISM region.", Frequency=433.92, SampleRate=4, Bandwidth=4, Gain=40, Direction="RX", Compatibility="Matches the validated network RX profile at 4 MS/s.", Decoder="External protocol-specific analysis. No protocol is inferred." },
        new() { Id="ads-b", Name="ADS-B 1090ES", Category="IDENTIFY", Code="ID-01", Purpose="Tune the 1090 MHz ADS-B band for an external decoder.", Frequency=1090, SampleRate=6, Bandwidth=4, Gain=40, Direction="RX", Compatibility="RX tuning preset only; suitable antenna and decoder required.", Decoder="dump1090 or readsb externally. Aircraft decoding is not implemented." },
        new() { Id="signal-fingerprint", Name="Signal Fingerprinting", Category="IDENTIFY", Code="ID-02", Purpose="Inspect occupancy and spectral shape in the 915 MHz ISM region.", Frequency=915, SampleRate=4, Bandwidth=4, Gain=38, Direction="RX", Compatibility="Visual inspection workflow; no automatic classification claim.", Decoder="Inspectrum or another external signal-analysis tool." },
        new() { Id="ism-2400-survey", Name="2.4 GHz Spectrum Survey", Category="MAP", Code="MAP-01", Purpose="Center a configurable survey on the 2.4 GHz ISM band.", Frequency=2437, SampleRate=4, Bandwidth=4, Gain=40, Direction="RX", Compatibility="Default validated receiver configuration; display is simulated here.", Decoder="None for visualization. Exporting calibrated survey data is not implemented." },
        new() { Id="uhf-survey", Name="UHF Occupancy Sweep", Category="MAP", Code="MAP-02", Purpose="Establish a starting point for an externally driven UHF sweep.", Frequency=433.92, SampleRate=4, Bandwidth=4, Gain=40, Direction="RX", Compatibility="Simulated tuning profile; no automated hardware sweep is claimed.", Decoder="External sweep controller for hardware acquisition." },
        new() { Id="wideband-rx", Name="Wideband RX Acquisition", Category="EXPERIMENT", Code="EXP-01", Purpose="Explore a wideband simulated RX configuration and display behavior.", Frequency=2437, SampleRate=20, Bandwidth=16, Gain=32, Direction="RX", Compatibility="Finite 20 MS/s hardware RX was validated externally; this app simulates it.", Decoder="External IQ capture and analysis tools. No IQ recorder is included." },
        new() { Id="terminated-tx", Name="Terminated TX Experiment", Category="TRANSMIT", Code="TX-01", Purpose="Demonstrate safeguarded simulated TX state and emergency-stop behavior.", Frequency=433.92, SampleRate=4, Bandwidth=4, Gain=40, Direction="TX", Compatibility="Simulation only. Hardware TX requires a separately integrated control layer.", Decoder="50 ohm load and calibrated measurement equipment for any external hardware test." },
    ];

    public static Preset DefaultPreset => BuiltIn.Single(preset => preset.Id == "ism-2400-survey");

    public static IReadOnlyDictionary<string, string> CategoryDescriptions { get; } = new Dictionary<string, string>
    {
        ["OBSERVE"] = "Broadcast, airband, weather-satellite, and general monitoring.",
        ["IDENTIFY"] = "Supported identification workflows with explicitly external decoders.",
        ["MAP"] = "Spectrum survey starting points and configurable frequency sweeps.",
        ["EXPERIMENT"] = "Custom simulated RX acquisition and user-defined configurations.",
        ["TRANSMIT"] = "Safeguarded simulated transmit profiles. No hardware TX is performed.",
    };
}
