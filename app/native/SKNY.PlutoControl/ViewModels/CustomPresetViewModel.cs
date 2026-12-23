using System.Globalization;
using System.Windows.Input;
using SKNY.PlutoControl.Models;
using SKNY.PlutoControl.Services;

namespace SKNY.PlutoControl.ViewModels;

public sealed class CustomPresetViewModel : ViewModelBase
{
    private readonly RxConfiguration _initial;
    private string _name = string.Empty;
    private string _purpose = string.Empty;
    private string _frequency;
    private string _bandwidth;
    private string _gain;
    private double _sampleRate;
    private string _error = string.Empty;

    public CustomPresetViewModel(RxConfiguration configuration)
    {
        _initial = configuration.Clone();
        _frequency = MainViewModel.FormatFrequency(configuration.FrequencyMHz);
        _bandwidth = MainViewModel.FormatFrequency(configuration.BandwidthMHz);
        _gain = MainViewModel.FormatFrequency(configuration.GainDb);
        _sampleRate = configuration.SampleRateMSs;
        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(this, false));
    }

    public event EventHandler<bool>? CloseRequested;
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public IReadOnlyList<double> SampleRates => RxConfiguration.SampleRates;
    public string Name { get => _name; set => Set(ref _name, value); }
    public string Purpose { get => _purpose; set => Set(ref _purpose, value); }
    public string Frequency { get => _frequency; set => Set(ref _frequency, value); }
    public string Bandwidth { get => _bandwidth; set => Set(ref _bandwidth, value); }
    public string Gain { get => _gain; set => Set(ref _gain, value); }
    public double SampleRate { get => _sampleRate; set => Set(ref _sampleRate, value); }
    public string Error { get => _error; private set => Set(ref _error, value); }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Purpose)) { Error = "Enter a preset name and purpose."; return; }
        if (!TryParse(Frequency, out var frequency) || !TryParse(Bandwidth, out var bandwidth) || !TryParse(Gain, out var gain))
        { Error = "Enter valid numeric tuning values."; return; }
        var configuration = new RxConfiguration { FrequencyMHz = frequency, SampleRateMSs = SampleRate, BandwidthMHz = bandwidth, GainDb = gain };
        if (!ConfigurationValidator.TryValidate(configuration, out var error)) { Error = error; return; }
        if (Saved?.Invoke(configuration) == false) { Error = "The preset could not be saved."; return; }
        Error = string.Empty;
        CloseRequested?.Invoke(this, true);
    }

    public Func<RxConfiguration, bool>? Saved { get; set; }
    private static bool TryParse(string value, out double result) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out result) || double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
}
