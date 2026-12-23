using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using SKNY.PlutoControl.Models;
using SKNY.PlutoControl.Services;

namespace SKNY.PlutoControl.ViewModels;

public sealed class CategoryItem(string name, int count, bool visible = true, bool selected = false) : ViewModelBase
{
    private bool _isSelected = selected;
    public string Name { get; } = name;
    public int Count { get; } = count;
    public bool Visible { get; } = visible;
    public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value); }
}

public sealed class MainViewModel : ViewModelBase, IDisposable
{
    private readonly AppPaths _paths;
    private readonly ConfigurationStore _configurationStore;
    private readonly PresetStore _presetStore;
    private readonly ProcessSupervisor _processes = new();
    private readonly DispatcherTimer _simulationTimer;
    private AppConfiguration _document;
    private RxConfiguration _configuration;
    private Preset _selectedPreset;
    private string _currentView = "Console";
    private string _frequencyDraft;
    private string _frequencyError = string.Empty;
    private string _selectedCategory = "OBSERVE";
    private string _searchQuery = string.Empty;
    private bool _running = true;
    private bool _txSupport;
    private bool _txArmed;
    private bool _txActive;
    private string _toastMessage = string.Empty;
    private string _diagnosticsNotes = string.Empty;
    private bool _includeProfile = true;
    private double _dpiScale = 1;
    private int _tick;
    private int _saveVersion;
    private bool _disposed;

