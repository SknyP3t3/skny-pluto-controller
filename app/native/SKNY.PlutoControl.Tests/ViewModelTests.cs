using SKNY.PlutoControl.Models;
using SKNY.PlutoControl.Services;
using SKNY.PlutoControl.ViewModels;

namespace SKNY.PlutoControl.Tests;

public sealed class ViewModelTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "SKNY-VM-Tests-" + Guid.NewGuid().ToString("N"));
    private readonly AppPaths _paths;
    private readonly MainViewModel _viewModel;

    public ViewModelTests()
    {
        _paths = new AppPaths(Path.Combine(_root, "config"), Path.Combine(_root, "logs"), Path.Combine(_root, "recordings"));
        _viewModel = new MainViewModel(_paths);
    }

    [Fact]
    public void StartsReceiverOnlyWithSimulatedRx()
    {
        Assert.True(_viewModel.Running);
        Assert.False(_viewModel.TxSupport);
        Assert.False(_viewModel.TxArmed);
        Assert.False(_viewModel.TxActive);
        Assert.Equal(2437, _viewModel.Frequency);
        Assert.DoesNotContain(_viewModel.Categories, category => category.Name == "TRANSMIT" && category.Visible);
    }

    [Fact]
    public void FrequencyValidationDoesNotChangeLastGoodValue()
    {
        _viewModel.FrequencyDraft = "12";
        _viewModel.ApplyFrequencyCommand.Execute(null);
        Assert.Equal(2437, _viewModel.Frequency);
        Assert.Equal("Enter 70–6000 MHz.", _viewModel.FrequencyError);
        _viewModel.FrequencyDraft = "1090.125";
        _viewModel.ApplyFrequencyCommand.Execute(null);
        Assert.Equal(1090.125, _viewModel.Frequency);
        Assert.Empty(_viewModel.FrequencyError);
    }

    [Fact]
    public void TxRequiresCategoryArmingAndConfirmation()
    {
        var tx = PresetCatalog.BuiltIn.Single(preset => preset.Direction == "TX");
        _viewModel.ApplyPresetCommand.Execute(tx);
        Assert.NotEqual(tx.Id, _viewModel.SelectedPreset.Id);
        _viewModel.TxSupport = true;
        _viewModel.TxArmed = true;
        _viewModel.TxActivationConfirmation = () => false;
        _viewModel.ApplyPresetCommand.Execute(tx);
        _viewModel.ToggleTxActiveCommand.Execute(null);
        Assert.False(_viewModel.TxActive);
        _viewModel.TxActivationConfirmation = () => true;
        _viewModel.ToggleTxActiveCommand.Execute(null);
        Assert.True(_viewModel.TxActive);
        _viewModel.EmergencyStopCommand.Execute(null);
        Assert.False(_viewModel.TxActive);
        Assert.False(_viewModel.TxArmed);
        Assert.False(_viewModel.Running);
    }

    [Fact]
    public void CustomPresetAppearsInExperimentCategory()
    {
        Assert.True(_viewModel.SaveCustomPreset("Beacon study", "Local test configuration", RxConfiguration.Default()));
        _viewModel.SelectedCategory = "EXPERIMENT";
        _viewModel.SearchQuery = "Beacon";
        Assert.Single(_viewModel.FilteredPresets);
        Assert.Contains(_viewModel.FilteredPresets, preset => preset.Name == "Beacon study" && preset.Custom);
        _viewModel.SearchQuery = "no matching preset name";
        Assert.Empty(_viewModel.FilteredPresets);
        Assert.False(_viewModel.HasFilteredPresets);
    }

    public void Dispose()
    {
        _viewModel.Dispose();
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }
}
