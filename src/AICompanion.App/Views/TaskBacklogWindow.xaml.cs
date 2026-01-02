using System.Windows;
using AICompanion.App.ViewModels;

namespace AICompanion.App.Views;

/// <summary>
/// Task Backlog Window with status-based tabs (Backlog, In Progress, Completed).
/// </summary>
public partial class TaskBacklogWindow : Window
{
    public TaskBacklogWindow(TaskBacklogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        // Load tasks when window loads
        Loaded += async (s, e) => await viewModel.RefreshCommand.ExecuteAsync(null);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
