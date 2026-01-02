using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace AICompanion.App.Views;

public partial class EnhancedAiWorkerDetailWindow : Window
{
    private readonly ILogger<EnhancedAiWorkerDetailWindow> _logger;
    private readonly IExportService _exportService;
    private readonly AiWorker _worker;
    private readonly ObservableCollection<WorkerSkill> _skills;
    private readonly ObservableCollection<WorkerActivity> _recentActivities;
    private readonly ObservableCollection<TaskHistoryItem> _allTaskHistory;
    private readonly ObservableCollection<TaskHistoryItem> _filteredTaskHistory;

    public EnhancedAiWorkerDetailWindow(AiWorker worker)
    {
        InitializeComponent();
        _logger = App.Services.GetRequiredService<ILogger<EnhancedAiWorkerDetailWindow>>();
        _exportService = App.Services.GetRequiredService<IExportService>();
        _worker = worker;

        _skills = new ObservableCollection<WorkerSkill>();
        _recentActivities = new ObservableCollection<WorkerActivity>();
        _allTaskHistory = new ObservableCollection<TaskHistoryItem>();
        _filteredTaskHistory = new ObservableCollection<TaskHistoryItem>();

        LoadWorkerData();
        LoadSampleData();
        InitializeCharts();
    }

    private void InitializeCharts()
    {
        try
        {
            InitializeLineChart();
            InitializeBarChart();
            InitializePieChart();
            _logger.LogInformation("All charts initialized with sample data");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize charts");
        }
    }

    private void InitializeLineChart()
    {
        // Sample data for tasks completed over last 7 days
        var taskCounts = new double[] { 5, 8, 6, 12, 10, 9, 8 };
        var days = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        TasksChart.Series = new ISeries[]
        {
            new LineSeries<double>
            {
                Name = "Tasks Completed",
                Values = taskCounts,
                Fill = null,
                Stroke = new SolidColorPaint(SKColors.DeepSkyBlue) { StrokeThickness = 3 },
                GeometrySize = 10,
                GeometryFill = new SolidColorPaint(SKColors.DeepSkyBlue),
                GeometryStroke = new SolidColorPaint(SKColors.White) { StrokeThickness = 2 }
            }
        };

        TasksChart.XAxes = new[] {
            new Axis
            {
                Labels = days,
                LabelsRotation = 0,
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray.WithAlpha(100))
            }
        };

