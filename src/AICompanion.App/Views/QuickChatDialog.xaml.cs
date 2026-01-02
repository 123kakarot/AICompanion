using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Views;

/// <summary>
/// Simple dialog for quick user-AI chat conversations.
/// </summary>
public partial class QuickChatDialog : Window, INotifyPropertyChanged
{
    private readonly IClaudeService _claudeService;
    private readonly IGeminiService _geminiService;
    private readonly ILogger<QuickChatDialog> _logger;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<ChatMessage> Messages { get; } = new();

    private bool _isProcessing;
    public bool IsProcessing
    {
        get => _isProcessing;
        set
        {
            _isProcessing = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsProcessing)));
        }
    }

    public QuickChatDialog()
    {
        InitializeComponent();
        DataContext = this;

        _claudeService = App.Services.GetRequiredService<IClaudeService>();
        _geminiService = App.Services.GetRequiredService<IGeminiService>();
        _logger = App.Services.GetRequiredService<ILogger<QuickChatDialog>>();

        // Add welcome message
        Messages.Add(new ChatMessage
        {
            Sender = "AI Assistant",
            Content = "👋 Hello! I'm your AI assistant. How can I help you today?",
            IsUser = false,
            Timestamp = DateTime.Now,
            Alignment = HorizontalAlignment.Left
        });

        // Handle Enter key to send message
        InputTextBox.PreviewKeyDown += InputTextBox_PreviewKeyDown;

        Loaded += (s, e) => InputTextBox.Focus();
    }

    private void InputTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // Send on Ctrl+Enter
        if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
        {
            e.Handled = true;
            SendButton_Click(sender, new RoutedEventArgs());
        }
    }

    private async void SendButton_Click(object sender, RoutedEventArgs e)
    {
        var userMessage = InputTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(userMessage) || IsProcessing)
            return;

        try
        {
            IsProcessing = true;

            // Add user message
            Messages.Add(new ChatMessage
            {
                Sender = "You",
                Content = userMessage,
                IsUser = true,
                Timestamp = DateTime.Now,
                Alignment = HorizontalAlignment.Right
            });

            InputTextBox.Clear();
            ScrollToBottom();

            // Get AI response based on selected model
            var selectedModel = ((System.Windows.Controls.ComboBoxItem)ModelSelector.SelectedItem).Content.ToString();
            string response;

            if (selectedModel?.Contains("Claude") == true)
            {
                response = await _claudeService.GetSimpleResponseAsync(userMessage);
            }
            else
            {
                response = await _geminiService.GetSimpleResponseAsync(userMessage);
            }

            // Add AI response
            Messages.Add(new ChatMessage
            {
                Sender = selectedModel?.Contains("Claude") == true ? "Claude" : "Gemini",
                Content = response,
                IsUser = false,
                Timestamp = DateTime.Now,
                Alignment = HorizontalAlignment.Left
            });

            ScrollToBottom();

            _logger.LogInformation("Chat exchange completed. Model: {Model}, UserMessage: {Message}",
                selectedModel, userMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat message");

            Messages.Add(new ChatMessage
            {
                Sender = "System",
                Content = $"❌ Error: {ex.Message}",
                IsUser = false,
                Timestamp = DateTime.Now,
                Alignment = HorizontalAlignment.Left
            });

            ScrollToBottom();
        }
        finally
        {
            IsProcessing = false;
            InputTextBox.Focus();
        }
    }

    private void ScrollToBottom()
    {
        ChatScrollViewer.ScrollToEnd();
    }
}

/// <summary>
/// Represents a chat message in the conversation.
/// </summary>
public class ChatMessage
{
    public string Sender { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsUser { get; set; }
    public DateTime Timestamp { get; set; }
    public HorizontalAlignment Alignment { get; set; }
}
