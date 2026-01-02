using System.Windows;
using System.Windows.Controls;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using Microsoft.Win32;

namespace AICompanion.App.Views;

/// <summary>
/// Interaction logic for ProjectFormWindow.xaml
/// </summary>
public partial class ProjectFormWindow : Window
{
    public Project? Project { get; private set; }
    private readonly bool _isEditMode;

    public ProjectFormWindow(Project? existingProject = null)
    {
        InitializeComponent();

        _isEditMode = existingProject != null;
        Title = _isEditMode ? "Edit Project" : "Create Project";

        // Set defaults for new project
        StatusComboBox.SelectedIndex = 0; // Active
        PriorityComboBox.SelectedIndex = 1; // Normal
        TeamComboBox.SelectedIndex = 0; // Development

        // Populate form if editing
        if (_isEditMode && existingProject != null)
        {
            NameTextBox.Text = existingProject.Name;
            DescriptionTextBox.Text = existingProject.Description ?? string.Empty;
            RepositoryUrlTextBox.Text = existingProject.RepositoryUrl ?? string.Empty;
            LocalCodePathTextBox.Text = existingProject.LocalCodePath ?? string.Empty;

            // Set team
            if (!string.IsNullOrEmpty(existingProject.TeamName))
            {
                var teamItem = TeamComboBox.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content.ToString() == existingProject.TeamName);
                if (teamItem != null)
                    TeamComboBox.SelectedItem = teamItem;
            }

            // Set status
            StatusComboBox.SelectedIndex = (int)existingProject.Status;

            // Set priority
            PriorityComboBox.SelectedIndex = (int)existingProject.Priority;

            Project = existingProject;
        }
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select Project Directory",
            CheckFileExists = false,
            CheckPathExists = true,
            FileName = "Select Folder"
        };

        if (dialog.ShowDialog() == true)
        {
            var path = System.IO.Path.GetDirectoryName(dialog.FileName);
            if (!string.IsNullOrEmpty(path))
            {
                LocalCodePathTextBox.Text = path;
            }
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Project name is required.", "Validation Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Create or update project
        if (Project == null)
        {
            Project = new Project();
        }

        Project.Name = NameTextBox.Text.Trim();
        Project.Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
            ? null : DescriptionTextBox.Text.Trim();
        Project.RepositoryUrl = string.IsNullOrWhiteSpace(RepositoryUrlTextBox.Text)
            ? null : RepositoryUrlTextBox.Text.Trim();
        Project.LocalCodePath = string.IsNullOrWhiteSpace(LocalCodePathTextBox.Text)
            ? null : LocalCodePathTextBox.Text.Trim();

        // Team
        var selectedTeam = TeamComboBox.SelectedItem as ComboBoxItem;
        Project.TeamName = selectedTeam?.Content.ToString();

        // Status
        Project.Status = (ProjectStatus)(StatusComboBox.SelectedIndex);

        // Priority
        Project.Priority = (ProjectPriority)(PriorityComboBox.SelectedIndex);

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
