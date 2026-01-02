using System.Collections.ObjectModel;
using System.Windows.Threading;
using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for real-time code execution monitoring and control
/// </summary>
public partial class CodeExecutionViewModel : ViewModelBase
{
    private readonly CodeExecutionCoordinator _coordinator;
    private readonly ILogger<CodeExecutionViewModel> _logger;
    private readonly DispatcherTimer _refreshTimer;

    [ObservableProperty]
    private string _currentStage = "Idle";

    [ObservableProperty]
    private int _progressPercentage = 0;

    [ObservableProperty]
    private string _statusMessage = "Ready to execute tasks";

    [ObservableProperty]
    private bool _isExecuting = false;

    [ObservableProperty]
    private ObservableCollection<ExecutionStageItem> _executionStages = new();

    [ObservableProperty]
    private ObservableCollection<CodeExecutionHistoryItem> _executionHistory = new();

    [ObservableProperty]
    private CodeExecutionHistoryItem? _selectedExecution;

    [ObservableProperty]
    private string _generatedFilesCount = "0";

    [ObservableProperty]
    private string _testsPassedCount = "0";

    [ObservableProperty]
    private string _qualityScore = "0";

    [ObservableProperty]
    private string _pullRequestUrl = string.Empty;

    public CodeExecutionViewModel(
        CodeExecutionCoordinator coordinator,
        ILogger<CodeExecutionViewModel> logger)
    {
        _coordinator = coordinator;
        _logger = logger;

        InitializeExecutionStages();

        // Refresh timer for execution history
        _refreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(5)
        };
        _refreshTimer.Tick += async (s, e) => await RefreshExecutionHistoryAsync();
        _refreshTimer.Start();
    }

    private void InitializeExecutionStages()
    {
        ExecutionStages = new ObservableCollection<ExecutionStageItem>
        {
            new() { StageName = "1. Analyze", Icon = "📊", Status = "Pending" },
            new() { StageName = "2. Generate Code", Icon = "⚙️", Status = "Pending" },
            new() { StageName = "3. Generate Tests", Icon = "🧪", Status = "Pending" },
            new() { StageName = "4. Validate", Icon = "✔️", Status = "Pending" },
            new() { StageName = "5. Git Operations", Icon = "📦", Status = "Pending" },
            new() { StageName = "6. Create PR", Icon = "📝", Status = "Pending" }
        };
    }

    /// <summary>
    /// Execute a task autonomously
    /// </summary>
    [RelayCommand]
    private async Task ExecuteTaskAsync(TaskItem task)
    {
        try
        {
            IsExecuting = true;
            CurrentStage = "Starting";
            StatusMessage = $"Executing task: {task.Title}";
            ProgressPercentage = 0;

            // Reset stages
            foreach (var stage in ExecutionStages)
            {
                stage.Status = "Pending";
                stage.StatusColor = "#808080";
            }

            // Find suitable worker (for now, use first available)
            var worker = new AiWorker
            {
                Id = 1,
                Name = "AI Worker 1",
                Skills = "C#, .NET, Testing",
                Team = "Development"
            };

            var projectPath = Environment.CurrentDirectory;

            // Update stages as we progress
            await UpdateStageAsync(0, "InProgress");

            // Execute with coordinator
            var result = await _coordinator.ExecuteTaskAsync(task, worker, projectPath);

            if (result.Success)
            {
                // Update all stages to completed
                for (int i = 0; i < ExecutionStages.Count; i++)
                {
                    await UpdateStageAsync(i, "Completed");
                }

                StatusMessage = "✅ Execution completed successfully!";
                GeneratedFilesCount = result.GeneratedFileCount.ToString();
                TestsPassedCount = result.TestsPassed.ToString();
                QualityScore = result.QualityScore.ToString();
                PullRequestUrl = result.PullRequestUrl ?? "";
                ProgressPercentage = 100;
            }
            else
            {
                StatusMessage = $"❌ Execution failed: {result.ErrorMessage}";
                ProgressPercentage = 0;
            }

            await RefreshExecutionHistoryAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute task");
            StatusMessage = $"❌ Error: {ex.Message}";
        }
        finally
        {
            IsExecuting = false;
            CurrentStage = "Idle";
        }
    }

    private async Task UpdateStageAsync(int stageIndex, string status)
    {
        if (stageIndex < ExecutionStages.Count)
        {
            var stage = ExecutionStages[stageIndex];
            stage.Status = status;
            stage.StatusColor = status switch
            {
                "Completed" => "#38ef7d",
                "InProgress" => "#667eea",
                "Failed" => "#eb3349",
                _ => "#808080"
            };

            CurrentStage = stage.StageName;
            ProgressPercentage = (int)((stageIndex + 1) * 100.0 / ExecutionStages.Count);

            // Small delay for visual feedback
            await Task.Delay(100);
        }
    }

    /// <summary>
    /// Refresh execution history
    /// </summary>
    [RelayCommand]
    private async Task RefreshExecutionHistoryAsync()
    {
        try
        {
            var stats = await _coordinator.GetExecutionStatisticsAsync();

            // Update history (simplified - in production, fetch actual executions)
            ExecutionHistory.Clear();

            // Add summary item
            ExecutionHistory.Add(new CodeExecutionHistoryItem
            {
                TaskTitle = "Summary",
                WorkerName = "All Workers",
                Status = "Info",
                StartedAt = DateTime.Now,
                DurationMs = stats.AverageDurationMs,
                FilesGenerated = stats.TotalFilesGenerated,
                TestsPassed = stats.TotalTestsPassed,
                QualityScore = stats.AverageQualityScore
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to refresh execution history");
        }
    }

    /// <summary>
    /// View execution details
    /// </summary>
    [RelayCommand]
    private void ViewExecutionDetails(CodeExecutionHistoryItem execution)
    {
        SelectedExecution = execution;
        StatusMessage = $"Selected: {execution.TaskTitle}";
    }

    /// <summary>
    /// Open PR in browser
    /// </summary>
    [RelayCommand]
    private void OpenPullRequest()
    {
        if (!string.IsNullOrEmpty(PullRequestUrl))
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = PullRequestUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open PR URL");
            }
        }
    }
}

/// <summary>
/// Represents a stage in the execution pipeline
/// </summary>
public partial class ExecutionStageItem : ObservableObject
{
    [ObservableProperty]
    private string _stageName = string.Empty;

    [ObservableProperty]
    private string _icon = string.Empty;

    [ObservableProperty]
    private string _status = "Pending";

    [ObservableProperty]
    private string _statusColor = "#808080";

    [ObservableProperty]
    private string _details = string.Empty;
}

/// <summary>
/// Represents a code execution history item
/// </summary>
public partial class CodeExecutionHistoryItem : ObservableObject
{
    [ObservableProperty]
    private string _taskTitle = string.Empty;

    [ObservableProperty]
    private string _workerName = string.Empty;

    [ObservableProperty]
    private string _status = string.Empty;

    [ObservableProperty]
    private DateTime _startedAt;

    [ObservableProperty]
    private int _durationMs;

    [ObservableProperty]
    private int _filesGenerated;

    [ObservableProperty]
    private int _testsPassed;

    [ObservableProperty]
    private int _qualityScore;

    [ObservableProperty]
    private string _pullRequestUrl = string.Empty;

    public string FormattedDuration => $"{DurationMs / 1000.0:F1}s";
    public string FormattedStartTime => StartedAt.ToString("HH:mm:ss");
}
