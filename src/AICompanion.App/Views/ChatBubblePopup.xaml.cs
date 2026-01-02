using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Views;

/// <summary>
/// Facebook-style chat bubble popup for quick AI conversations.
/// </summary>
public partial class ChatBubblePopup : UserControl, INotifyPropertyChanged
{
    private readonly IClaudeService? _claudeService;
    private readonly IGeminiService? _geminiService;
    private readonly ILogger<ChatBubblePopup>? _logger;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Event raised when the chat bubble is closed.
    /// </summary>
    public event EventHandler? BubbleClosed;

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

    public ChatBubblePopup()
    {
        InitializeComponent();
        DataContext = this;

        try
        {
            _claudeService = App.Services.GetRequiredService<IClaudeService>();
            _geminiService = App.Services.GetRequiredService<IGeminiService>();
            _logger = App.Services.GetRequiredService<ILogger<ChatBubblePopup>>();
        }
        catch
        {
            // Services might not be available during design time
        }

        // Add welcome message
        Messages.Add(new ChatMessage
        {
            Sender = "AI Assistant",
            Content = "👋 Hi! I'm your AI assistant. How can I help you today?",
            IsUser = false,
            Timestamp = DateTime.Now,
            Alignment = HorizontalAlignment.Left
        });

        // Handle Enter key to send message
        Loaded += (s, e) =>
        {
            InputTextBox.PreviewKeyDown += InputTextBox_PreviewKeyDown;
            InputTextBox.Focus();

            // Animate slide in
            SlideIn();
        };
    }

    /// <summary>
    /// Slide in animation when chat bubble appears.
    /// </summary>
    public void SlideIn()
    {
        var slideIn = new DoubleAnimation
        {
            From = 700,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(400),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        SlideTransform.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, slideIn);
    }

    /// <summary>
    /// Slide out animation when chat bubble is closed.
    /// </summary>
    public void SlideOut(Action? onComplete = null)
    {
        var slideOut = new DoubleAnimation
        {
            From = 0,
            To = 700,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        slideOut.Completed += (s, e) =>
        {
            Visibility = Visibility.Collapsed;
            onComplete?.Invoke();
        };

        SlideTransform.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, slideOut);
    }

    private void InputTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // Send on Enter (without modifier)
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            SendButton_Click(sender, new RoutedEventArgs());
        }
    }

    private async void SendButton_Click(object sender, RoutedEventArgs e)
    {
        var userMessage = InputTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(userMessage) || IsProcessing || _claudeService == null)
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

            // Get AI response (use Gemini if Claude service unavailable)
            string response;
            if (_claudeService != null && !string.IsNullOrEmpty(userMessage))
            {
                try
                {
                    response = await _claudeService.GetSimpleResponseAsync(userMessage);
                }
                catch (Exception)
                {
                    // Fallback to Gemini if Claude fails
                    response = _geminiService != null
                        ? await _geminiService.GetSimpleResponseAsync(userMessage)
                        : "Sorry, AI service is not available. Please configure API keys.";
                }
            }
            else
            {
                response = _geminiService != null
                    ? await _geminiService.GetSimpleResponseAsync(userMessage)
                    : "Sorry, AI service is not available. Please configure API keys.";
            }

            // Add AI response
            Messages.Add(new ChatMessage
            {
                Sender = "AI Assistant",
                Content = response,
                IsUser = false,
                Timestamp = DateTime.Now,
                Alignment = HorizontalAlignment.Left
            });

            ScrollToBottom();

            _logger?.LogInformation("Chat bubble exchange completed. UserMessage: {Message}", userMessage);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error processing chat message in bubble");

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

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        SlideOut(() =>
        {
            // Notify parent that bubble is closed
            BubbleClosed?.Invoke(this, EventArgs.Empty);
        });
    }

    private void ScrollToBottom()
    {
        ChatScrollViewer.ScrollToEnd();
    }
}
