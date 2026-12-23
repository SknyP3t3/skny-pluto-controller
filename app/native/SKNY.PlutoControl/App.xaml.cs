using System.Windows;
using SKNY.PlutoControl.Services;
using SKNY.PlutoControl.ViewModels;

namespace SKNY.PlutoControl;

public partial class App : Application
{
    private SingleInstanceService? _singleInstance;
    private MainViewModel? _viewModel;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        WindowsIdentity.Apply();
        var paths = new AppPaths();
        AppLog.Initialize(paths);
        _singleInstance = new SingleInstanceService();
        if (!_singleInstance.IsFirstInstance)
        {
            _singleInstance.SignalFirstInstance();
            Shutdown();
            return;
        }

        DispatcherUnhandledException += (_, args) =>
        {
            AppLog.Error("Unhandled UI exception", args.Exception);
            args.Handled = true;
            MessageBox.Show("SKNY Pluto Control logged an unexpected interface error. Your configuration has not been intentionally changed.\n\n" + args.Exception.Message, "SKNY Pluto Control error", MessageBoxButton.OK, MessageBoxImage.Error);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) => AppLog.Error("Unhandled process exception", args.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, args) => { AppLog.Error("Unobserved task exception", args.Exception); args.SetObserved(); };

        _viewModel = new MainViewModel(paths);
        var window = new MainWindow(_viewModel);
        MainWindow = window;
        _singleInstance.ActivationRequested += (_, _) => Dispatcher.BeginInvoke(() =>
        {
            if (MainWindow is null) return;
            if (MainWindow.WindowState == WindowState.Minimized) MainWindow.WindowState = WindowState.Normal;
            MainWindow.Show();
            MainWindow.Activate();
            MainWindow.Topmost = true;
            MainWindow.Topmost = false;
            MainWindow.Focus();
        });
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _viewModel?.Dispose();
        _singleInstance?.Dispose();
        AppLog.Info($"Application exit code {e.ApplicationExitCode}");
        base.OnExit(e);
    }
}
