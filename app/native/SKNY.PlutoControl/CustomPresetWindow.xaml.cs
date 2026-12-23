using SKNY.PlutoControl.ViewModels;

namespace SKNY.PlutoControl;

public partial class CustomPresetWindow : System.Windows.Window
{
    public CustomPresetWindow(CustomPresetViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, _) => Close();
    }
}
