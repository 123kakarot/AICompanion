using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using AICompanion.App.ViewModels;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;

namespace AICompanion.Tests.ViewModels;

public class MainWindowViewModelTests
{
    private readonly Mock<ICompanionStateService> _mockStateService = new();
    private readonly Mock<ITaskService> _mockTaskService = new();
    private readonly Mock<IClaudeService> _mockClaudeService = new();
    private readonly Mock<IGeminiService> _mockGeminiService = new();
    private readonly Mock<IQaService> _mockQaService = new();
    private readonly TaskListViewModel _taskListVm;
    private readonly Mock<IConfiguration> _mockConfiguration = new();
    private readonly Mock<ILogger<MainWindowViewModel>> _mockLogger = new();
    private readonly Mock<IEnhancedVoiceService> _mockVoiceService = new();
    private readonly MainWindowViewModel _viewModel;

    public MainWindowViewModelTests()
    {
        // Setup mocks
        _mockStateService.Setup(s => s.CurrentStatus).Returns(CompanionStatus.Resting);
        _mockStateService.Setup(s => s.GetScheduleConfig()).Returns(new ScheduleConfiguration());
        _mockTaskService.Setup(s => s.GetStatisticsAsync())
            .ReturnsAsync(new TaskStatistics(10, 5, 2, 3, 15));

        // Create real TaskListViewModel with mocked service
        var mockTaskListLogger = new Mock<ILogger<TaskListViewModel>>();
        _taskListVm = new TaskListViewModel(
            _mockTaskService.Object,
            mockTaskListLogger.Object);

        // Setup voice service mock
        _mockVoiceService.Setup(v => v.DetectLanguage(It.IsAny<string>())).Returns("en-US");
        _mockVoiceService.Setup(v => v.IsAvailable).Returns(true);

        _viewModel = new MainWindowViewModel(
            _mockStateService.Object,
            _mockTaskService.Object,
            _mockClaudeService.Object,
            _mockGeminiService.Object,
            _mockQaService.Object,
            _taskListVm,
            _mockConfiguration.Object,
            _mockLogger.Object,
            _mockVoiceService.Object);
    }

    [Fact]
    public void Constructor_ShouldSetDefaultTitle()
    {
        // Assert
        _viewModel.Title.Should().Be("AICompanion");
    }

    [Fact]
    public void Constructor_ShouldSetDefaultStatusMessage()
    {
        // Assert
        _viewModel.StatusMessage.Should().Be("Ready");
    }

    [Fact]
    public void Constructor_ShouldSetInitialStatusFromService()
    {
        // Assert
        _viewModel.StatusText.Should().Be("Resting");
    }

    [Fact]
    public void Title_WhenSet_ShouldRaisePropertyChanged()
    {
        // Arrange
        var raised = false;
        _viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(MainWindowViewModel.Title))
                raised = true;
        };

        // Act
        _viewModel.Title = "New Title";

        // Assert
        raised.Should().BeTrue();
        _viewModel.Title.Should().Be("New Title");
    }

    [Fact]
    public void IsBusy_WhenSet_ShouldRaisePropertyChanged()
    {
        // Arrange
        var raised = false;
        _viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(MainWindowViewModel.IsBusy))
                raised = true;
        };

        // Act
        _viewModel.IsBusy = true;

        // Assert
        raised.Should().BeTrue();
        _viewModel.IsBusy.Should().BeTrue();
    }

    [Fact]
    public void StatusColor_WhenAwake_ShouldBeGreen()
    {
        // Arrange
        _mockStateService.Setup(s => s.CurrentStatus).Returns(CompanionStatus.Awake);

        // Create new viewmodel to get updated status
        var mockTaskListLogger = new Mock<ILogger<TaskListViewModel>>();
        var taskListVm = new TaskListViewModel(_mockTaskService.Object, mockTaskListLogger.Object);
        var vm = new MainWindowViewModel(
            _mockStateService.Object,
            _mockTaskService.Object,
            _mockClaudeService.Object,
            _mockGeminiService.Object,
            _mockQaService.Object,
            taskListVm,
            _mockConfiguration.Object,
            _mockLogger.Object,
            _mockVoiceService.Object);

        // Assert
        vm.StatusText.Should().Be("Awake");
        vm.StatusColor.Should().Be("#4CAF50");
    }

    [Fact]
    public void StatusColor_WhenResting_ShouldBeGray()
    {
        // Assert
        _viewModel.StatusText.Should().Be("Resting");
        _viewModel.StatusColor.Should().Be("#808080");
    }

    [Fact]
    public void ToggleSettings_ShouldToggleVisibility()
    {
        // Assert initial state
        _viewModel.IsSettingsVisible.Should().BeFalse();

        // Act
        _viewModel.ToggleSettingsCommand.Execute(null);

        // Assert
        _viewModel.IsSettingsVisible.Should().BeTrue();

        // Act again
        _viewModel.ToggleSettingsCommand.Execute(null);

        // Assert
        _viewModel.IsSettingsVisible.Should().BeFalse();
    }

    [Fact]
    public async Task InitializeAsync_ShouldLoadStatistics()
    {
        // Arrange - Setup task service to return tasks
        var tasks = new List<App.Models.TaskItem>();
        for (int i = 0; i < 50; i++)
        {
            tasks.Add(new App.Models.TaskItem
            {
                Id = i + 1,
                Title = $"Task {i + 1}",
                Status = App.Models.Enums.TaskItemStatus.InProgress
            });
        }

        _mockTaskService.Setup(s => s.GetTasksAsync(It.IsAny<App.Models.Dtos.TaskFilter>()))
            .ReturnsAsync(tasks);
        _mockTaskService.Setup(s => s.GetStatisticsAsync())
            .ReturnsAsync(new TaskStatistics(50, 50, 10, 0, 50));

        // Act
        await _viewModel.InitializeAsync();

        // Assert
        _viewModel.PendingTaskCount.Should().Be(50);
        _viewModel.OverdueTaskCount.Should().Be(10);
    }

    [Fact]
    public async Task RefreshTasksAsync_ShouldUpdateCounts()
    {
        // Arrange - Setup task service to return tasks
        var tasks = new List<App.Models.TaskItem>();
        for (int i = 0; i < 8; i++)
        {
            tasks.Add(new App.Models.TaskItem
            {
                Id = i + 1,
                Title = $"Task {i + 1}",
                Status = App.Models.Enums.TaskItemStatus.InProgress
            });
        }

        _mockTaskService.Setup(s => s.GetTasksAsync(It.IsAny<App.Models.Dtos.TaskFilter>()))
            .ReturnsAsync(tasks);
        _mockTaskService.Setup(s => s.GetStatisticsAsync())
            .ReturnsAsync(new TaskStatistics(8, 8, 3, 0, 8));

        // Act
        await _viewModel.RefreshTasksCommand.ExecuteAsync(null);

        // Assert
        _viewModel.PendingTaskCount.Should().Be(8);
        _viewModel.OverdueTaskCount.Should().Be(3);
    }
}
