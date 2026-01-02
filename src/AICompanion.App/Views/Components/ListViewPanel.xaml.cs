using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using AICompanion.App.ViewModels;

namespace AICompanion.App.Views.Components;

public partial class ListViewPanel : UserControl
{
    public event EventHandler<ProjectViewModel>? EditRequested;
    public event EventHandler<ProjectViewModel>? ViewRequested;
    public event EventHandler<ProjectViewModel>? DeleteRequested;

    private readonly ObservableCollection<ProjectViewModel> _projects;

    public ListViewPanel()
    {
        InitializeComponent();
        _projects = new ObservableCollection<ProjectViewModel>();
        ProjectsListView.ItemsSource = _projects;
    }

    public void SetProjects(IEnumerable<ProjectViewModel> projects)
    {
        _projects.Clear();
        foreach (var project in projects)
        {
            _projects.Add(project);
        }

        EmptyState.Visibility = _projects.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is ProjectViewModel project)
        {
            EditRequested?.Invoke(this, project);
        }
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is ProjectViewModel project)
        {
            ViewRequested?.Invoke(this, project);
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is ProjectViewModel project)
        {
            DeleteRequested?.Invoke(this, project);
        }
    }
}
