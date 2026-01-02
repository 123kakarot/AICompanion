using System.Windows;
using AICompanion.App.Models;
using AICompanion.App.Models.Dtos;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Views;

/// <summary>
/// Task creation dialog with manual project selection.
/// </summary>
public partial class TaskFormDialog : Window
{
    private readonly ITaskService _taskService;
    private readonly IProjectService _projectService;
    private readonly ILogger<TaskFormDialog> _logger;

    /// <summary>
    /// Gets the created task after successful save.
    /// </summary>
    public TaskItem? CreatedTask { get; private set; }

    public TaskFormDialog()
    {
        InitializeComponent();

        // Get services from DI
        _taskService = App.Services.GetRequiredService<ITaskService>();
        _projectService = App.Services.GetRequiredService<IProjectService>();
        _logger = App.Services.GetRequiredService<ILogger<TaskFormDialog>>();

        Loaded += async (s, e) => await InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        try
        {
            // Populate Priority ComboBox
            CmbPriority.Items.Add(TaskPriority.Low);
            CmbPriority.Items.Add(TaskPriority.Normal);
            CmbPriority.Items.Add(TaskPriority.High);
            CmbPriority.SelectedIndex = 1; // Default to Normal

            // Populate Category ComboBox
            CmbCategory.Items.Add(TaskCategory.General);
            CmbCategory.Items.Add(TaskCategory.Work);
            CmbCategory.Items.Add(TaskCategory.Personal);
            CmbCategory.Items.Add(TaskCategory.Urgent);
            CmbCategory.Items.Add(TaskCategory.Routine);
            CmbCategory.SelectedIndex = 0; // Default to General

            // Load projects
            await LoadProjectsAsync();

            // Focus on title field
            TxtTitle.Focus();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing TaskFormDialog");
            MessageBox.Show($"Error loading form: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task LoadProjectsAsync()
    {
        try
        {
            var projects = await _projectService.GetAllProjectsAsync();

            // Add "(No Project)" option
            CmbProject.Items.Add("(No Project)");

            // Add all projects
            foreach (var project in projects)
            {
                CmbProject.Items.Add(project);
            }

            CmbProject.SelectedIndex = 0; // Select "(No Project)" by default
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading projects");
            CmbProject.Items.Add("(No Project)");
            CmbProject.SelectedIndex = 0;
        }
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Validation
            if (string.IsNullOrWhiteSpace(TxtTitle.Text))
            {
                MessageBox.Show("Task title is required.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtTitle.Focus();
                return;
            }

            // Create DTO
            var dto = new TaskCreateDto(
                Title: TxtTitle.Text.Trim(),
                Description: string.IsNullOrWhiteSpace(TxtDescription.Text) ? null : TxtDescription.Text.Trim(),
                Category: (TaskCategory)CmbCategory.SelectedItem,
                Priority: (TaskPriority)CmbPriority.SelectedItem
            );

            // Create task
            _logger.LogInformation("Creating task: {Title}", dto.Title);
            CreatedTask = await _taskService.CreateTaskAsync(dto);

            // Assign project if selected
            if (CmbProject.SelectedItem is Project project)
            {
                _logger.LogInformation("Assigning task {TaskId} to project {ProjectId}",
                    CreatedTask.Id, project.Id);
                await _projectService.AssignTaskToProjectAsync(CreatedTask.Id, project.Id);
            }

            _logger.LogInformation("Task created successfully: {TaskId} - {Title}",
                CreatedTask.Id, CreatedTask.Title);

            // Close dialog with success
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving task");
            MessageBox.Show($"Error creating task: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
