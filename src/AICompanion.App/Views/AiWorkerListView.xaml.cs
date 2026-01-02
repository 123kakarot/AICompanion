using System.Windows;
using System.Windows.Controls;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;

namespace AICompanion.App.Views;

public partial class AiWorkerListView : UserControl
{
    private readonly IAiWorkerService _workerService;

    public AiWorkerListView(IAiWorkerService workerService)
    {
        InitializeComponent();
        _workerService = workerService;

        Loaded += async (s, e) =>
        {
            var workers = await _workerService.GetAllWorkersAsync();
            WorkersGrid.ItemsSource = workers;
        };
    }

    private void ViewDetails_Click(object sender, RoutedEventArgs e)
    {
        var worker = ((Button)sender).Tag as AiWorker;
        if (worker == null) return;

        // Use enhanced worker detail window with tabbed interface
        var window = new EnhancedAiWorkerDetailWindow(worker);
        window.Show();
    }

    private void ViewReport_Click(object sender, RoutedEventArgs e)
    {
        var worker = ((Button)sender).Tag as AiWorker;
        if (worker == null) return;

        var report = $"Daily Report for {worker.Name}\n\n" +
                    $"Team: {worker.TeamName}\n" +
                    $"Status: {worker.Status}\n" +
                    $"Energy Level: {worker.EnergyLevel}%\n" +
                    $"Current Task: {worker.AssignedTask?.Title ?? "None"}\n\n" +
                    $"Activity Log:\n" +
                    $"- {DateTime.Now:HH:mm}: Working on assigned task\n" +
                    $"- Morning: Code review completed\n" +
                    $"- Afternoon: Feature implementation in progress";

        MessageBox.Show(report, $"Daily Report - {worker.Name}", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
