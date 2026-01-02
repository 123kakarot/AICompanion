using AICompanion.App.Helpers;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace AICompanion.App.Views;

/// <summary>
/// Window for displaying AI-to-AI conversations in real-time.
/// Auto-refreshes to show new messages as AIs chat autonomously.
/// </summary>
public partial class AiConversationWindow : Window
{
    private readonly IAiConversationEngine _conversationEngine;
    private readonly int _conversationThreadId;
    private ConversationThread? _conversation;
    private DispatcherTimer? _refreshTimer;
    private int _lastMessageCount = 0;
    private CancellationTokenSource? _autoContinueCts;

    public AiConversationWindow(int conversationThreadId)
    {
        InitializeComponent();

        _conversationEngine = App.Services.GetRequiredService<IAiConversationEngine>();

        _conversationThreadId = conversationThreadId;

        Loaded += AiConversationWindow_Loaded;
        Closing += AiConversationWindow_Closing;
    }

    private async void AiConversationWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadConversationAsync();

        // Start auto-refresh timer (poll every 2 seconds for new messages)
        _refreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2)
        };
        _refreshTimer.Tick += RefreshTimer_Tick;
        _refreshTimer.Start();

        // Auto-start conversation continuation in background if conversation is active
        if (_conversation?.IsActive == true)
        {
            _autoContinueCts = new CancellationTokenSource();
            _ = Task.Run(async () =>
            {
                try
                {
                    // Continue conversation with 10 turns (will be limited by budget)
                    await _conversationEngine.AutoContinueConversationAsync(
                        _conversationThreadId,
                        remainingTurns: 10,
                        _autoContinueCts.Token);
                }
                catch (OperationCanceledException)
                {
                    // Expected when window closes
                }
                catch (Exception)
                {
                    // Silently handle errors (conversation might be deleted)
                }
            });
        }
    }

    private void AiConversationWindow_Closing(object? sender, EventArgs e)
    {
        // Stop timer when window closes
        _refreshTimer?.Stop();
        _refreshTimer = null;

        // Cancel auto-continuation
        _autoContinueCts?.Cancel();
        _autoContinueCts?.Dispose();
        _autoContinueCts = null;
    }

    private async void RefreshTimer_Tick(object? sender, EventArgs e)
    {
        try
        {
            // Reload conversation to check for new messages
            var updatedConversation = await _conversationEngine.GetConversationAsync(_conversationThreadId);

            if (updatedConversation == null)
                return;

            // Only refresh UI if new messages arrived
            var currentMessageCount = updatedConversation.Messages?.Count ?? 0;
            if (currentMessageCount > _lastMessageCount)
            {
                _lastMessageCount = currentMessageCount;
                _conversation = updatedConversation;

                // Update UI
                TopicText.Text = _conversation.Topic;
                MessageCountText.Text = $"{_conversation.Messages?.Count ?? 0} messages";

                DisplayParticipants();
                DisplayMessages();

                // Auto-scroll to bottom to show new messages
                MessagesScrollViewer.ScrollToBottom();
            }
        }
        catch (Exception)
        {
            // Silently ignore errors during refresh (conversation might be deleted)
        }
    }

    private async Task LoadConversationAsync()
    {
        try
        {
            _conversation = await _conversationEngine.GetConversationAsync(_conversationThreadId);

            if (_conversation == null)
            {
                MessageBox.Show("Conversation not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            // Update header
            TopicText.Text = _conversation.Topic;
            MessageCountText.Text = $"{_conversation.Messages.Count} messages";

            // Display participants
            DisplayParticipants();

            // Display messages
            DisplayMessages();

            // Auto-scroll to bottom
            MessagesScrollViewer.ScrollToBottom();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading conversation: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void DisplayMessages()
    {
        if (_conversation == null) return;

        var messageViewModels = _conversation.Messages
            .OrderBy(m => m.CreatedAt)
            .Select(m =>
            {
                var sender = m.Sender;
                var workerId = sender?.WorkerId ?? "Unknown";

                return new
                {
                    Sender = workerId,
                    Content = m.Content,
                    Intent = m.Intent,
                    Time = m.CreatedAt.ToLocalTime().ToString("HH:mm:ss"),
                    AvatarColor = sender != null ? AvatarHelper.GetAvatarColor(workerId) : "#9E9E9E",
                    AvatarInitials = sender != null ? AvatarHelper.GetInitials(workerId) : "??",
                    TeamEmoji = sender != null ? AvatarHelper.GetTeamEmoji(sender.TeamName) : "🤖"
                };
            })
            .ToList();

        MessagesItemsControl.ItemsSource = messageViewModels;
    }

    private void DisplayParticipants()
    {
        if (_conversation == null) return;

        // Get unique participants from messages
        var participants = _conversation.Messages
            .Where(m => m.Sender != null)
            .Select(m => m.Sender!)
            .DistinctBy(s => s.Id)
            .Select(sender => new
            {
                WorkerId = sender.WorkerId,
                Status = sender.Status,
                StatusColor = new SolidColorBrush(Color.FromRgb(
                    sender.Status == "Available" ? (byte)76 : sender.Status == "Working" ? (byte)33 : (byte)158,
                    sender.Status == "Available" ? (byte)175 : sender.Status == "Working" ? (byte)150 : (byte)158,
                    sender.Status == "Available" ? (byte)80 : sender.Status == "Working" ? (byte)243 : (byte)158
                )),
                AvatarColor = AvatarHelper.GetAvatarColor(sender.WorkerId),
                AvatarInitials = AvatarHelper.GetInitials(sender.WorkerId),
                TeamEmoji = AvatarHelper.GetTeamEmoji(sender.TeamName),
                StatusExpression = AvatarHelper.GetStatusExpression(sender.Status, sender.EnergyLevel)
            })
            .ToList();

        ParticipantsItemsControl.ItemsSource = participants;
    }

    private void ContinueButton_Click(object sender, RoutedEventArgs e)
    {
        if (_conversation == null) return;

        try
        {
            ContinueButton.IsEnabled = false;
            ContinueButton.Content = "Continuing conversation...";

            // Cancel any existing auto-continuation
            _autoContinueCts?.Cancel();
            _autoContinueCts?.Dispose();

            // Start new auto-continuation with 5 more turns
            _autoContinueCts = new CancellationTokenSource();
            _ = Task.Run(async () =>
            {
                try
                {
                    await _conversationEngine.AutoContinueConversationAsync(
                        _conversationThreadId,
                        remainingTurns: 5,
                        _autoContinueCts.Token);
                }
                catch (OperationCanceledException)
                {
                    // Expected when cancelled
                }
                catch (Exception)
                {
                    // Silently handle errors
                }
                finally
                {
                    // Re-enable button on UI thread
                    Dispatcher.Invoke(() =>
                    {
                        ContinueButton.Content = "Continue Conversation";
                        ContinueButton.IsEnabled = true;
                    });
                }
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error continuing conversation: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            ContinueButton.Content = "Continue Conversation";
            ContinueButton.IsEnabled = true;
        }
    }

    private async void CloseConvButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var result = MessageBox.Show(
                "Are you sure you want to close this conversation?",
                "Confirm Close",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                await _conversationEngine.CloseConversationAsync(_conversationThreadId);
                Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error closing conversation: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
