using System.Windows;
using SKNY.PlutoControl.ViewModels;

namespace SKNY.PlutoControl.Views;

public partial class ConsoleView : System.Windows.Controls.UserControl
{
    private MainViewModel? _viewModel;

    public ConsoleView()
    {
        InitializeComponent();
        Loaded += ConsoleLoaded;
        Unloaded += ConsoleUnloaded;
    }

    private void ConsoleLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel) return;
        _viewModel = viewModel;
        _viewModel.FrameAvailable += FrameAvailable;
    }

    private void ConsoleUnloaded(object sender, RoutedEventArgs e)
    {
        if (_viewModel is null) return;
        _viewModel.FrameAvailable -= FrameAvailable;
        _viewModel = null;
    }

    private void FrameAvailable(object? sender, float[] frame) => SetFrame(frame);

    public void SetFrame(float[] frame)
    {
        Spectrum.Frame = frame;
        Waterfall.Frame = frame;
    }
}
