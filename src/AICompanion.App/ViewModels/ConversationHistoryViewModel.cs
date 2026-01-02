using AICompanion.App.Core;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using AICompanion.App.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;

namespace AICompanion.App.ViewModels;

/// <summary>
/// ViewModel for viewing conversation history between AI workers.
/// </summary>
public partial class ConversationHistoryViewModel : ViewModelBase
{
    private readonly IAiConversationEngine _conversationEngine;
    private readonly ILogger<ConversationHistoryViewModel> _logger;

    [ObservableProperty]
    private ObservableCollection<ConversationThreadViewModel> _conversations = new();

    [ObservableProperty]
    private ConversationThreadViewModel? _selectedConversation;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _filterText = string.Empty;

    [ObservableProperty]
    private bool _showActiveOnly = true;

    public ConversationHistoryViewModel(
        IAiConversationEngine conversationEngine,
        ILogger<ConversationHistoryViewModel> logger)
    {
        _conversationEngine = conversationEngine;
        _logger = logger;
    }

    /// <summary>
    /// Load all conversations for a specific worker.
    /// If workerId is null, load all conversations.
    /// </summary>
    public async Task LoadConversationsAsync(int? workerId = null)
    {
        try
        {
            IsLoading = true;
            Conversations.Clear();

            IEnumerable<ConversationThread> threads;

            if (workerId.HasValue)
            {
                threads = await _conversationEngine.GetActiveConversationsAsync(workerId.Value);
            }
            else
            {
                // Load all conversations (active and inactive)
                threads = await _conversationEngine.GetAllConversationsAsync(includeInactive: !ShowActiveOnly);
            }

            // Convert to ViewModels
            foreach (var thread in threads.OrderByDescending(t => t.CreatedAt))
            {
                if (!string.IsNullOrEmpty(FilterText) &&
                    !thread.Topic.Contains(FilterText, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Conversations.Add(new ConversationThreadViewModel(thread));
            }

            _logger.LogInformation("Loaded {Count} conversations", Conversations.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading conversations");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadConversationsAsync();
    }

    [RelayCommand]
    private void OpenConversation(ConversationThreadViewModel? conversation)
    {
        if (conversation == null) return;

        try
        {
            var window = new AiConversationWindow(conversation.Id);
            window.Show();

            _logger.LogInformation("Opened conversation {ConversationId}: {Topic}",
                conversation.Id, conversation.Topic);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error opening conversation");
        }
    }

    [RelayCommand]
    private async Task ApplyFilterAsync()
    {
        await LoadConversationsAsync();
    }
}

/// <summary>
/// ViewModel wrapper for ConversationThread to display in the list.
/// </summary>
public class ConversationThreadViewModel
{
    private readonly ConversationThread _thread;

    public ConversationThreadViewModel(ConversationThread thread)
    {
        _thread = thread;
    }

    public int Id => _thread.Id;
    public string Topic => _thread.Topic;
    public string Type => _thread.Type;
    public bool IsActive => _thread.IsActive;
    public DateTime CreatedAt => _thread.CreatedAt;
    public DateTime? ClosedAt => _thread.ClosedAt;

    public string DisplayDate => CreatedAt.ToLocalTime().ToString("g");

    public string StatusDisplay => IsActive ? "🟢 Active" : "🔴 Closed";

    public string ParticipantsDisplay
    {
        get
        {
            var participants = _thread.Messages
                .Select(m => m.Sender?.WorkerId ?? "Unknown")
                .Distinct()
                .ToList();

            return participants.Any()
                ? string.Join(", ", participants)
                : "No messages yet";
        }
    }

    public int MessageCount => _thread.Messages?.Count ?? 0;

    public string MessageCountDisplay => $"{MessageCount} message{(MessageCount != 1 ? "s" : "")}";

    public string TypeIcon => Type switch
    {
        "OneToOne" => "💬",
        "TeamDiscussion" => "👥",
        "Broadcast" => "📢",
        _ => "💭"
    };

    public string LastMessagePreview
    {
        get
        {
            var lastMessage = _thread.Messages?
                .OrderByDescending(m => m.CreatedAt)
                .FirstOrDefault();

            if (lastMessage == null)
                return "No messages";

            var preview = lastMessage.Content.Length > 100
                ? lastMessage.Content.Substring(0, 100) + "..."
                : lastMessage.Content;

            return $"{lastMessage.Sender?.WorkerId ?? "Unknown"}: {preview}";
        }
    }
}