    public MainViewModel(AppPaths? paths = null)
    {
        _paths = paths ?? new AppPaths();
        _configurationStore = new ConfigurationStore(_paths);
        _presetStore = new PresetStore(_paths);
        var configurationResult = _configurationStore.Load();
        _document = configurationResult.Value;
        _configuration = _document.Receiver.Clone();
        _selectedPreset = PresetCatalog.DefaultPreset;
        _frequencyDraft = FormatFrequency(_configuration.FrequencyMHz);
        _txSupport = _document.TxSupportEnabled;

        var presetsResult = _presetStore.Load();
        foreach (var preset in presetsResult.Value) CustomPresets.Add(preset);
        foreach (var warning in new[] { configurationResult.Warning, presetsResult.Warning }.Where(warning => warning.Length > 0))
        {
            StartupWarnings.Add(warning);
            Record(warning);
        }

        QuickPresets = PresetCatalog.BuiltIn.Where(preset => new[] { "ism-2400-survey", "ads-b", "noaa-apt", "wideband-rx" }.Contains(preset.Id)).ToArray();
        RebuildCategories();
        RefreshPresets();

        NavigateCommand = new RelayCommand(parameter => CurrentView = parameter?.ToString() ?? "Console");
        SelectCategoryCommand = new RelayCommand(parameter => SelectedCategory = parameter?.ToString() ?? "OBSERVE");
        ApplyPresetCommand = new RelayCommand(parameter => { if (parameter is Preset preset) ApplyPreset(preset); });
        DeletePresetCommand = new RelayCommand(parameter => { if (parameter is Preset preset) DeletePreset(preset); });
        ApplyFrequencyCommand = new RelayCommand(ApplyFrequency);
        ResetCommand = new RelayCommand(Reset);
        ToggleRunningCommand = new RelayCommand(ToggleRunning);
        OpenSafeguardsCommand = new RelayCommand(() => SafeguardsRequested?.Invoke(this, EventArgs.Empty));
        NewPresetCommand = new RelayCommand(() => CustomPresetRequested?.Invoke(this, EventArgs.Empty));
        EmergencyStopCommand = new RelayCommand(EmergencyStop);
        ToggleTxActiveCommand = new RelayCommand(ToggleTxActive, () => TxArmed && SelectedPreset.Direction == "TX");
        CopyDiagnosticsCommand = new RelayCommand(CopyDiagnostics);
        ExportDiagnosticsCommand = new RelayCommand(ExportDiagnostics);
        ClearSearchCommand = new RelayCommand(() => SearchQuery = string.Empty);
        OpenNoticesCommand = new RelayCommand(OpenNotices);

        _simulationTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1000d / 24) };
        _simulationTimer.Tick += SimulationTick;
        _simulationTimer.Start();
        PublishFrame();
        Record("SKNY simulated receiver workspace initialized; hardware I/O not connected");
    }

    public ObservableCollection<Preset> CustomPresets { get; } = [];
    public ObservableCollection<Preset> FilteredPresets { get; } = [];
    public ObservableCollection<ConsoleEvent> Events { get; } = [];
    public ObservableCollection<CategoryItem> Categories { get; } = [];
    public ObservableCollection<string> StartupWarnings { get; } = [];
    public IReadOnlyList<Preset> QuickPresets { get; }
    public IReadOnlyList<double> SampleRates => RxConfiguration.SampleRates;
    public IEnumerable<double> AvailableBandwidths => RxConfiguration.Bandwidths.Where(value => value <= SampleRate);
    public AppConfiguration Document => _document;
    public ProcessSupervisor Processes => _processes;

    public RelayCommand NavigateCommand { get; }
    public RelayCommand SelectCategoryCommand { get; }
    public RelayCommand ApplyPresetCommand { get; }
    public RelayCommand DeletePresetCommand { get; }
    public RelayCommand ApplyFrequencyCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand ToggleRunningCommand { get; }
    public RelayCommand OpenSafeguardsCommand { get; }
    public RelayCommand NewPresetCommand { get; }
    public RelayCommand EmergencyStopCommand { get; }
    public RelayCommand ToggleTxActiveCommand { get; }
    public RelayCommand CopyDiagnosticsCommand { get; }
    public RelayCommand ExportDiagnosticsCommand { get; }
    public RelayCommand ClearSearchCommand { get; }
    public RelayCommand OpenNoticesCommand { get; }

    public event EventHandler<float[]>? FrameAvailable;
    public event EventHandler? SafeguardsRequested;
    public event EventHandler? CustomPresetRequested;
    public Func<Preset, bool>? PresetDeletionConfirmation { get; set; }
    public Func<bool>? TxActivationConfirmation { get; set; }
    public Func<string, string?>? DiagnosticsPathRequested { get; set; }

    public string CurrentView { get => _currentView; set { if (Set(ref _currentView, value)) Record($"Opened {value} view", false); } }
    public RxConfiguration Configuration { get => _configuration; private set { if (Set(ref _configuration, value)) { NotifyState(); PublishFrame(); } } }
    public Preset SelectedPreset { get => _selectedPreset; private set { if (Set(ref _selectedPreset, value)) { Notify(nameof(SelectedPresetName)); Notify(nameof(ShowTxActivate)); ToggleTxActiveCommand.RaiseCanExecuteChanged(); } } }
    public string SelectedPresetName => SelectedPreset.Name;
    public string FrequencyDraft { get => _frequencyDraft; set => Set(ref _frequencyDraft, value); }
    public string FrequencyError { get => _frequencyError; private set => Set(ref _frequencyError, value); }
    public double Frequency => Configuration.FrequencyMHz;
    public double SampleRate
    {
        get => Configuration.SampleRateMSs;
        set
        {
            var next = Configuration.Clone();
            next.SampleRateMSs = value;
            if (next.BandwidthMHz > value)
                next.BandwidthMHz = RxConfiguration.Bandwidths.Where(rate => rate <= value).DefaultIfEmpty(0.2).Max();
            Configuration = next;
            Notify(nameof(AvailableBandwidths));
            Notify(nameof(Bandwidth));
            Record($"Simulated sample rate set to {value} MS/s");
        }
    }
    public double Bandwidth
    {
        get => Configuration.BandwidthMHz;
        set { var next = Configuration.Clone(); next.BandwidthMHz = value; Configuration = next; Record($"Simulated RF bandwidth set to {value} MHz"); }
    }
    public double Gain
    {
        get => Configuration.GainDb;
        set { var next = Configuration.Clone(); next.GainDb = value; Configuration = next; }
    }

    public bool Running
    {
        get => _running;
        private set { if (Set(ref _running, value)) { NotifyState(); if (value) PublishFrame(); } }
    }
    public bool TxSupport
    {
        get => _txSupport;
        set
        {
            if (!Set(ref _txSupport, value)) return;
            if (!value)
            {
                TxArmed = false;
                TxActive = false;
                if (SelectedPreset.Direction == "TX")
                {
                    SelectedPreset = PresetCatalog.DefaultPreset;
                    Configuration = PresetCatalog.DefaultPreset.ToConfiguration();
                    FrequencyDraft = FormatFrequency(Frequency);
                }
            }
            RebuildCategories();
            Record($"Simulated TX support category {(value ? "enabled" : "disabled")}");
        }
    }
    public bool TxArmed
    {
        get => _txArmed;
        set
        {
            if (value && !TxSupport) return;
            if (!Set(ref _txArmed, value)) return;
            if (!value) TxActive = false;
            RebuildCategories();
            NotifyState();
            ToggleTxActiveCommand.RaiseCanExecuteChanged();
            Record($"Simulated TX {(value ? "armed" : "disarmed")}");
        }
    }
    public bool TxActive
    {
        get => _txActive;
        private set { if (Set(ref _txActive, value)) { NotifyState(); Notify(nameof(EmergencyStopVisible)); } }
    }
    public bool EmergencyStopVisible => TxActive;
    public bool ShowTxActivate => SelectedPreset.Direction == "TX" && TxArmed;
    public string RunButtonText => Running ? "Pause simulated RX" : "Start simulated RX";
    public string HeaderState => TxActive ? "SIM TX ACTIVE / NO RF" : Running ? "SIM RX ACTIVE" : "SIMULATION PAUSED";
    public string HeaderSubstate => TxActive ? "Emergency stop available" : "Hardware I/O not connected";
    public string RxActivity => Running ? "ACTIVE / DEMO DATA" : "PAUSED / DEMO DATA";
    public string TxButtonText => TxActive ? "Stop simulated TX" : "Activate simulated TX";
    public string CategoryDescription => PresetCatalog.CategoryDescriptions[SelectedCategory];
    public bool HasFilteredPresets => FilteredPresets.Count > 0;
    public string ToastMessage { get => _toastMessage; private set => Set(ref _toastMessage, value); }
    public string DiagnosticsNotes { get => _diagnosticsNotes; set => Set(ref _diagnosticsNotes, value); }
    public bool IncludeProfile { get => _includeProfile; set => Set(ref _includeProfile, value); }
    public double DpiScale { get => _dpiScale; set => Set(ref _dpiScale, value); }
    public string SearchQuery { get => _searchQuery; set { if (Set(ref _searchQuery, value)) RefreshPresets(); } }
    public string SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (value == "TRANSMIT" && !(TxSupport && TxArmed)) value = "OBSERVE";
            if (Set(ref _selectedCategory, value))
            {
                foreach (var category in Categories) category.IsSelected = category.Name == value;
                RefreshPresets();
                Notify(nameof(CategoryDescription));
            }
        }
    }

    public static string FormatFrequency(double value) => value.ToString("0.######", CultureInfo.InvariantCulture);

    private void ApplyFrequency()
    {
        var style = NumberStyles.Float | NumberStyles.AllowThousands;
        if (!double.TryParse(FrequencyDraft, style, CultureInfo.CurrentCulture, out var frequency) &&
            !double.TryParse(FrequencyDraft, style, CultureInfo.InvariantCulture, out frequency))
        {
            FrequencyError = "Enter 70–6000 MHz.";
            return;
        }
        var next = Configuration.Clone();
        next.FrequencyMHz = frequency;
        if (!ConfigurationValidator.TryValidate(next, out var error)) { FrequencyError = error; return; }
        FrequencyError = string.Empty;
        Configuration = next;
        FrequencyDraft = FormatFrequency(frequency);
        Notify(nameof(Frequency));
        Record($"Simulated center frequency set to {frequency:F6} MHz");
    }

    private void ApplyPreset(Preset preset)
    {
        if (preset.Direction == "TX" && !(TxSupport && TxArmed)) { Toast("Enable and arm simulated TX in Safeguards first"); return; }
        if (preset.Direction == "RX") TxActive = false;
        SelectedPreset = preset;
        Configuration = preset.ToConfiguration();
        FrequencyDraft = FormatFrequency(preset.Frequency);
        FrequencyError = string.Empty;
        Notify(nameof(Frequency));
        Notify(nameof(AvailableBandwidths));
        Notify(nameof(SampleRate));
        Notify(nameof(Bandwidth));
        Notify(nameof(Gain));
        Record($"{preset.Code} {preset.Name} loaded into simulated {preset.Direction} console");
        Toast($"{preset.Name} loaded / {FormatFrequency(preset.Frequency)} MHz / {preset.Direction}");
        CurrentView = "Console";
    }

    private void Reset()
    {
        Configuration = RxConfiguration.Default();
        SelectedPreset = PresetCatalog.DefaultPreset;
        FrequencyDraft = FormatFrequency(Frequency);
        FrequencyError = string.Empty;
        Notify(nameof(Frequency)); Notify(nameof(SampleRate)); Notify(nameof(Bandwidth)); Notify(nameof(Gain)); Notify(nameof(AvailableBandwidths));
        Record("Default simulated receiver configuration restored");
    }

    private void ToggleRunning()
    {
        Running = !Running;
        Record(Running ? "Simulated RX display started" : "Simulated RX display paused");
    }

    private void ToggleTxActive()
    {
        if (!TxArmed || SelectedPreset.Direction != "TX") return;
        if (!TxActive && TxActivationConfirmation?.Invoke() == false) return;
        TxActive = !TxActive;
        Record(TxActive ? "Simulated TX activated; no RF output" : "Simulated TX stopped");
    }

    private void EmergencyStop()
    {
        TxActive = false;
        TxArmed = false;
        Running = false;
        Record("Emergency stop activated: simulated TX and RX stopped; TX disarmed");
        Toast("EMERGENCY STOP / simulated activity halted");
    }

    public bool SaveCustomPreset(string name, string purpose, RxConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(purpose)) return false;
        if (!ConfigurationValidator.TryValidate(configuration, out _)) return false;
        var preset = Preset.FromConfiguration(name, purpose, configuration, CustomPresets.Count + 1);
        CustomPresets.Add(preset);
        RebuildCategories();
        RefreshPresets();
        Record($"Local experimental preset {preset.Name} saved");
        Toast("Experimental preset saved in your local profile");
        QueuePresetSave();
        return true;
    }

    private void DeletePreset(Preset preset)
    {
        if (!preset.Custom || PresetDeletionConfirmation?.Invoke(preset) == false) return;
        CustomPresets.Remove(preset);
        if (SelectedPreset.Id == preset.Id) SelectedPreset = PresetCatalog.DefaultPreset;
        RebuildCategories();
        RefreshPresets();
        Record($"Local experimental preset {preset.Name} deleted");
        Toast("Local preset deleted");
        QueuePresetSave();
    }

    private void RebuildCategories()
    {
        var selected = SelectedCategory;
        Categories.Clear();
        foreach (var name in new[] { "OBSERVE", "IDENTIFY", "MAP", "EXPERIMENT", "TRANSMIT" })
        {
            var count = PresetCatalog.BuiltIn.Concat(CustomPresets).Count(preset => preset.Category == name);
            Categories.Add(new CategoryItem(name, count, name != "TRANSMIT" || (TxSupport && TxArmed), name == selected));
        }
        if (selected == "TRANSMIT" && !(TxSupport && TxArmed)) SelectedCategory = "OBSERVE";
        NotifyState();
    }

    private void RefreshPresets()
    {
        FilteredPresets.Clear();
        var query = SearchQuery.Trim();
        foreach (var preset in PresetCatalog.BuiltIn.Concat(CustomPresets).Where(preset => preset.Category == SelectedCategory))
        {
            if (query.Length == 0 || $"{preset.Name} {preset.Purpose} {preset.Frequency}".Contains(query, StringComparison.CurrentCultureIgnoreCase))
                FilteredPresets.Add(preset);
        }
        Notify(nameof(HasFilteredPresets));
    }

    private void CopyDiagnostics()
    {
        try { Clipboard.SetText(CreateDiagnosticsJson()); Toast("Diagnostic summary copied"); }
        catch (Exception exception) { AppLog.Error("Clipboard unavailable", exception); Toast("Clipboard unavailable; use JSON export instead"); }
    }

    private void ExportDiagnostics()
    {
        var defaultName = $"SKNY-Pluto-Control-diagnostics-{DateTime.Now:yyyy-MM-ddTHH-mm-ss}.json";
        var path = DiagnosticsPathRequested?.Invoke(defaultName);
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            File.WriteAllText(path, CreateDiagnosticsJson());
            Record("SKNY diagnostics JSON exported");
            Toast("Diagnostics exported without personal identifiers");
        }
        catch (Exception exception) { AppLog.Error("Diagnostics export failed", exception); Toast("Diagnostics export failed; check the destination and retry"); }
    }

    public string CreateDiagnosticsJson() => DiagnosticsService.CreateJson(
        _document.WithReceiver(_configuration),
        new MainViewModelState(Running, SelectedPreset.Id, TxSupport, TxArmed, TxActive, CustomPresets.Count),
        Events.Reverse(), DiagnosticsNotes, IncludeProfile, DpiScale);

    private void OpenNotices()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "THIRD_PARTY_NOTICES.txt");
            if (File.Exists(path)) Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            else Toast("Third-party notices are not present beside this executable");
        }
        catch (Exception exception) { AppLog.Error("Unable to open notices", exception); Toast("Unable to open third-party notices"); }
    }

    private void SimulationTick(object? sender, EventArgs e)
    {
        if (!Running || TxActive) return;
        _tick++;
        PublishFrame();
    }

    private void PublishFrame() => FrameAvailable?.Invoke(this, SignalModel.CreateFrame(Configuration, _tick));

    private void Record(string message, bool notify = true)
    {
        Events.Insert(0, new ConsoleEvent { Message = message });
        while (Events.Count > 40) Events.RemoveAt(Events.Count - 1);
        AppLog.Info(message);
        if (notify) Notify(nameof(Events));
    }

    private async void Toast(string message)
    {
        ToastMessage = message;
        var version = ++_saveVersion;
        await Task.Delay(2600);
        if (version == _saveVersion) ToastMessage = string.Empty;
    }

    private void NotifyState()
    {
        Notify(nameof(HeaderState)); Notify(nameof(HeaderSubstate)); Notify(nameof(RunButtonText)); Notify(nameof(RxActivity)); Notify(nameof(TxButtonText)); Notify(nameof(ShowTxActivate));
    }

    private async void QueuePresetSave()
    {
        try { await _presetStore.SaveAsync(CustomPresets); }
        catch (Exception exception) { AppLog.Error("Custom preset save failed", exception); Toast("Preset could not be saved; check diagnostics"); }
    }

    public async Task ShutdownAsync()
    {
        if (_disposed) return;
        _simulationTimer.Stop();
        TxActive = false;
        TxArmed = false;
        Running = false;
        _document.Receiver = Configuration.Clone();
        _document.TxSupportEnabled = TxSupport;
        try
        {
            await _configurationStore.SaveAsync(_document);
            await _presetStore.SaveAsync(CustomPresets);
        }
        catch (Exception exception) { AppLog.Error("Configuration save failed during shutdown", exception); }
        _processes.Dispose();
        _disposed = true;
        AppLog.Info("SKNY Pluto Control shut down cleanly");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _simulationTimer.Stop();
        _processes.Dispose();
        _disposed = true;
    }
}

internal static class AppConfigurationExtensions
{
    public static AppConfiguration WithReceiver(this AppConfiguration source, RxConfiguration receiver) => new()
    {
        SchemaVersion = source.SchemaVersion,
        Receiver = receiver.Clone(),
        Window = source.Window,
        TxSupportEnabled = source.TxSupportEnabled,
        RecordingDirectory = source.RecordingDirectory,
    };
}
