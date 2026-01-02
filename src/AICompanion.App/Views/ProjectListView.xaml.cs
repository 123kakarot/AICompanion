using System.Windows.Controls;
using AICompanion.App.ViewModels;

namespace AICompanion.App.Views;

/// <summary>
/// Interaction logic for ProjectListView.xaml
/// </summary>
public partial class ProjectListView : UserControl
{
    public ProjectListView(ProjectListViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        // Load projects on initialization
        Loaded += async (s, e) => await viewModel.LoadProjectsAsync();
    }
}
