using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AICompanion.App.Models.Enums;
using AICompanion.App.ViewModels;

namespace AICompanion.App.Views.Components;

public partial class KanbanBoard : UserControl
{
    public event EventHandler<ProjectViewModel>? CardClicked;

    private readonly ObservableCollection<ProjectViewModel> _activeProjects;
    private readonly ObservableCollection<ProjectViewModel> _onHoldProjects;
    private readonly ObservableCollection<ProjectViewModel> _completedProjects;
    private readonly ObservableCollection<ProjectViewModel> _archivedProjects;

    public KanbanBoard()
    {
        InitializeComponent();

        _activeProjects = new ObservableCollection<ProjectViewModel>();
        _onHoldProjects = new ObservableCollection<ProjectViewModel>();
        _completedProjects = new ObservableCollection<ProjectViewModel>();
        _archivedProjects = new ObservableCollection<ProjectViewModel>();

        PlanningItems.ItemsSource = _activeProjects;
        ActiveItems.ItemsSource = _onHoldProjects;
        OnHoldItems.ItemsSource = _completedProjects;
        CompletedItems.ItemsSource = _archivedProjects;
    }

    public void SetProjects(IEnumerable<ProjectViewModel> projects)
    {
        _activeProjects.Clear();
        _onHoldProjects.Clear();
        _completedProjects.Clear();
        _archivedProjects.Clear();

        foreach (var project in projects)
        {
            switch (project.Status)
            {
                case ProjectStatus.Active:
                    _activeProjects.Add(project);
                    break;
                case ProjectStatus.OnHold:
                    _onHoldProjects.Add(project);
                    break;
                case ProjectStatus.Completed:
                    _completedProjects.Add(project);
                    break;
                case ProjectStatus.Archived:
                    _archivedProjects.Add(project);
                    break;
            }
        }

        // Update counts
        TxtPlanningCount.Text = _activeProjects.Count.ToString();
        TxtActiveCount.Text = _onHoldProjects.Count.ToString();
        TxtOnHoldCount.Text = _completedProjects.Count.ToString();
        TxtCompletedCount.Text = _archivedProjects.Count.ToString();
    }

    private void Card_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.Tag is ProjectViewModel project)
        {
            CardClicked?.Invoke(this, project);
        }
    }
}
