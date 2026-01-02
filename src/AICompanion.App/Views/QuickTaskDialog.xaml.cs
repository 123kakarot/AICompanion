using System.Windows;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Views;

public partial class QuickTaskDialog : Window
{
    private readonly IProjectService _projectService;
    private readonly ITaskService _taskService;
    private readonly IAiWorkerService _workerService;
    private readonly ILogger<QuickTaskDialog> _logger;

    public TaskItem? CreatedTask { get; private set; }

    public QuickTaskDialog()
    {
        InitializeComponent();

        _projectService = App.Services.GetRequiredService<IProjectService>();
        _taskService = App.Services.GetRequiredService<ITaskService>();
        _workerService = App.Services.GetRequiredService<IAiWorkerService>();
        _logger = App.Services.GetRequiredService<ILogger<QuickTaskDialog>>();

        Loaded += async (s, e) => await LoadProjectsAsync();
    }

    private async Task LoadProjectsAsync()
    {
        try
        {
            var projects = await _projectService.GetAllProjectsAsync();

            CmbProject.Items.Clear();
            CmbProject.Items.Add("(Auto-detect from task content)");

            foreach (var project in projects)
            {
                CmbProject.Items.Add(project.Name);
            }

            CmbProject.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading projects");
        }
    }

    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Validate
            if (string.IsNullOrWhiteSpace(TxtTitle.Text))
            {
                MessageBox.Show("Please enter a task title.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtTitle.Focus();
                return;
            }

            // Get selected values
            var priorityTag = (CmbPriority.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag?.ToString();
            var categoryTag = (CmbCategory.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag?.ToString();
            var selectedProject = CmbProject.SelectedIndex > 0 ? CmbProject.SelectedItem?.ToString() : null;

            // Find project ID if selected
            int? projectId = null;
            if (!string.IsNullOrEmpty(selectedProject))
            {
                var projects = await _projectService.GetAllProjectsAsync();
                var project = projects.FirstOrDefault(p => p.Name == selectedProject);
                projectId = project?.Id;
            }

            // Create task using DTO
            var taskDto = new Models.Dtos.TaskCreateDto(
                Title: TxtTitle.Text.Trim(),
                Description: TxtDescription.Text.Trim(),
                Category: int.TryParse(categoryTag, out var c) ? (TaskCategory)c : TaskCategory.General,
                Location: null,
                Deadline: null,
                Priority: int.TryParse(priorityTag, out var p) ? (TaskPriority)p : TaskPriority.Normal
            );

            var createdTask = await _taskService.CreateTaskAsync(taskDto);

            // Update project association if needed
            if (projectId.HasValue && createdTask != null)
            {
                createdTask.ProjectId = projectId;
            }
            _logger.LogInformation("Task created: {Title}", createdTask?.Title);

            // Auto-assign to AI if checked
            if (ChkAutoAssign.IsChecked == true && createdTask != null)
            {
                await AutoAssignToAiWorkerAsync(createdTask);
            }

            CreatedTask = createdTask;
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task");
            MessageBox.Show($"Error creating task: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task AutoAssignToAiWorkerAsync(TaskItem task)
    {
        try
        {
            // Find an available AI worker (not currently assigned or with lowest workload)
            var workers = await _workerService.GetAllWorkersAsync();
            var availableWorker = workers
                .Where(w => w.Status != "Offline")
                .OrderBy(w => w.AssignedTaskId.HasValue ? 1 : 0)
                .FirstOrDefault();

            if (availableWorker != null)
            {
                await _taskService.AssignTaskToWorkerAsync(task.Id, availableWorker.Id);
                _logger.LogInformation("Task {TaskId} auto-assigned to worker {WorkerId}",
                    task.Id, availableWorker.WorkerId);

                MessageBox.Show(
                    $"Task created and assigned to {availableWorker.Name}!\n\n" +
                    $"The AI will start processing this task automatically.\n" +
                    $"Check the Live Monitor to see real-time progress.",
                    "Task Created",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    "Task created but no AI workers available.\n" +
                    "Please assign manually or wait for a worker to become available.",
                    "Task Created",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error auto-assigning task to AI worker");
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
