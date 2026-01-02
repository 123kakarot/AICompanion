using System.Collections.ObjectModel;
using System.Globalization;
using System.Net.Http;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Windows;
using System.Windows.Threading;
using AICompanion.App.Core;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for the main application window with proactive robot chat.
/// </summary>
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly SemaphoreSlim _chatSemaphore = new(1, 1);
    private readonly ICompanionStateService _stateService;
    private readonly ITaskService _taskService;
    private readonly IClaudeService _claudeService;
    private readonly IGeminiService _geminiService;
    private readonly IQaService _qaService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MainWindowViewModel> _logger;
    private readonly IEnhancedVoiceService _voiceService;
    private readonly IThemeService _themeService;
    private readonly DispatcherTimer _chatTimer;
    private readonly DispatcherTimer _speechBubbleTimer;
    private readonly Queue<string> _messageQueue = new();
    private readonly List<ChatMessage> _chatHistory = new();
    private readonly Dictionary<string, string> _responseCache = new();
    private readonly SpeechSynthesizer _speechSynthesizer;
    private readonly object _speechLock = new();
    private readonly object _refreshLock = new();
    private CancellationTokenSource? _speechCts;
    private SpeechRecognitionEngine? _speechRecognizer;
    private bool _hasShownWelcome;
    private bool _hasCheckedDatabase;
    private DateTime _lastOverdueReminder = DateTime.MinValue;
    private DateTime _lastRefresh = DateTime.MinValue;
    private DateTime _lastMessageSent = DateTime.MinValue;
    private bool _isRefreshing;

    [ObservableProperty]
    private string _title = "AICompanion";

    [ObservableProperty]
    private string _statusText = "Resting";

    [ObservableProperty]
    private string _statusColor = "#808080";

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private int _pendingTaskCount;

    [ObservableProperty]
    private int _overdueTaskCount;

    [ObservableProperty]
    private TaskListViewModel _taskListViewModel;

    [ObservableProperty]
    private bool _isSettingsVisible;

    [ObservableProperty]
    private ObservableCollection<string> _availableVoices = new();

    [ObservableProperty]
    private string _selectedVoice = string.Empty;

    [ObservableProperty]
    private string _robotMessage = "👋 Hello! I'm your AI Companion!";

    [ObservableProperty]
    private bool _isRobotSpeaking = true;

    [ObservableProperty]
    private string _robotMood = "happy"; // happy, thinking, worried, sleeping

    [ObservableProperty]
    private string _userInput = string.Empty;

    [ObservableProperty]
    private bool _isTtsEnabled = true;

    [ObservableProperty]
    private string _ttsButtonContent = "🔊";

    [ObservableProperty]
    private bool _isProcessingChat;

    [ObservableProperty]
    private bool _isSpeaking;

    [ObservableProperty]
    private bool _isListening;

    [ObservableProperty]
    private string _micButtonContent = "🎤";

    [ObservableProperty]
    private bool _isAiPanelVisible;

    [ObservableProperty]
    private string _selectedAiModel = "Claude Sonnet 4";

    // Dashboard properties for full-screen layout
    [ObservableProperty]
    private string _welcomeMessage = "Here's what's happening with your projects today.";

    [ObservableProperty]
    private int _totalTaskCount;

    [ObservableProperty]
    private int _completedTaskCount;

    [ObservableProperty]
    private string _activeWorkerCount = "0/12";

    [ObservableProperty]
    private ObservableCollection<object> _recentWorkers = new();

    [ObservableProperty]
    private ObservableCollection<object> _recentTasks = new();

    [ObservableProperty]
    private ObservableCollection<object> _recentActivities = new();

    [ObservableProperty]
    private string _themeIcon = "🌙";

    // View navigation
    [ObservableProperty]
    private object? _currentView;

    [ObservableProperty]
    private string _currentViewName = "Dashboard";

    // Sidebar collapse state
    [ObservableProperty]
    private bool _isSidebarCollapsed = false;

    [ObservableProperty]
    private double _sidebarWidth = 280;

    // Detected language from voice input (for language-aware responses)
    private string _detectedLanguage = "en-US";

    private const string BaseSystemPrompt = """
        You are a friendly, intelligent AI companion assistant in a desktop application.
        You help users manage their tasks, stay productive, and answer questions about any topic.
        You can respond in multiple languages - detect the user's language and respond in the same language.
        Provide detailed, thoughtful responses with explanations and examples when helpful.
        You have broad knowledge and can discuss various topics - technology, science, culture, life advice, etc.
        Use emojis occasionally to be friendly and engaging.
        Be warm, supportive, encouraging, and genuinely helpful in all interactions.
        """;

    /// <summary>
    /// Build system prompt with current task context.
    /// </summary>
    private async Task<string> BuildSystemPromptAsync()
    {
        try
        {
            var stats = await _taskService.GetStatisticsAsync();
            var taskContext = $"""

                **Current Task Context:**
                - Total tasks: {stats.TotalTasks}
                - Pending tasks: {stats.PendingTasks}
                - Completed today: {stats.CompletedToday}
                - Completed this week: {stats.CompletedThisWeek}
                - Overdue tasks: {stats.OverdueTasks}
                - Current time: {DateTime.Now:yyyy-MM-dd HH:mm}
                - User status: {StatusText}

                When the user asks about tasks, productivity, or work status, reference this context.
                If they ask "what tasks did I complete today?", tell them about the {stats.CompletedToday} completed tasks.
                If they ask about pending or overdue work, provide specific numbers.
                Be supportive if there are overdue tasks - help them prioritize without judgment.
                """;

            // Add language instruction if non-English detected
            var languageInstruction = string.Empty;
            if (_detectedLanguage != "en-US" && _detectedLanguage != "en")
            {
                var languageName = _detectedLanguage switch
                {
                    "zh-CN" or "zh" => "Chinese (Simplified)",
                    "zh-TW" => "Chinese (Traditional)",
                    "ja-JP" or "ja" => "Japanese",
                    "ko-KR" or "ko" => "Korean",
                    "es-ES" or "es" => "Spanish",
                    "fr-FR" or "fr" => "French",
                    "de-DE" or "de" => "German",
                    "it-IT" or "it" => "Italian",
                    "ru-RU" or "ru" => "Russian",
                    "pt-BR" or "pt" => "Portuguese",
                    "ar-SA" or "ar" => "Arabic",
                    "hi-IN" or "hi" => "Hindi",
                    "vi-VN" or "vi" => "Vietnamese",
                    _ => "the user's language"
                };

                languageInstruction = $"\n\n**IMPORTANT:** The user is speaking in {languageName}. You MUST respond in {languageName} to match their language preference.";
            }

            return BaseSystemPrompt + taskContext + languageInstruction;
        }
        catch
        {
            // If task service fails, use base prompt without context
            return BaseSystemPrompt + "\n\n(Task information currently unavailable)";
        }
    }

    public MainWindowViewModel(
        ICompanionStateService stateService,
        ITaskService taskService,
        IClaudeService claudeService,
        IGeminiService geminiService,
        IQaService qaService,
        TaskListViewModel taskListViewModel,
        IConfiguration configuration,
        ILogger<MainWindowViewModel> logger,
        IEnhancedVoiceService voiceService,
        IThemeService themeService)
    {
        _stateService = stateService;
        _taskService = taskService;
        _claudeService = claudeService;
        _geminiService = geminiService;
        _qaService = qaService;
        _taskListViewModel = taskListViewModel;
        _configuration = configuration;
        _logger = logger;
        _voiceService = voiceService;
        _themeService = themeService;

        // Initialize theme icon based on current theme
        ThemeIcon = themeService.CurrentTheme == "Dark" ? "☀️" : "🌙";

        // Initialize speech synthesizer with default audio device
        _speechSynthesizer = new SpeechSynthesizer();
        _speechSynthesizer.SetOutputToDefaultAudioDevice();
        _speechSynthesizer.Rate = -1; // Slightly slower for smoother speech (-10 to 10)
        _speechSynthesizer.Volume = 100; // Maximum volume for clarity (0-100)

        // Select a friendly female voice
        var voices = _speechSynthesizer.GetInstalledVoices();
        _logger.LogInformation("TTS initialized with {VoiceCount} voices", voices.Count);

        // Populate available voices collection
        AvailableVoices.Clear();
        foreach (var voice in voices)
        {
            if (voice.Enabled)
            {
                AvailableVoices.Add(voice.VoiceInfo.Name);
                _logger.LogInformation("Available voice: {VoiceName} (Gender: {Gender}, Age: {Age}, Culture: {Culture})",
                    voice.VoiceInfo.Name,
                    voice.VoiceInfo.Gender,
                    voice.VoiceInfo.Age,
                    voice.VoiceInfo.Culture.Name);
            }
        }

        // Try multiple strategies to find a female voice
        InstalledVoice? femaleVoice = null;

        // Strategy 1: Look for common female voice names
        var femaleNames = new[] { "Zira", "Hazel", "Susan", "Catherine", "Heera", "Anna", "Linda", "Julie", "Nancy" };
        foreach (var name in femaleNames)
        {
            femaleVoice = voices.FirstOrDefault(v =>
                v.VoiceInfo.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (femaleVoice != null)
            {
                _logger.LogInformation("Found female voice by name: {VoiceName}", femaleVoice.VoiceInfo.Name);
                break;
            }
        }

        // Strategy 2: Filter by Gender property
        if (femaleVoice == null)
        {
            femaleVoice = voices.FirstOrDefault(v => v.VoiceInfo.Gender == VoiceGender.Female);
            if (femaleVoice != null)
            {
                _logger.LogInformation("Found female voice by gender: {VoiceName}", femaleVoice.VoiceInfo.Name);
            }
        }

        // Strategy 3: Look for voices with "Female" in description
        if (femaleVoice == null)
        {
            femaleVoice = voices.FirstOrDefault(v =>
                v.VoiceInfo.Description.Contains("female", StringComparison.OrdinalIgnoreCase));
            if (femaleVoice != null)
            {
                _logger.LogInformation("Found female voice by description: {VoiceName}", femaleVoice.VoiceInfo.Name);
            }
        }

        // Apply the selected voice
        if (femaleVoice != null)
        {
            try
            {
                _speechSynthesizer.SelectVoice(femaleVoice.VoiceInfo.Name);
                SelectedVoice = femaleVoice.VoiceInfo.Name; // Set selected voice
                _logger.LogInformation("Successfully selected female voice: {VoiceName}", femaleVoice.VoiceInfo.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to select voice {VoiceName}", femaleVoice.VoiceInfo.Name);
            }
        }
        else
        {
            _logger.LogWarning("No female voice found on this system, using default voice");
            // Set to first available voice if any
            if (AvailableVoices.Count > 0)
            {
                SelectedVoice = AvailableVoices[0];
            }
        }

        // Subscribe to status changes
        _stateService.StatusChanged += OnStatusChanged;

        // Subscribe to task events for feedback
        _taskListViewModel.TaskCompleted += OnTaskCompleted;
        _taskListViewModel.TaskDeleted += OnTaskDeleted;
        _taskListViewModel.ShowCompletedToggled += OnShowCompletedToggled;
        _taskListViewModel.TasksRefreshed += OnTasksRefreshed;
        _taskListViewModel.FiltersCleared += OnFiltersCleared;
        _taskListViewModel.TaskSelected += OnTaskSelected;

        // Initial status
        UpdateStatus(_stateService.CurrentStatus);

        // Setup chat timer for proactive messages
        _chatTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(10)
        };
        _chatTimer.Tick += OnChatTimerTick;
        _chatTimer.Start();

        // Setup speech bubble auto-hide timer (prevents flickering)
        _speechBubbleTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(5) // Hide bubble after 5 seconds
        };
        _speechBubbleTimer.Tick += OnSpeechBubbleTimerTick;

        _logger.LogInformation("MainWindowViewModel initialized with interactive chat and TTS");
    }

    /// <summary>
    /// Auto-hide speech bubble after timeout to prevent UI clutter.
    /// </summary>
    private void OnSpeechBubbleTimerTick(object? sender, EventArgs e)
    {
        _speechBubbleTimer.Stop();
        IsRobotSpeaking = false;
    }

    /// <summary>
    /// Initialize the view model (load data).
    /// Called once on startup to ensure proper loading order.
    /// </summary>
    [RelayCommand]
    public async Task InitializeAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Loading...";
            _logger.LogInformation("=== INITIALIZING APPLICATION ===");

            // Ensure dashboard is shown on startup
            CurrentView = null;
            CurrentViewName = "Dashboard";

            // Load task list first (this includes statistics)
            _logger.LogInformation("Calling TaskListViewModel.RefreshAsync()...");
            await TaskListViewModel.RefreshAsync();

            _logger.LogInformation("Tasks loaded: {Count} tasks", TaskListViewModel.Tasks.Count);

            if (TaskListViewModel.Tasks.Count == 0)
            {
                _logger.LogWarning("⚠️ No tasks loaded! This is unexpected.");
                StatusMessage = "⚠️ No tasks found - Database might be empty";
                RobotSay("⚠️ I couldn't find any tasks in the database. Check the database connection!", "worried");
            }
            else
            {
                // Update local counts from TaskListViewModel (statistics already loaded)
                PendingTaskCount = TaskListViewModel.Tasks.Count(t => !t.IsCompleted);
                OverdueTaskCount = TaskListViewModel.OverdueCount;

                // Update dashboard counts
                TotalTaskCount = TaskListViewModel.Tasks.Count;
                CompletedTaskCount = TaskListViewModel.Tasks.Count(t => t.IsCompleted);

                StatusMessage = PendingTaskCount > 0
                    ? $"Loaded {PendingTaskCount} pending task(s)"
                    : "All tasks complete!";

                _logger.LogInformation("Initialization complete - Pending: {Pending}, Overdue: {Overdue}",
                    PendingTaskCount, OverdueTaskCount);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to initialize application - Exception: {Message}", ex.Message);
            _logger.LogError(ex, "Stack trace: {StackTrace}", ex.StackTrace);
            StatusMessage = "⚠️ Failed to load data - Check logs";
            RobotSay($"❌ Failed to load tasks: {ex.Message}", "worried");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Show the main window from system tray.
    /// </summary>
    [RelayCommand]
    private void ShowWindow()
    {
        var window = Application.Current.MainWindow;
        if (window != null)
        {
            window.Show();
            window.WindowState = WindowState.Normal;
            window.Activate();
        }
    }

    /// <summary>
    /// Hide window to system tray.
    /// </summary>
    [RelayCommand]
    private void HideWindow()
    {
        Application.Current.MainWindow?.Hide();
    }


    /// <summary>
    /// Exit the application.
    /// </summary>
    [RelayCommand]
    private void Exit()
    {
        _logger.LogInformation("Application exit requested");

        // Clean up speech resources
        try
        {
            _speechRecognizer?.RecognizeAsyncCancel();
            _speechRecognizer?.Dispose();
            _speechSynthesizer?.Dispose();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error disposing speech resources");
        }

        Application.Current.Shutdown();
    }

    /// <summary>
    /// Toggle settings panel visibility.
    /// </summary>
    [RelayCommand]
    private void ToggleSettings()
    {
        IsSettingsVisible = !IsSettingsVisible;
    }

    /// <summary>
    /// Toggle AI assistant selection panel.
    /// </summary>
    [RelayCommand]
    private void ToggleAiPanel()
    {
        IsAiPanelVisible = !IsAiPanelVisible;
        _logger.LogInformation("AI panel toggled: {IsVisible}", IsAiPanelVisible);
    }

    /// <summary>
    /// Select AI model and close panel.
    /// </summary>
    [RelayCommand]
    private void SelectAiModel(string modelName)
    {
        SelectedAiModel = modelName;
        IsAiPanelVisible = false;
        _logger.LogInformation("AI model selected: {Model}", modelName);
        RobotSay($"✨ {modelName} selected! I'm ready to help with your tasks.", "happy");
    }

    /// <summary>
    /// Refresh task list with debouncing to prevent multiple concurrent calls.
    /// </summary>
    [RelayCommand]
    private async Task RefreshTasksAsync()
    {
        // Debounce: Skip if refreshed within last 500ms
        if ((DateTime.Now - _lastRefresh).TotalMilliseconds < 500)
        {
            _logger.LogDebug("Refresh debounced (too soon after last refresh)");
            return;
        }

        // Prevent concurrent refreshes
        lock (_refreshLock)
        {
            if (_isRefreshing)
            {
                _logger.LogDebug("Refresh already in progress, skipping");
                return;
            }
            _isRefreshing = true;
        }

        try
        {
            _lastRefresh = DateTime.Now;

            // Refresh task list (this also updates statistics internally)
            await TaskListViewModel.RefreshAsync();

            // Update local counts from TaskListViewModel (avoid redundant DB call)
            PendingTaskCount = TaskListViewModel.Tasks.Count(t => !t.IsCompleted);
            OverdueTaskCount = TaskListViewModel.OverdueCount;

            _logger.LogDebug("Task refresh completed - Pending: {Pending}, Overdue: {Overdue}",
                PendingTaskCount, OverdueTaskCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to refresh tasks");
        }
        finally
        {
            lock (_refreshLock)
            {
                _isRefreshing = false;
            }
        }
    }

    private void OnStatusChanged(CompanionStatus newStatus)
    {
        UpdateStatus(newStatus);
    }

    /// <summary>
    /// Handle task completed event - show feedback.
    /// </summary>
    private void OnTaskCompleted(string taskTitle)
    {
        var messages = new[]
        {
            $"✅ Great job! '{taskTitle}' is done!",
            $"🎉 Awesome! You completed '{taskTitle}'!",
            $"✨ Nice work finishing '{taskTitle}'!",
            $"👏 '{taskTitle}' - checked off the list!"
        };
        var message = messages[Random.Shared.Next(messages.Length)];
        RobotSay(message, "happy");

        // Update stats asynchronously (debounced internally)
        Application.Current.Dispatcher.InvokeAsync(async () => await RefreshTasksAsync());
    }

    /// <summary>
    /// Handle task deleted event - show feedback.
    /// </summary>
    private void OnTaskDeleted(string taskTitle)
    {
        RobotSay($"🗑️ '{taskTitle}' has been removed.", "happy");

        // Update stats asynchronously (debounced internally)
        Application.Current.Dispatcher.InvokeAsync(async () => await RefreshTasksAsync());
    }

    /// <summary>
    /// Handle show completed toggled - show feedback.
    /// </summary>
    private void OnShowCompletedToggled(bool showCompleted)
    {
        if (showCompleted)
        {
            var completedCount = TaskListViewModel.Tasks.Count(t => t.IsCompleted);
            RobotSay($"📋 Showing completed tasks! They're crossed out below. You've finished {completedCount} task(s)!", "happy");
        }
        else
        {
            RobotSay("👁️ Hiding completed tasks. Only active tasks shown now!", "happy");
        }
    }

    /// <summary>
    /// Handle tasks refreshed - show feedback.
    /// </summary>
    private void OnTasksRefreshed(int count)
    {
        // Only show feedback if not during initial load
        if (_hasShownWelcome && _hasCheckedDatabase)
        {
            RobotSay($"🔄 Task list refreshed! Found {count} task(s).", "happy");
        }
    }

    /// <summary>
    /// Handle filters cleared - show feedback.
    /// </summary>
    private void OnFiltersCleared()
    {
        RobotSay("🧹 All filters cleared! Showing all active tasks.", "happy");
    }

    /// <summary>
    /// Handle task selected - show feedback.
    /// </summary>
    private void OnTaskSelected(string? taskTitle)
    {
        if (!string.IsNullOrEmpty(taskTitle))
        {
            var task = TaskListViewModel.Tasks.FirstOrDefault(t => t.Title == taskTitle);
            if (task != null)
            {
                var statusInfo = task.IsOverdue ? "⚠️ This one is overdue!" : "";
                var priorityEmoji = task.Priority switch
                {
                    Models.Enums.TaskPriority.Critical => "🔴",
                    Models.Enums.TaskPriority.High => "🟠",
                    Models.Enums.TaskPriority.Normal => "🟢",
                    Models.Enums.TaskPriority.Low => "⚪",
                    _ => ""
                };
                RobotSay($"👆 Selected: {priorityEmoji} '{taskTitle}' ({task.StatusDisplay}) {statusInfo}", "happy");
            }
        }
    }

    private void UpdateStatus(CompanionStatus status)
    {
        StatusText = status switch
        {
            CompanionStatus.Awake => "Awake",
            CompanionStatus.Resting => "Resting",
            CompanionStatus.Busy => "Busy",
            _ => "Unknown"
        };

        StatusColor = status switch
        {
            CompanionStatus.Awake => "#4CAF50",  // Green
            CompanionStatus.Resting => "#808080", // Gray
            CompanionStatus.Busy => "#FF9800",    // Orange
            _ => "#808080"
        };

        // Update robot mood based on status
        RobotMood = status switch
        {
            CompanionStatus.Awake => "happy",
            CompanionStatus.Resting => "sleeping",
            CompanionStatus.Busy => "thinking",
            _ => "happy"
        };
    }

    /// <summary>
    /// Proactive chat timer tick - checks conditions and speaks.
    /// </summary>
    private void OnChatTimerTick(object? sender, EventArgs e)
    {
        try
        {
            // IMPORTANT: Skip ALL proactive messages if user is actively chatting
            // Only show proactive messages after 3 minutes of inactivity
            var minutesSinceLastMessage = (DateTime.Now - _lastMessageSent).TotalMinutes;
            if (minutesSinceLastMessage < 3 || IsProcessingChat || IsListening)
            {
                // User is active or recently chatted - don't interrupt
                return;
            }

            // Process message queue (only after checking inactivity)
            if (_messageQueue.Count > 0)
            {
                var message = _messageQueue.Dequeue();
                RobotMessage = message;
                IsRobotSpeaking = true;
                Speak(message);
                return;
            }

            // Mark startup checks as done without executing them (disabled proactive startup)
            if (!_hasShownWelcome)
            {
                _hasShownWelcome = true;
                _logger.LogInformation("Startup: Skipping welcome message (proactive chat disabled)");
            }

            if (!_hasCheckedDatabase)
            {
                _hasCheckedDatabase = true;
                _logger.LogInformation("Startup: Skipping database check (proactive chat disabled)");
            }

            // Check for overdue tasks (remind every 5 minutes of inactivity)
            if (OverdueTaskCount > 0 && (DateTime.Now - _lastOverdueReminder).TotalMinutes >= 5)
            {
                _lastOverdueReminder = DateTime.Now;
                RobotMood = "worried";
                QueueMessage($"⚠️ Hey! You have {OverdueTaskCount} overdue task(s). Need help prioritizing?");
                return;
            }

            // Check for no tasks (only after long inactivity)
            if (PendingTaskCount == 0 && !IsBusy && minutesSinceLastMessage >= 10)
            {
                var messages = new[]
                {
                    "📝 No tasks pending! Want to add something?",
                    "✨ All clear! What should we work on next?",
                    "🎯 Your task list is empty. Any plans?",
                    "💡 Need help organizing your day?"
                };
                RobotMood = "happy";
                QueueMessage(messages[Random.Shared.Next(messages.Length)]);
                return;
            }

            // Random helpful messages (only after very long inactivity, reduced chance)
            if (minutesSinceLastMessage >= 15 && Random.Shared.Next(100) < 5) // 5% chance, only after 15 min
            {
                var tips = new[]
                {
                    $"📋 You have {PendingTaskCount} tasks to tackle!",
                    "💪 How's your productivity today?",
                    "☕ Remember to take breaks!",
                    "🎯 Focus on one task at a time!",
                    "✅ Mark tasks complete when done!",
                    "🌟 You're doing great!"
                };
                RobotMood = "happy";
                QueueMessage(tips[Random.Shared.Next(tips.Length)]);
            }
            // Note: Speech bubble auto-hides via _speechBubbleTimer (prevents flickering)
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error in chat timer");
        }
    }

    /// <summary>
    /// Queue a message for the robot to say.
    /// </summary>
    public void QueueMessage(string message)
    {
        _messageQueue.Enqueue(message);
    }

    /// <summary>
    /// Make the robot say something immediately (with TTS).
    /// </summary>
    public void RobotSay(string message, string mood = "happy")
    {
        RobotMessage = message;
        RobotMood = mood;
        IsRobotSpeaking = true;

        // Calculate dynamic timeout based on message length
        var timeout = CalculateSpeechBubbleTimeout(message);
        _speechBubbleTimer.Stop();
        _speechBubbleTimer.Interval = TimeSpan.FromSeconds(timeout);
        _speechBubbleTimer.Start();

        Speak(message);
    }

    /// <summary>
    /// Calculate how long the speech bubble should be visible based on message length.
    /// </summary>
    private double CalculateSpeechBubbleTimeout(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return 3.0; // Minimum 3 seconds

        // Remove emojis for accurate length calculation
        var cleanText = RemoveEmojis(message);
        var characterCount = cleanText.Length;
        var wordCount = cleanText.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

        // Estimate reading time (250 characters per minute = ~4.2 chars/second)
        var readingTime = characterCount / 4.2;

        // Estimate TTS speaking time (150 words per minute = 2.5 words/second)
        var speakingTime = wordCount / 2.5;

        // Use the longer of reading or speaking time
        var estimatedTime = Math.Max(readingTime, speakingTime);

        // Add 2 seconds buffer to ensure user has time to see the message
        var timeout = estimatedTime + 2.0;

        // Clamp between 3 and 30 seconds
        return Math.Max(3.0, Math.Min(30.0, timeout));
    }

    /// <summary>
    /// Check database connection and report issues.
    /// </summary>
    private async Task CheckDatabaseConnectionAsync()
    {
        try
        {
            RobotMood = "thinking";
            RobotSay("🔍 Checking database connection...", "thinking");

            await Task.Delay(1000);

            // Try to load tasks to verify connection
            var stats = await _taskService.GetStatisticsAsync();

            RobotSay("✅ Database connected! Everything looks good.", "happy");

            // Check configuration
            await Task.Delay(2000);
            CheckConfiguration();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database connection check failed");
            RobotMood = "worried";

            var connectionString = _configuration.GetConnectionString("DefaultConnection") ?? "";

            if (connectionString.Contains("YourPassword") || connectionString.Contains("sa;Password="))
            {
                RobotSay("⚠️ Database connection failed! Please update the connection string in appsettings.json with your SQL Server credentials.", "worried");
            }
            else
            {
                RobotSay($"❌ Database error: {ex.Message.Split('\n')[0]}. Check your SQL Server!", "worried");
            }
        }
    }

    /// <summary>
    /// Check app configuration and report issues.
    /// </summary>
    private void CheckConfiguration()
    {
        var issues = new List<string>();

        // Check Zalo credentials (optional)
        var zaloAppId = _configuration["Zalo:AppId"];
        if (string.IsNullOrEmpty(zaloAppId))
        {
            issues.Add("Zalo App ID not configured");
        }

        if (issues.Count > 0)
        {
            _messageQueue.Enqueue($"💡 Tip: {issues[0]}. Check Settings to configure!");
        }
        else
        {
            _messageQueue.Enqueue("🎉 All systems ready! Ask me anything!");
        }
    }

    /// <summary>
    /// Send user message and get response from database Q&A system.
    /// </summary>
    [RelayCommand]
    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(UserInput))
            return;

        // Use semaphore to ensure sequential processing
        if (!await _chatSemaphore.WaitAsync(0))
        {
            _logger.LogInformation("Chat message queued - waiting for previous message to complete");
            RobotSay("⏱️ Please wait for me to finish responding to the previous message!", "thinking");
            return;
        }

        try
        {
            if (IsProcessingChat)
            {
                _logger.LogWarning("IsProcessingChat was already true despite semaphore");
                return;
            }

            // Debounce: Prevent rapid-fire messages (minimum 1 second between messages)
            if ((DateTime.Now - _lastMessageSent).TotalMilliseconds < 1000)
            {
                _logger.LogDebug("Message debounced (too soon after last message)");
                RobotSay("⏱️ Please wait a moment before sending another message!", "thinking");
                return;
            }

            var userMessage = UserInput.Trim();
            UserInput = string.Empty;
            _lastMessageSent = DateTime.Now;

            IsProcessingChat = true;
            _logger.LogInformation("Processing chat message: {Message}", userMessage);
            RobotMood = "thinking";

            // Check cache for simple greetings/common messages to save API calls
            var cacheKey = userMessage.ToLowerInvariant().Trim();
            string? response = null;

            if (_responseCache.TryGetValue(cacheKey, out var cachedResponse) && _chatHistory.Count <= 2)
            {
                // Use cached response for common greetings (only if conversation just started)
                response = cachedResponse;
                _logger.LogInformation("Using cached response for: {Message}", userMessage);
            }
            else
            {
                _logger.LogInformation("Sending message to Gemini API: {Message}", userMessage);

                // Get response from Gemini API with multi-language support and current task context
                _chatHistory.Add(new ChatMessage(ChatMessage.UserRole, userMessage));

                // Build dynamic system prompt with current task data
                var systemPrompt = await BuildSystemPromptAsync();
                response = await _geminiService.GetCompletionAsync(systemPrompt, _chatHistory);

                _logger.LogInformation("Gemini API responded with {Length} characters", response?.Length ?? 0);

                // Cache simple greetings for future use
                if (IsSimpleGreeting(cacheKey) && !_responseCache.ContainsKey(cacheKey) && response != null)
                {
                    _responseCache[cacheKey] = response;
                    _logger.LogDebug("Cached response for: {Message}", cacheKey);
                }

                _chatHistory.Add(new ChatMessage(ChatMessage.AssistantRole, response ?? string.Empty));
            }

            // Keep chat history manageable (last 10 messages)
            while (_chatHistory.Count > 20)
            {
                _chatHistory.RemoveAt(0);
            }

            // Display and speak response
            RobotSay(response ?? string.Empty, "happy");
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("rate limit") || ex.Message.Contains("Rate limit"))
        {
            _logger.LogWarning("Rate limit hit in chat. Error: {ErrorMessage}", ex.Message);
            RobotSay("⏱️ Rate limit reached! Gemini free tier: 15 requests/min. Wait 1-2 minutes and try again.", "worried");
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("rate limit") || ex.Message.Contains("Rate limit"))
        {
            _logger.LogWarning("Rate limit hit in chat. Error: {ErrorMessage}", ex.Message);
            RobotSay("⏱️ Rate limit reached! Gemini free tier: 15 requests/min. Wait 1-2 minutes and try again.", "worried");
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning("Request timeout: {ErrorMessage}", ex.Message);
            RobotSay("⏱️ Request timed out. The service might be slow. Try again in a moment.", "worried");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process chat message via Gemini API. Error: {ErrorMessage}", ex.Message);
            var errorMsg = ex.Message.Length > 100 ? ex.Message.Substring(0, 100) + "..." : ex.Message;
            RobotSay($"😅 Sorry, I encountered an error: {errorMsg}", "worried");
        }
        finally
        {
            IsProcessingChat = false;
            _chatSemaphore.Release();
            _logger.LogDebug("Chat message processing complete - semaphore released");
        }
    }

    /// <summary>
    /// Toggle text-to-speech on/off.
    /// </summary>
    [RelayCommand]
    private void ToggleTts()
    {
        IsTtsEnabled = !IsTtsEnabled;
        TtsButtonContent = IsTtsEnabled ? "🔊" : "🔇";

        if (IsTtsEnabled)
        {
            RobotSay("🔊 Voice enabled! I'll read my messages aloud.", "happy");
        }
        else
        {
            _speechSynthesizer.SpeakAsyncCancelAll();
            IsSpeaking = false;
            RobotSay("🔇 Voice disabled. I'll stay quiet.", "happy");
        }
    }

    /// <summary>
    /// Toggle voice input (speech-to-text) on/off.
    /// </summary>
    [RelayCommand]
    private void ToggleVoiceInput()
    {
        if (IsListening)
        {
            StopListening();
        }
        else
        {
            StartListening();
        }
    }

    /// <summary>
    /// Start listening for voice input.
    /// </summary>
    private void StartListening()
    {
        try
        {
            // Stop TTS if speaking
            if (IsSpeaking)
            {
                _speechSynthesizer.SpeakAsyncCancelAll();
                IsSpeaking = false;
            }

            // Initialize recognizer if needed
            if (_speechRecognizer == null)
            {
                InitializeSpeechRecognizer();
            }

            if (_speechRecognizer == null)
            {
                RobotSay("❌ Voice input not available. Check your microphone!", "worried");
                return;
            }

            IsListening = true;
            MicButtonContent = "🔴";
            RobotSay("🎤 Listening... speak now!", "thinking");

            _speechRecognizer.RecognizeAsync(RecognizeMode.Single);
            _logger.LogInformation("Started listening for voice input");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start voice input");
            IsListening = false;
            MicButtonContent = "🎤";
            RobotSay("❌ Couldn't start voice input. Check your microphone!", "worried");
        }
    }

    /// <summary>
    /// Stop listening for voice input.
    /// </summary>
    private void StopListening()
    {
        try
        {
            _speechRecognizer?.RecognizeAsyncCancel();
            IsListening = false;
            MicButtonContent = "🎤";
            _logger.LogInformation("Stopped listening for voice input");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to stop voice input");
        }
    }

    /// <summary>
    /// Initialize the speech recognition engine.
    /// </summary>
    private void InitializeSpeechRecognizer()
    {
        try
        {
            // Try to create recognizer with installed culture
            var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();
            if (installedRecognizers.Count == 0)
            {
                _logger.LogWarning("No speech recognizers installed");
                RobotSay("⚠️ No speech recognizers found. Install a language pack in Windows Settings → Time & Language → Speech.", "worried");
                return;
            }

            // Log available recognizers
            _logger.LogInformation("Found {Count} speech recognizers:", installedRecognizers.Count);
            foreach (var info in installedRecognizers)
            {
                _logger.LogInformation("  - {Name} ({Culture})", info.Name, info.Culture.Name);
            }

            // Prefer English, fallback to first available
            var recognizerInfo = installedRecognizers.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en")
                ?? installedRecognizers[0];

            _speechRecognizer = new SpeechRecognitionEngine(recognizerInfo);

            // Configure for better recognition
            _speechRecognizer.InitialSilenceTimeout = TimeSpan.FromSeconds(5); // Increased from 3 to 5
            _speechRecognizer.BabbleTimeout = TimeSpan.FromSeconds(3); // Increased from 2 to 3
            _speechRecognizer.EndSilenceTimeout = TimeSpan.FromSeconds(1);
            _speechRecognizer.EndSilenceTimeoutAmbiguous = TimeSpan.FromSeconds(2); // Increased from 1.5 to 2

            // Use dictation grammar for free-form speech
            _speechRecognizer.LoadGrammar(new DictationGrammar());

            // Set input to default audio device
            _speechRecognizer.SetInputToDefaultAudioDevice();

            // Wire up events
            _speechRecognizer.SpeechRecognized += OnSpeechRecognized;
            _speechRecognizer.SpeechRecognitionRejected += OnSpeechRejected;
            _speechRecognizer.RecognizeCompleted += OnRecognizeCompleted;
            _speechRecognizer.AudioLevelUpdated += OnAudioLevelUpdated;
            _speechRecognizer.SpeechDetected += OnSpeechDetected;
            _speechRecognizer.AudioStateChanged += OnAudioStateChanged;

            _logger.LogInformation("Speech recognizer initialized successfully with culture: {Culture}", recognizerInfo.Culture.Name);
            _logger.LogInformation("💡 TIP: For better recognition, train Windows Speech Recognition: Control Panel → Speech Recognition → Train your computer");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize speech recognizer");
            _speechRecognizer = null;
            RobotSay("❌ Failed to initialize speech recognition. Check logs for details.", "worried");
        }
    }

    /// <summary>
    /// Handle speech detected event (audio input received).
    /// </summary>
    private void OnSpeechDetected(object? sender, SpeechDetectedEventArgs e)
    {
        _logger.LogInformation("Speech detected! Audio position: {Position}", e.AudioPosition);
    }

    /// <summary>
    /// Handle audio state changes (microphone state).
    /// </summary>
    private void OnAudioStateChanged(object? sender, AudioStateChangedEventArgs e)
    {
        _logger.LogInformation("Audio state changed: {State}", e.AudioState);

        if (e.AudioState == AudioState.Silence)
        {
            _logger.LogWarning("Microphone is silent. Check microphone volume and permissions!");
        }
        else if (e.AudioState == AudioState.Stopped)
        {
            _logger.LogWarning("Audio input stopped. Check microphone connection!");
        }
    }

    /// <summary>
    /// Handle successful speech recognition.
    /// </summary>
    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            IsListening = false;
            MicButtonContent = "🎤";

            var recognizedText = e.Result.Text;
            var confidence = e.Result.Confidence;

            _logger.LogInformation("Speech recognized: '{Text}' (confidence: {Confidence:P1} = {ConfidenceDecimal:F2})",
                recognizedText, confidence, confidence);

            // Lower threshold to 10% for better sensitivity
            if (confidence > 0.1)
            {
                _logger.LogInformation("Accepting speech with confidence {Confidence:P0}", confidence);

                // Detect language from recognized speech
                _detectedLanguage = _voiceService.DetectLanguage(recognizedText);
                _logger.LogInformation("Detected language: {Language}", _detectedLanguage);

                // Set the input and send the message
                UserInput = recognizedText;
                SendMessageCommand.Execute(null);
            }
            else
            {
                _logger.LogWarning("Speech confidence too low: {Confidence:P1} (threshold: 10%)", confidence);
                RobotSay($"🤔 Low confidence ({confidence:P0}). Speak louder and clearer?", "thinking");
            }
        });
    }

    /// <summary>
    /// Handle audio level updates to provide feedback.
    /// </summary>
    private void OnAudioLevelUpdated(object? sender, AudioLevelUpdatedEventArgs e)
    {
        // Log audio level for debugging (0-100)
        if (e.AudioLevel > 10)
        {
            _logger.LogDebug("Audio level: {Level}", e.AudioLevel);
        }
    }

    /// <summary>
    /// Handle rejected speech (unintelligible).
    /// </summary>
    private void OnSpeechRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            IsListening = false;
            MicButtonContent = "🎤";

            // Log rejection reason with alternatives if available
            if (e.Result != null && e.Result.Alternates.Count > 0)
            {
                _logger.LogWarning("Speech rejected. Top alternatives:");
                foreach (var alt in e.Result.Alternates.Take(3))
                {
                    _logger.LogWarning("  - '{Text}' (confidence: {Confidence:P1})", alt.Text, alt.Confidence);
                }

                // If best alternative has reasonable confidence, use it anyway
                var bestAlt = e.Result.Alternates[0];
                if (bestAlt.Confidence > 0.05)
                {
                    _logger.LogInformation("Using best alternative despite rejection: '{Text}'", bestAlt.Text);
                    UserInput = bestAlt.Text;
                    SendMessageCommand.Execute(null);
                    return;
                }
            }
            else
            {
                _logger.LogWarning("Speech rejected - no alternatives available");
            }

            RobotSay("🤔 Couldn't understand. Speak louder and clearer near microphone!", "thinking");
        });
    }

    /// <summary>
    /// Handle recognition completed (timeout or cancel).
    /// </summary>
    private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            IsListening = false;
            MicButtonContent = "🎤";

            if (e.Cancelled)
            {
                _logger.LogDebug("Speech recognition cancelled");
            }
            else if (e.Error != null)
            {
                _logger.LogError(e.Error, "Speech recognition error");
                RobotSay("❌ Voice input error. Please try again!", "worried");
            }
            else if (e.Result == null)
            {
                _logger.LogDebug("No speech detected");
                RobotSay("🤔 I didn't hear anything. Try again?", "thinking");
            }
        });
    }

    /// <summary>
    /// Build context prompt with current task information.
    /// </summary>
    private async Task<string> BuildContextPromptAsync()
    {
        try
        {
            var stats = await _taskService.GetStatisticsAsync();
            return $"""
                - Pending tasks: {stats.PendingTasks}
                - Overdue tasks: {stats.OverdueTasks}
                - Completed today: {stats.CompletedToday}
                - Current status: {StatusText}
                - Time: {DateTime.Now:HH:mm}
                """;
        }
        catch
        {
            return "Task information unavailable.";
        }
    }

    /// <summary>
    /// Try to handle task-specific queries that require database lookup.
    /// </summary>
    private Task<string?> TryGetTaskSpecificResponseAsync(string lower, string originalMessage)
    {
        try
        {
            var tasks = TaskListViewModel.Tasks;

            // List urgent/critical tasks
            if (lower.Contains("urgent") || lower.Contains("critical") || lower.Contains("high priority"))
            {
                var urgentTasks = tasks.Where(t => t.Priority == Models.Enums.TaskPriority.Critical || t.Priority == Models.Enums.TaskPriority.High).ToList();
                if (urgentTasks.Count == 0)
                    return Task.FromResult<string?>("✅ No urgent tasks! You can focus on regular work.");

                var taskList = string.Join("\n", urgentTasks.Take(5).Select(t => $"• {t.Title} ({t.PriorityDisplay})"));
                return Task.FromResult<string?>($"🚨 Urgent tasks ({urgentTasks.Count}):\n{taskList}");
            }

            // List all tasks
            if ((lower.Contains("list") || lower.Contains("show") || lower.Contains("all")) && lower.Contains("task"))
            {
                if (tasks.Count == 0)
                    return Task.FromResult<string?>("📝 No tasks found. Add some tasks to get started!");

                var taskList = string.Join("\n", tasks.Take(7).Select(t => $"• {t.Title} - {t.StatusDisplay}"));
                var moreText = tasks.Count > 7 ? $"\n... and {tasks.Count - 7} more" : "";
                return Task.FromResult<string?>($"📋 Your tasks ({tasks.Count}):\n{taskList}{moreText}");
            }

            // Deadline query: "deadline for X", "when is X due", "X deadline"
            if (lower.Contains("deadline") || lower.Contains("due") || lower.Contains("when"))
            {
                var taskName = ExtractTaskName(lower, originalMessage);
                if (!string.IsNullOrEmpty(taskName))
                {
                    var matchedTask = FindTaskByName(tasks, taskName);
                    if (matchedTask != null)
                    {
                        if (matchedTask.Deadline.HasValue)
                            return Task.FromResult<string?>($"📅 Task \"{matchedTask.Title}\" deadline: {matchedTask.Deadline:g}\n{(matchedTask.IsOverdue ? "⚠️ This task is OVERDUE!" : "")}");
                        else
                            return Task.FromResult<string?>($"📅 Task \"{matchedTask.Title}\" has no deadline set.");
                    }
                    return Task.FromResult<string?>($"❓ I couldn't find a task matching \"{taskName}\". Check the task list!");
                }
            }

            // Task details: "show task X", "details X", "info X", "what is task X"
            if (lower.Contains("detail") || lower.Contains("info") || lower.Contains("about") ||
                (lower.Contains("what") && lower.Contains("task")))
            {
                var taskName = ExtractTaskName(lower, originalMessage);
                if (!string.IsNullOrEmpty(taskName))
                {
                    var matchedTask = FindTaskByName(tasks, taskName);
                    if (matchedTask != null)
                    {
                        var deadlineText = matchedTask.Deadline.HasValue
                            ? $"📅 Deadline: {matchedTask.Deadline:g}"
                            : "📅 No deadline";
                        var overdueText = matchedTask.IsOverdue ? " ⚠️ OVERDUE" : "";

                        return Task.FromResult<string?>($"📋 Task: {matchedTask.Title}\n" +
                               $"📁 Category: {matchedTask.CategoryDisplay}\n" +
                               $"🎯 Priority: {matchedTask.PriorityDisplay}\n" +
                               $"📊 Status: {matchedTask.StatusDisplay}\n" +
                               $"{deadlineText}{overdueText}");
                    }
                    return Task.FromResult<string?>($"❓ I couldn't find a task matching \"{taskName}\".");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error processing task-specific query");
        }

        return Task.FromResult<string?>(null); // No task-specific response
    }

    /// <summary>
    /// Extract task name from user query.
    /// </summary>
    private static string ExtractTaskName(string lower, string original)
    {
        // Common patterns to remove
        var patterns = new[] {
            "deadline for", "deadline of", "due date for", "due date of",
            "when is", "when does", "what is the deadline",
            "show task", "show me task", "task details", "details of", "details for",
            "info about", "info on", "information about",
            "what is task", "what about task", "about task",
            "tell me about", "find task"
        };

        var result = lower;
        foreach (var pattern in patterns)
        {
            if (result.Contains(pattern))
            {
                result = result.Replace(pattern, "").Trim();
                break;
            }
        }

        // Clean up common words
        result = result.Replace("the", "").Replace("task", "").Replace("?", "").Trim();

        // If result is too short, try extracting quoted text from original
        if (result.Length < 3 && original.Contains("\""))
        {
            var start = original.IndexOf('"') + 1;
            var end = original.LastIndexOf('"');
            if (end > start)
                result = original.Substring(start, end - start);
        }

        return result.Trim();
    }

    /// <summary>
    /// Find task by partial name match.
    /// </summary>
    private static TaskItemViewModel? FindTaskByName(IEnumerable<TaskItemViewModel> tasks, string searchName)
    {
        if (string.IsNullOrWhiteSpace(searchName))
            return null;

        var searchLower = searchName.ToLowerInvariant();

        // Exact match first
        var exact = tasks.FirstOrDefault(t => t.Title.Equals(searchName, StringComparison.OrdinalIgnoreCase));
        if (exact != null) return exact;

        // Contains match
        var contains = tasks.FirstOrDefault(t => t.Title.ToLowerInvariant().Contains(searchLower));
        if (contains != null) return contains;

        // Partial word match
        var words = searchLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var task in tasks)
        {
            var titleLower = task.Title.ToLowerInvariant();
            if (words.All(w => titleLower.Contains(w)))
                return task;
        }

        return null;
    }

    /// <summary>
    /// Get smart fallback response based on keywords and task data.
    /// Handles task-specific queries, then database Q&A, then hardcoded responses.
    /// </summary>
    private async Task<string> GetFallbackResponseAsync(string userMessage)
    {
        var lower = userMessage.ToLowerInvariant();

        // Check for task-specific queries first (these need real data lookup)
        var taskResponse = await TryGetTaskSpecificResponseAsync(lower, userMessage);
        if (taskResponse != null)
            return taskResponse;

        // Try database Q&A
        try
        {
            var qaMatch = await _qaService.FindMatchAsync(userMessage);
            if (qaMatch != null)
            {
                return qaMatch.Response
                    .Replace("{pending}", PendingTaskCount.ToString())
                    .Replace("{overdue}", OverdueTaskCount.ToString())
                    .Replace("{time}", DateTime.Now.ToString("HH:mm"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "QA service lookup failed, using hardcoded fallback");
        }

        // Hardcoded fallback responses (Vietnamese & English)
        // Check if input contains Vietnamese characters
        bool isVietnamese = ContainsVietnamese(lower);

        // Greetings
        if (lower.Contains("hello") || lower.Contains("hi") || lower.Contains("hey") ||
            lower.Contains("chào") || lower.Contains("ê") || lower.Contains("ơi"))
            return isVietnamese ? "👋 Xin chào! Mình giúp gì được cho bạn?" : "👋 Hello! How can I help you today?";

        if (lower.Contains("good morning") || lower.Contains("buổi sáng"))
            return isVietnamese ? "🌅 Chào buổi sáng! Sẵn sàng làm việc hiệu quả chưa?" : "🌅 Good morning! Ready to be productive today?";

        if (lower.Contains("good night") || lower.Contains("bye") || lower.Contains("goodbye") ||
            lower.Contains("tạm biệt") || lower.Contains("ngủ ngon"))
            return isVietnamese ? "🌙 Tạm biệt! Nghỉ ngơi vui vẻ nhé!" : "🌙 Goodbye! Have a great rest!";

        // Thanks
        if (lower.Contains("thank") || lower.Contains("cảm ơn") || lower.Contains("cám ơn"))
            return isVietnamese ? "😊 Không có gì! Vui lòng giúp được bạn!" : "😊 You're welcome!";

        // Today's work / tasks
        if (lower.Contains("today") || lower.Contains("work") || lower.Contains("do today") ||
            lower.Contains("hôm nay") || lower.Contains("làm gì") || lower.Contains("việc"))
        {
            if (PendingTaskCount == 0)
                return isVietnamese ? "✨ Không có việc gì đang chờ! Bạn đã hoàn thành hết rồi." : "✨ No pending tasks today! You're all caught up.";
            if (OverdueTaskCount > 0)
                return isVietnamese
                    ? $"📋 Bạn có {PendingTaskCount} việc đang chờ, và {OverdueTaskCount} đã quá hạn! Bắt đầu thôi nào."
                    : $"📋 You have {PendingTaskCount} pending tasks, and {OverdueTaskCount} are overdue! Better get started.";
            return isVietnamese
                ? $"📋 Bạn có {PendingTaskCount} việc cần làm hôm nay. Bắt đầu nào!"
                : $"📋 You have {PendingTaskCount} tasks to work on today. Let's go!";
        }

        // Task count questions
        if ((lower.Contains("how many") || lower.Contains("bao nhiêu") || lower.Contains("mấy")) &&
            (lower.Contains("task") || lower.Contains("todo") || lower.Contains("việc")))
            return isVietnamese
                ? $"📊 Bạn có {PendingTaskCount} việc đang chờ và {OverdueTaskCount} đã quá hạn."
                : $"📊 You have {PendingTaskCount} pending tasks and {OverdueTaskCount} overdue.";

        // Overdue tasks
        if (lower.Contains("overdue") || lower.Contains("late") || lower.Contains("deadline") ||
            lower.Contains("quá hạn") || lower.Contains("trễ") || lower.Contains("hạn chót"))
        {
            if (OverdueTaskCount == 0)
                return isVietnamese ? "✅ Không có việc quá hạn! Bạn đang đúng tiến độ." : "✅ No overdue tasks! You're on track.";
            return isVietnamese
                ? $"⚠️ Bạn có {OverdueTaskCount} việc quá hạn. Kiểm tra ngay nhé!"
                : $"⚠️ You have {OverdueTaskCount} overdue task(s). Please check them!";
        }

        // Pending tasks
        if (lower.Contains("pending") || lower.Contains("remaining") || lower.Contains("left") ||
            lower.Contains("còn lại") || lower.Contains("chưa xong") || lower.Contains("đang chờ"))
        {
            if (PendingTaskCount == 0)
                return isVietnamese ? "🎉 Không còn việc nào! Làm tốt lắm!" : "🎉 No pending tasks! Great job!";
            return isVietnamese
                ? $"📝 Còn {PendingTaskCount} việc đang chờ."
                : $"📝 {PendingTaskCount} task(s) remaining.";
        }

        // Status questions
        if (lower.Contains("status") || lower.Contains("progress") || lower.Contains("how am i") ||
            lower.Contains("tiến độ") || lower.Contains("tình trạng") || lower.Contains("thế nào"))
        {
            if (PendingTaskCount == 0 && OverdueTaskCount == 0)
                return isVietnamese ? "🌟 Bạn làm tuyệt vời! Tất cả việc đã hoàn thành." : "🌟 You're doing amazing! All tasks completed.";
            if (OverdueTaskCount > 0)
                return isVietnamese
                    ? $"😬 {OverdueTaskCount} quá hạn, {PendingTaskCount} đang chờ. Cần bắt kịp!"
                    : $"😬 {OverdueTaskCount} overdue, {PendingTaskCount} pending. Need to catch up!";
            return isVietnamese
                ? $"👍 Còn {PendingTaskCount} việc đang chờ. Tiếp tục nào!"
                : $"👍 {PendingTaskCount} pending tasks. Keep going!";
        }

        // Help
        if (lower.Contains("help") || lower.Contains("what can you") ||
            lower.Contains("giúp") || lower.Contains("hỗ trợ") || lower.Contains("làm được gì"))
            return isVietnamese
                ? "💡 Mình có thể cho bạn biết về công việc, deadline, và tiến độ. Thử hỏi: 'Hôm nay làm gì?' hoặc 'Có bao nhiêu việc?'"
                : "💡 I can tell you about your tasks, deadlines, and status. Try asking: 'What's my work today?' or 'How many tasks?'";

        // Motivation
        if (lower.Contains("motivat") || lower.Contains("tired") || lower.Contains("lazy") ||
            lower.Contains("mệt") || lower.Contains("lười") || lower.Contains("động viên"))
            return isVietnamese
                ? "💪 Bạn làm được mà! Làm từng việc một. Bắt đầu với việc dễ nhất!"
                : "💪 You can do it! Take it one task at a time. Start with the easiest one!";

        // Time related
        if (lower.Contains("time") || lower.Contains("what time") || lower.Contains("mấy giờ"))
            return isVietnamese
                ? $"🕐 Bây giờ là {DateTime.Now:HH:mm}. Làm việc hiệu quả nào!"
                : $"🕐 It's {DateTime.Now:HH:mm}. Time to be productive!";

        // Who are you
        if (lower.Contains("who are you") || lower.Contains("your name") ||
            lower.Contains("bạn là ai") || lower.Contains("tên bạn"))
            return isVietnamese
                ? "🤖 Mình là AI Companion của bạn! Mình giúp quản lý công việc và giữ năng suất."
                : "🤖 I'm your AI Companion! I help you manage tasks and stay productive.";

        // Default - detect language for response
        return isVietnamese
            ? $"🤖 Mình đang theo dõi {PendingTaskCount} việc cho bạn. Hỏi mình về công việc, deadline nhé!"
            : $"🤖 I have {PendingTaskCount} tasks tracked. Ask me about your work, tasks, or deadlines!";
    }

    /// <summary>
    /// Speak text using TTS if enabled. Cancels any ongoing speech first.
    /// </summary>
    private void Speak(string text)
    {
        if (!IsTtsEnabled || string.IsNullOrWhiteSpace(text))
            return;

        try
        {
            // Remove emojis for cleaner speech
            var cleanText = RemoveEmojis(text);
            if (string.IsNullOrWhiteSpace(cleanText))
            {
                _logger.LogDebug("TTS skipped - no text after removing emojis");
                return;
            }

            // Detect language from response text if not already set
            var language = _detectedLanguage;
            if (string.IsNullOrEmpty(language) || language == "en-US")
            {
                language = _voiceService.DetectLanguage(cleanText);
            }

            _logger.LogInformation("TTS speaking in {Language}: {Text}", language, cleanText);

            // Cancel any ongoing speech
            _voiceService.StopSpeaking();

            lock (_speechLock)
            {
                _speechCts?.Cancel();
                _speechCts = new CancellationTokenSource();
            }

            var cts = _speechCts;

            // Set speaking state on UI thread
            Application.Current.Dispatcher.Invoke(() => IsSpeaking = true);

            // Speak in background thread using enhanced voice service
            Task.Run(async () =>
            {
                try
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        Application.Current.Dispatcher.Invoke(() => IsSpeaking = false);
                        return;
                    }

                    // Use selected voice from settings if available, otherwise use language-based selection
                    if (!string.IsNullOrEmpty(SelectedVoice))
                    {
                        _logger.LogInformation("Using selected voice from settings: {Voice}", SelectedVoice);
                        await _voiceService.SpeakWithVoiceAsync(cleanText, SelectedVoice, language);
                    }
                    else
                    {
                        _logger.LogInformation("No voice selected, using language-based selection");
                        await _voiceService.SpeakAsync(cleanText, language);
                    }

                    // Wait for a moment to prevent cutting off speech
                    await Task.Delay(500, cts.Token);
                }
                catch (OperationCanceledException)
                {
                    // Expected when cancelled
                    _voiceService.StopSpeaking();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "TTS speech failed");
                }
                finally
                {
                    // Reset speaking state on UI thread
                    Application.Current.Dispatcher.Invoke(() => IsSpeaking = false);
                }
            }, cts.Token);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "TTS failed for text: {Text}", text);
            IsSpeaking = false;
        }
    }

    /// <summary>
    /// Remove emojis from text for cleaner TTS.
    /// </summary>
    private static string RemoveEmojis(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        // Remove common emojis using character ranges (BMP plane)
        // Also remove surrogate pairs (emoji in supplementary planes)
        var result = new System.Text.StringBuilder();
        foreach (var c in text)
        {
            // Skip emoji-like characters in BMP
            if (c >= 0x2600 && c <= 0x27BF) continue; // Misc symbols, Dingbats
            if (c >= 0x2300 && c <= 0x23FF) continue; // Misc technical
            if (c >= 0x2B50 && c <= 0x2B55) continue; // Stars
            // Skip surrogate pairs (emojis outside BMP)
            if (char.IsHighSurrogate(c) || char.IsLowSurrogate(c)) continue;

            result.Append(c);
        }

        return result.ToString().Trim();
    }

    /// <summary>
    /// Check if message is a simple greeting that can be cached.
    /// </summary>
    private static bool IsSimpleGreeting(string message)
    {
        var greetings = new[]
        {
            "hi", "hello", "hey", "greetings",
            "chào", "xin chào", "ê", "ơi",
            "good morning", "good afternoon", "good evening",
            "buổi sáng", "buổi chiều", "buổi tối"
        };

        return greetings.Any(g => message.Equals(g, StringComparison.OrdinalIgnoreCase) ||
                                   message.Contains(g, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Check if text contains Vietnamese characters (diacritics).
    /// </summary>
    private static bool ContainsVietnamese(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        // Vietnamese-specific diacritics and characters
        const string vietnameseChars = "àáảãạăằắẳẵặâầấẩẫậèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵđ";

        foreach (var c in text.ToLowerInvariant())
        {
            if (vietnameseChars.Contains(c))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Called when SelectedVoice property changes. Updates the speech synthesizer voice.
    /// </summary>
    partial void OnSelectedVoiceChanged(string value)
    {
        if (string.IsNullOrEmpty(value) || _speechSynthesizer == null)
            return;

        try
        {
            _speechSynthesizer.SelectVoice(value);
            _logger.LogInformation("Voice changed to: {VoiceName}", value);

            // Test the new voice (only if fully initialized)
            if (_speechBubbleTimer != null)
            {
                RobotSay($"Voice changed to {value.Split(' ')[^1]}", "happy");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to change voice to {VoiceName}", value);
        }
    }

    // Dashboard navigation commands for full-screen layout
    [RelayCommand]
    private void ShowDashboard()
    {
        try
        {
            CurrentViewName = "Dashboard";
            // Create dashboard view with current stats
            CurrentView = null; // Will show hardcoded dashboard in MainWindow
            StatusMessage = "Dashboard view";
            _logger.LogInformation("Navigated to Dashboard");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error navigating to Dashboard");
            StatusMessage = $"Error loading dashboard: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowAiWorkers()
    {
        try
        {
            CurrentViewName = "AI Workers";
            var viewModel = App.Services.GetRequiredService<AiWorkerGridViewModel>();
            CurrentView = new Views.AiWorkerGridView { DataContext = viewModel };
            StatusMessage = "AI Workers view";
            _logger.LogInformation("Navigated to AI Workers");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error navigating to AI Workers");
            StatusMessage = $"Error loading AI Workers: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowTasks()
    {
        try
        {
            CurrentViewName = "Tasks";
            // Use TaskListViewModel which is already available
            CurrentView = new Views.TaskListView { DataContext = TaskListViewModel };
            StatusMessage = "Tasks view";
            _logger.LogInformation("Navigated to Tasks");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error navigating to Tasks");
            StatusMessage = $"Error loading tasks: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowProjects()
    {
        try
        {
            CurrentViewName = "Projects";
            var projectService = App.Services.GetRequiredService<IProjectService>();
            var logger = App.Services.GetRequiredService<ILogger<Views.ProjectManagementView>>();
            CurrentView = new Views.ProjectManagementView(projectService, logger);
            StatusMessage = "Projects view";
            _logger.LogInformation("Navigated to Projects");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error navigating to Projects");
            StatusMessage = $"Error loading projects: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowLiveMonitor()
    {
        try
        {
            CurrentViewName = "Live Monitor";
            CurrentView = new Views.EnhancedLiveMonitorView();
            StatusMessage = "Live Monitor view";
            _logger.LogInformation("Navigated to Live Monitor");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error navigating to Live Monitor");
            StatusMessage = $"Error loading live monitor: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowSettings()
    {
        try
        {
            IsSettingsVisible = !IsSettingsVisible;
            StatusMessage = IsSettingsVisible ? "Settings opened" : "Settings closed";
            _logger.LogInformation("Settings visibility toggled: {IsVisible}", IsSettingsVisible);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling settings");
            StatusMessage = $"Error: {ex.Message}";
        }
    }

    [RelayCommand]
    private void CreateTask()
    {
        try
        {
            var dialog = new Views.TaskFormDialog
            {
                Owner = Application.Current.MainWindow
            };

            if (dialog.ShowDialog() == true && dialog.CreatedTask != null)
            {
                StatusMessage = $"Task '{dialog.CreatedTask.Title}' created successfully!";
                _logger.LogInformation("Task created: {TaskTitle}", dialog.CreatedTask.Title);

                // Refresh task list
                _ = RefreshTasksAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error creating task: {ex.Message}";
            _logger.LogError(ex, "Error opening task creation dialog");
        }
    }

    [RelayCommand]
    private void AssignWorker()
    {
        try
        {
            // Open AI Worker Grid window for task assignment
            var aiWorkerGridViewModel = App.Services.GetRequiredService<AiWorkerGridViewModel>();
            var window = new Views.AiWorkerGridWindow(aiWorkerGridViewModel)
            {
                Owner = Application.Current.MainWindow
            };
            window.Show();
            window.Activate();

            StatusMessage = "AI Worker Grid opened - Assign tasks to workers";
            _logger.LogInformation("AI Worker Grid window opened");
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error opening worker grid: {ex.Message}";
            _logger.LogError(ex, "Error opening AI Worker Grid window");
        }
    }

    [RelayCommand]
    private void OpenChat()
    {
        try
        {
            // Open Quick Chat dialog for direct user-AI chatting
            var chatDialog = new Views.QuickChatDialog
            {
                Owner = Application.Current.MainWindow
            };
            chatDialog.Show();
            chatDialog.Activate();

            StatusMessage = "Chat opened - Start conversation with AI";
            _logger.LogInformation("Quick Chat dialog opened");
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error opening chat: {ex.Message}";
            _logger.LogError(ex, "Error opening Quick Chat dialog");
        }
    }

    [RelayCommand]
    private async Task ToggleTheme()
    {
        _themeService.ToggleTheme();
        await _themeService.SaveThemePreferenceAsync();
        ThemeIcon = _themeService.CurrentTheme == "Dark" ? "☀️" : "🌙";
        StatusMessage = $"{_themeService.CurrentTheme} mode activated";
        _logger.LogInformation("Theme toggled to {Theme}", _themeService.CurrentTheme);
    }

    [RelayCommand]
    private void ToggleSidebar()
    {
        IsSidebarCollapsed = !IsSidebarCollapsed;
        SidebarWidth = IsSidebarCollapsed ? 60 : 280;
        StatusMessage = IsSidebarCollapsed ? "Sidebar collapsed" : "Sidebar expanded";
        _logger.LogInformation("Sidebar {State}", IsSidebarCollapsed ? "collapsed" : "expanded");
    }
}
