using System.Windows.Controls;
using AICompanion.App.ViewModels;

namespace AICompanion.App.Views;

/// <summary>
/// Interaction logic for AiWorkerGridView.xaml
/// </summary>
public partial class AiWorkerGridView : UserControl
{
    public AiWorkerGridView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Set the DataContext to the AiWorkerGridViewModel.
    /// </summary>
    public void SetViewModel(AiWorkerGridViewModel viewModel)
    {
        DataContext = viewModel;
    }
}