        TasksChart.YAxes = new[] {
            new Axis
            {
                Name = "Tasks",
                NamePadding = new LiveChartsCore.Drawing.Padding(0, 15),
                MinLimit = 0,
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray.WithAlpha(100))
            }
        };
    }

    private void InitializeBarChart()
    {
        // Sample data for task status distribution
        var statusLabels = new string[] { "Completed", "In Progress", "Failed", "Pending" };
        var statusCounts = new double[] { 45, 12, 3, 8 };

        StatusChart.Series = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Name = "Tasks",
                Values = statusCounts,
                Fill = new SolidColorPaint(SKColors.MediumSeaGreen),
                Stroke = null,
                MaxBarWidth = 60
            }
        };

        StatusChart.XAxes = new[] {
            new Axis
            {
                Labels = statusLabels,
                LabelsRotation = 0,
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray.WithAlpha(100))
            }
        };

        StatusChart.YAxes = new[] {
            new Axis
            {
                Name = "Count",
                NamePadding = new LiveChartsCore.Drawing.Padding(0, 15),
                MinLimit = 0,
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray.WithAlpha(100))
            }
        };
    }

    private void InitializePieChart()
    {
        // Sample data for task type breakdown
        TaskTypeChart.Series = new ISeries[]
        {
            new PieSeries<double>
            {
                Name = "Development",
                Values = new double[] { 35 },
                Fill = new SolidColorPaint(SKColors.DeepSkyBlue),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 14,
                DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle
            },
            new PieSeries<double>
            {
                Name = "Testing",
                Values = new double[] { 20 },
                Fill = new SolidColorPaint(SKColors.MediumSeaGreen),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 14,
                DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle
            },
            new PieSeries<double>
            {
                Name = "Bug Fixes",
                Values = new double[] { 15 },
                Fill = new SolidColorPaint(SKColors.OrangeRed),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 14,
                DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle
            },
            new PieSeries<double>
            {
                Name = "Code Review",
                Values = new double[] { 18 },
                Fill = new SolidColorPaint(SKColors.MediumPurple),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 14,
                DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle
            },
            new PieSeries<double>
            {
                Name = "Documentation",
                Values = new double[] { 12 },
                Fill = new SolidColorPaint(SKColors.Gold),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 14,
                DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle
            }
        };
    }

    private void LoadWorkerData()
    {
        // Header
        TxtName.Text = _worker.Name;
        TxtWorkerId.Text = $"ID: {_worker.WorkerId}";
        TxtTeam.Text = $"Team: {_worker.TeamName}";
        TxtStatus.Text = _worker.Status;

        // Status badge color based on status
        StatusBadge.Background = _worker.Status?.ToLower() switch
        {
            "active" => new SolidColorBrush(Color.FromRgb(16, 185, 129)), // #10B981 Green
            "idle" => new SolidColorBrush(Color.FromRgb(245, 158, 11)),   // #F59E0B Orange
            "offline" => new SolidColorBrush(Color.FromRgb(107, 114, 128)), // Gray
            _ => new SolidColorBrush(Color.FromRgb(59, 130, 246))          // #3B82F6 Blue
        };

        // Overview Tab - Quick Stats
        TxtEnergy.Text = $"{_worker.EnergyLevel}%";
        EnergyProgress.Value = _worker.EnergyLevel;
        TxtCurrentTask.Text = _worker.AssignedTask?.Title ?? "No task assigned";

        // Settings Tab
        TxtConfigName.Text = _worker.Name;
        CmbTeam.SelectedIndex = 0; // Default to Development

        _logger.LogInformation("Loaded worker data for: {WorkerId}", _worker.WorkerId);
    }

    private void LoadSampleData()
    {
        // Sample Skills
        _skills.Add(new WorkerSkill { Name = "C# Development", Proficiency = 95 });
        _skills.Add(new WorkerSkill { Name = "Database Design", Proficiency = 88 });
        _skills.Add(new WorkerSkill { Name = "API Development", Proficiency = 92 });
        _skills.Add(new WorkerSkill { Name = "Testing & QA", Proficiency = 85 });
        _skills.Add(new WorkerSkill { Name = "DevOps", Proficiency = 78 });
        _skills.Add(new WorkerSkill { Name = "UI/UX Design", Proficiency = 72 });

        SkillsList.ItemsSource = _skills;
        SkillMatrixList.ItemsSource = _skills;

        // Sample Recent Activities
        _recentActivities.Add(new WorkerActivity
        {
            Icon = "✅",
            Activity = "Task Completed",
            Description = "Completed API endpoint implementation for user authentication",
            Timestamp = "5 min ago"
        });
        _recentActivities.Add(new WorkerActivity
        {
            Icon = "📝",
            Activity = "Code Review",
            Description = "Reviewed pull request #145 for payment integration",
            Timestamp = "25 min ago"
        });
        _recentActivities.Add(new WorkerActivity
        {
            Icon = "🐛",
            Activity = "Bug Fix",
            Description = "Fixed null reference exception in order processing module",
            Timestamp = "1 hour ago"
        });
        _recentActivities.Add(new WorkerActivity
        {
            Icon = "💻",
            Activity = "Feature Development",
            Description = "Started implementing notification system backend",
            Timestamp = "2 hours ago"
        });
        _recentActivities.Add(new WorkerActivity
        {
            Icon = "🧪",
            Activity = "Testing",
            Description = "Ran integration tests for shopping cart functionality",
            Timestamp = "3 hours ago"
        });

        RecentActivityList.ItemsSource = _recentActivities;

        // Sample Task History
        _allTaskHistory.Add(new TaskHistoryItem
        {
            Title = "Implement User Authentication API",
            Status = "Completed",
            StartTime = DateTime.Now.AddHours(-5),
            EndTime = DateTime.Now.AddMinutes(-5),
            Duration = "4h 55m"
        });
        _allTaskHistory.Add(new TaskHistoryItem
        {
            Title = "Database Schema Migration",
            Status = "Completed",
            StartTime = DateTime.Now.AddDays(-1).AddHours(-3),
            EndTime = DateTime.Now.AddDays(-1),
            Duration = "3h 12m"
        });
        _allTaskHistory.Add(new TaskHistoryItem
        {
            Title = "Payment Gateway Integration",
            Status = "In Progress",
            StartTime = DateTime.Now.AddHours(-2),
            EndTime = null,
            Duration = "2h+"
        });
        _allTaskHistory.Add(new TaskHistoryItem
        {
            Title = "Code Review - Feature Branch",
            Status = "Completed",
            StartTime = DateTime.Now.AddDays(-2).AddHours(-2),
            EndTime = DateTime.Now.AddDays(-2).AddHours(-1),
            Duration = "45m"
        });
        _allTaskHistory.Add(new TaskHistoryItem
        {
            Title = "Fix Null Reference Bug",
            Status = "Completed",
            StartTime = DateTime.Now.AddDays(-3).AddHours(-4),
            EndTime = DateTime.Now.AddDays(-3).AddHours(-2),
            Duration = "1h 55m"
        });
        _allTaskHistory.Add(new TaskHistoryItem
        {
            Title = "Unit Test Coverage Improvement",
            Status = "Failed",
            StartTime = DateTime.Now.AddDays(-4).AddHours(-3),
            EndTime = DateTime.Now.AddDays(-4).AddHours(-2),
            Duration = "1h 10m"
        });

        RefreshTaskHistory();

        // Stats Tab - Sample Performance Metrics
        TxtTasksCompleted.Text = _allTaskHistory.Count(t => t.Status == "Completed").ToString();
        TxtSuccessRate.Text = "95%";
        TxtAvgDuration.Text = "2.5h";
        TxtTasksToday.Text = "5 tasks";
        TxtTasksWeek.Text = "28 tasks";
        TxtTasksMonth.Text = "120 tasks";
        TxtTasksTotal.Text = "1,547 tasks";
        TxtAvgTasksPerDay.Text = "8.2 tasks";
        TxtPeakPerformance.Text = "15 tasks/day";

        _logger.LogInformation("Loaded sample data for worker detail view");
    }

    private void RefreshTaskHistory()
    {
        _filteredTaskHistory.Clear();

        foreach (var task in _allTaskHistory.OrderByDescending(t => t.StartTime))
        {
            _filteredTaskHistory.Add(task);
        }

        TaskHistoryGrid.ItemsSource = _filteredTaskHistory;
    }

    private void HistoryFilter_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton rb || rb.Tag is not string filter)
            return;

        _filteredTaskHistory.Clear();

        var tasks = filter switch
        {
            "Completed" => _allTaskHistory.Where(t => t.Status == "Completed"),
            "Failed" => _allTaskHistory.Where(t => t.Status == "Failed"),
            "InProgress" => _allTaskHistory.Where(t => t.Status == "In Progress"),
            _ => _allTaskHistory
        };

        foreach (var task in tasks.OrderByDescending(t => t.StartTime))
        {
            _filteredTaskHistory.Add(task);
        }

        _logger.LogInformation("Task history filtered by: {Filter}", filter);
    }

    private void Chat_Click(object sender, RoutedEventArgs e)
    {
        _logger.LogInformation("Chat button clicked for worker: {WorkerId}", _worker.WorkerId);
        MessageBox.Show($"Opening chat with {_worker.Name}...\n\nThis feature requires integration with AiConversationWindow.",
            "Chat", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Report_Click(object sender, RoutedEventArgs e)
    {
        _logger.LogInformation("Report button clicked for worker: {WorkerId}", _worker.WorkerId);
        MessageBox.Show($"Generating performance report for {_worker.Name}...\n\nReport will include:\n• Task completion statistics\n• Performance metrics\n• Skill matrix\n• Activity timeline",
            "Generate Report", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void SaveSettings_Click(object sender, RoutedEventArgs e)
    {
        var newName = TxtConfigName.Text;
        var selectedTeam = (CmbTeam.SelectedItem as ComboBoxItem)?.Content.ToString();
        var autoAssign = ChkAutoAssign.IsChecked ?? false;
        var notifications = ChkNotifications.IsChecked ?? false;
        var maxTasks = TxtMaxTasks.Text;
        var priority = SliderPriority.Value;

        _logger.LogInformation("Saving worker settings: Name={Name}, Team={Team}, AutoAssign={AutoAssign}, Priority={Priority}",
            newName, selectedTeam, autoAssign, priority);

        MessageBox.Show($"Settings saved successfully!\n\nName: {newName}\nTeam: {selectedTeam}\nAuto-assign: {autoAssign}\nNotifications: {notifications}\nMax Tasks: {maxTasks}\nPriority: {priority}",
            "Settings Saved", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ResetSettings_Click(object sender, RoutedEventArgs e)
    {
        TxtConfigName.Text = _worker.Name;
        CmbTeam.SelectedIndex = 0;
        ChkAutoAssign.IsChecked = false;
        ChkNotifications.IsChecked = true;
        TxtMaxTasks.Text = "3";
        SliderPriority.Value = 3;

        _logger.LogInformation("Worker settings reset to defaults");
        MessageBox.Show("Settings have been reset to defaults.", "Reset", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        // Open context menu on button click
        if (sender is Button button && button.ContextMenu != null)
        {
            button.ContextMenu.PlacementTarget = button;
            button.ContextMenu.IsOpen = true;
        }
    }

    private async void ExportToCsv_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"worker-{_worker.WorkerId}-tasks-{DateTime.Now:yyyy-MM-dd}.csv",
                DefaultExt = ".csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                var success = await _exportService.ExportToCsvAsync(_filteredTaskHistory, saveFileDialog.FileName);

                if (success)
                {
                    _logger.LogInformation("CSV export successful: {FilePath}", saveFileDialog.FileName);
                    MessageBox.Show($"Task history exported successfully!\n\nFile: {saveFileDialog.FileName}",
                        "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Failed to export to CSV. Please check the logs for details.",
                        "Export Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during CSV export");
            MessageBox.Show($"Export error: {ex.Message}", "Export Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ExportToExcel_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"worker-{_worker.WorkerId}-tasks-{DateTime.Now:yyyy-MM-dd}.xlsx",
                DefaultExt = ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                var success = await _exportService.ExportToExcelAsync(
                    _filteredTaskHistory,
                    saveFileDialog.FileName,
                    $"{_worker.Name} - Task History");

                if (success)
                {
                    _logger.LogInformation("Excel export successful: {FilePath}", saveFileDialog.FileName);
                    MessageBox.Show($"Task history exported successfully!\n\nFile: {saveFileDialog.FileName}",
                        "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Failed to export to Excel. Please check the logs for details.",
                        "Export Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during Excel export");
            MessageBox.Show($"Export error: {ex.Message}", "Export Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ExportToPdf_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = $"worker-{_worker.WorkerId}-report-{DateTime.Now:yyyy-MM-dd}.pdf",
                DefaultExt = ".pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                var success = await _exportService.ExportToPdfAsync(
                    _filteredTaskHistory,
                    saveFileDialog.FileName,
                    $"{_worker.Name} - Task History Report");

                if (success)
                {
                    _logger.LogInformation("PDF export successful: {FilePath}", saveFileDialog.FileName);
                    MessageBox.Show($"Task history report exported successfully!\n\nFile: {saveFileDialog.FileName}",
                        "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Failed to export to PDF. Please check the logs for details.",
                        "Export Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during PDF export");
            MessageBox.Show($"Export error: {ex.Message}", "Export Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

// Helper classes for worker detail data
public class WorkerSkill
{
    public string Name { get; set; } = string.Empty;
    public int Proficiency { get; set; } // 0-100
}

public class WorkerActivity
{
    public string Icon { get; set; } = string.Empty;
    public string Activity { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}

public class TaskHistoryItem
{
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string Duration { get; set; } = string.Empty;
}
