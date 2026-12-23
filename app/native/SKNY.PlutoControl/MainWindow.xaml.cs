using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using SKNY.PlutoControl.Models;
using SKNY.PlutoControl.ViewModels;

namespace SKNY.PlutoControl;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private bool _shutdownComplete;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        RestoreWindowBounds();
        _viewModel.SafeguardsRequested += (_, _) => new SafeguardsWindow { Owner = this, DataContext = _viewModel }.ShowDialog();
        _viewModel.CustomPresetRequested += (_, _) => OpenCustomPreset();
        _viewModel.PresetDeletionConfirmation = preset => MessageBox.Show(this, $"Delete the local preset “{preset.Name}”? This cannot be undone.", "SKNY Pluto Control", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        _viewModel.TxActivationConfirmation = () => MessageBox.Show(this, "Activate the simulated TX state? This application has no hardware control channel and will not produce RF output.", "SKNY simulated TX confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        _viewModel.DiagnosticsPathRequested = defaultName =>
        {
            var dialog = new SaveFileDialog { Title = "Export SKNY Pluto Control diagnostics", FileName = defaultName, Filter = "JSON diagnostics (*.json)|*.json", AddExtension = true, OverwritePrompt = true };
            return dialog.ShowDialog(this) == true ? dialog.FileName : null;
        };
        Loaded += MainWindowLoaded;
        Closing += MainWindowClosing;
        DpiChanged += (_, args) => _viewModel.DpiScale = args.NewDpi.DpiScaleX;
    }

    private void MainWindowLoaded(object sender, RoutedEventArgs e)
    {
        _viewModel.DpiScale = VisualTreeHelper.GetDpi(this).DpiScaleX;
        var splashTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(720) };
        splashTimer.Tick += (_, _) =>
        {
            splashTimer.Stop();
            StartupOverlay.Visibility = Visibility.Collapsed;
        };
        splashTimer.Start();
        if (_viewModel.StartupWarnings.Count > 0)
            MessageBox.Show(this, string.Join(Environment.NewLine + Environment.NewLine, _viewModel.StartupWarnings), "SKNY configuration warning", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void OpenCustomPreset()
    {
        var model = new CustomPresetViewModel(_viewModel.Configuration);
        model.Saved = configuration => _viewModel.SaveCustomPreset(model.Name, model.Purpose, configuration);
        var window = new CustomPresetWindow(model) { Owner = this };
        window.ShowDialog();
    }

    private void RestoreWindowBounds()
    {
        var settings = _viewModel.Document.Window;
        Width = settings.Width;
        Height = settings.Height;
        if (settings.Maximized) WindowState = WindowState.Maximized;
        if (settings.Left.HasValue && settings.Top.HasValue && double.IsFinite(settings.Left.Value) && double.IsFinite(settings.Top.Value))
        {
            var left = settings.Left.Value;
            var top = settings.Top.Value;
            var virtualLeft = SystemParameters.VirtualScreenLeft;
            var virtualTop = SystemParameters.VirtualScreenTop;
            var virtualRight = virtualLeft + SystemParameters.VirtualScreenWidth;
            var virtualBottom = virtualTop + SystemParameters.VirtualScreenHeight;
            if (left + 120 > virtualLeft && top + 80 > virtualTop && left < virtualRight - 80 && top < virtualBottom - 60)
            {
                Left = left;
                Top = top;
                WindowStartupLocation = WindowStartupLocation.Manual;
            }
        }
    }

    private void SaveWindowBounds()
    {
        var settings = _viewModel.Document.Window;
        settings.Maximized = WindowState == WindowState.Maximized;
        var bounds = WindowState == WindowState.Normal ? new Rect(Left, Top, Width, Height) : RestoreBounds;
        if (bounds.Width >= MinWidth && bounds.Height >= MinHeight)
        {
            settings.Left = bounds.Left; settings.Top = bounds.Top; settings.Width = bounds.Width; settings.Height = bounds.Height;
        }
    }

    private async void MainWindowClosing(object? sender, CancelEventArgs e)
    {
        if (_shutdownComplete) return;
        e.Cancel = true;
        SaveWindowBounds();
        IsEnabled = false;
        await _viewModel.ShutdownAsync();
        _shutdownComplete = true;
        Close();
    }
}
