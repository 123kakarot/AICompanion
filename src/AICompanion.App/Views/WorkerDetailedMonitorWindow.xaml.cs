using System.Text;
using System.Windows;
using AICompanion.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace AICompanion.App.Views;

public partial class WorkerDetailedMonitorWindow : Window
{
    private readonly WorkerDetailedMonitorViewModel _viewModel;

    public WorkerDetailedMonitorWindow(int workerId)
    {
        InitializeComponent();

        // Create ViewModel
        var workerService = App.Services.GetRequiredService<Services.Interfaces.IAiWorkerService>();
        var logger = App.Services.GetRequiredService<Microsoft.Extensions.Logging.ILogger<WorkerDetailedMonitorViewModel>>();
        _viewModel = new WorkerDetailedMonitorViewModel(workerId, workerService, logger);

        DataContext = _viewModel;

        // Auto-scroll to bottom when new output is added
        _viewModel.OutputLines.CollectionChanged += OutputLines_CollectionChanged;
    }

    private void OutputLines_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            OutputScrollViewer.ScrollToEnd();
        });
    }

    private void CopyOutput_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var sb = new StringBuilder();
            foreach (var line in _viewModel.OutputLines)
            {
                sb.AppendLine($"[{line.Timestamp}] {line.TypeIcon} {line.Content}");
            }

            Clipboard.SetText(sb.ToString());
            MessageBox.Show("Output copied to clipboard!", "Success",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to copy output: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ClearOutput_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show("Clear all output?", "Confirm",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            _viewModel.OutputLines.Clear();
            _viewModel.AddOutputLine("System", "Output cleared by user");
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        // Unsubscribe from collection changed event to prevent memory leaks
        _viewModel.OutputLines.CollectionChanged -= OutputLines_CollectionChanged;

        _viewModel.Dispose();
        base.OnClosed(e);
    }
}
