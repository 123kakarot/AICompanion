using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace AICompanion.App.Views.Components;

public partial class NotificationCenter : UserControl
{
    private readonly ILogger<NotificationCenter> _logger;
    private readonly ObservableCollection<Notification> _allNotifications;
    private readonly ObservableCollection<Notification> _filteredNotifications;
    private string _currentFilter = "All";

    public NotificationCenter()
    {
        InitializeComponent();
        _logger = App.Services.GetRequiredService<ILogger<NotificationCenter>>();

        _allNotifications = new ObservableCollection<Notification>();
        _filteredNotifications = new ObservableCollection<Notification>();
        NotificationsList.ItemsSource = _filteredNotifications;

        LoadSampleNotifications();
        UpdateNotificationCount();
    }

    private void LoadSampleNotifications()
    {
        // Sample notifications for demonstration
        var notifications = new[]
        {
            new Notification
            {
                Id = 1,
                Title = "New Project Created",
                Message = "Project 'AI Chat System' has been successfully created by Admin",
                Type = NotificationType.Success,
                Category = "Projects",
                Icon = "✅",
                IsRead = false,
                Priority = 1,
                CreatedAt = DateTime.Now.AddMinutes(-5)
            },
            new Notification
            {
                Id = 2,
                Title = "Worker Started Task",
                Message = "AI Worker 'CodeGen-01' has started working on Task #42",
                Type = NotificationType.Info,
                Category = "Workers",
                Icon = "🤖",
                IsRead = false,
                Priority = 1,
                CreatedAt = DateTime.Now.AddMinutes(-12)
            },
            new Notification
            {
                Id = 3,
                Title = "High CPU Usage Detected",
                Message = "Worker 'DataProcessor-03' is using 95% CPU for the past 10 minutes",
                Type = NotificationType.Warning,
                Category = "Performance",
                Icon = "⚠️",
                IsRead = false,
                Priority = 2,
                CreatedAt = DateTime.Now.AddMinutes(-18)
            },
            new Notification
            {
                Id = 4,
                Title = "Task Completed",
                Message = "Task 'Database Migration' has been completed successfully",
                Type = NotificationType.Success,
                Category = "Tasks",
                Icon = "🎉",
                IsRead = true,
                Priority = 1,
                CreatedAt = DateTime.Now.AddHours(-2)
            },
            new Notification
            {
                Id = 5,
                Title = "Error in Code Execution",
                Message = "Worker 'API-Builder-02' encountered an error: NullReferenceException",
                Type = NotificationType.Error,
                Category = "Errors",
                Icon = "❌",
                IsRead = true,
                Priority = 3,
                CreatedAt = DateTime.Now.AddHours(-3)
            }
        };

        foreach (var notification in notifications)
        {
            _allNotifications.Add(notification);
        }

        RefreshFilteredNotifications();
    }

    public void Show()
    {
        Visibility = Visibility.Visible;

        // Slide-in animation
        var slideIn = new DoubleAnimation
        {
            From = 400,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };

        var translateTransform = new System.Windows.Media.TranslateTransform();
        NotificationPanel.RenderTransform = translateTransform;
        translateTransform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideIn);

        _logger.LogInformation("Notification center opened");
    }

    public void Hide()
    {
        // Slide-out animation
        var slideOut = new DoubleAnimation
        {
            From = 0,
            To = 400,
            Duration = TimeSpan.FromMilliseconds(250),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
        };

        slideOut.Completed += (s, e) => Visibility = Visibility.Collapsed;

        var translateTransform = NotificationPanel.RenderTransform as System.Windows.Media.TranslateTransform
                                 ?? new System.Windows.Media.TranslateTransform();
        NotificationPanel.RenderTransform = translateTransform;
        translateTransform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideOut);

        _logger.LogInformation("Notification center closed");
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Hide();
    }

    private void Overlay_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource == OverlayGrid)
        {
            Hide();
        }
    }

    private void Filter_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.Tag is string filter)
        {
            _currentFilter = filter;
            RefreshFilteredNotifications();
            _logger.LogInformation("Notification filter changed to: {Filter}", filter);
        }
    }

    private void RefreshFilteredNotifications()
    {
        _filteredNotifications.Clear();

        var notifications = _currentFilter switch
        {
            "Unread" => _allNotifications.Where(n => !n.IsRead),
            "Important" => _allNotifications.Where(n => n.Priority >= 2),
            _ => _allNotifications
        };

        foreach (var notification in notifications.OrderByDescending(n => n.CreatedAt))
        {
            _filteredNotifications.Add(notification);
        }

        UpdateNotificationCount();
        EmptyState.Visibility = _filteredNotifications.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateNotificationCount()
    {
        var unreadCount = _allNotifications.Count(n => !n.IsRead);
        TxtNotificationCount.Text = unreadCount == 0 ? "All caught up"
            : unreadCount == 1 ? "1 unread"
            : $"{unreadCount} unread";
    }

    private void MarkAllRead_Click(object sender, RoutedEventArgs e)
    {
        foreach (var notification in _allNotifications.Where(n => !n.IsRead))
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.Now;
        }

        RefreshFilteredNotifications();
        _logger.LogInformation("Marked all notifications as read");
        MessageBox.Show("All notifications marked as read", "Success",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Notification_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.Tag is Notification notification)
        {
            if (!notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
                RefreshFilteredNotifications();
            }

            _logger.LogInformation("Notification clicked: {Title}", notification.Title);

            var details = $"{notification.Title}\n\n{notification.Message}\n\n" +
                         $"Category: {notification.Category}\n" +
                         $"Time: {notification.CreatedAt:MMM dd, yyyy HH:mm}\n" +
                         $"Priority: {(notification.Priority switch
                         {
                             0 => "Low",
                             1 => "Normal",
                             2 => "High",
                             3 => "Critical",
                             _ => "Unknown"
                         })}";

            MessageBox.Show(details, "Notification Details",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public int GetUnreadCount()
    {
        return _allNotifications.Count(n => !n.IsRead);
    }

    public void AddNotification(Notification notification)
    {
        _allNotifications.Insert(0, notification);
        RefreshFilteredNotifications();
        _logger.LogInformation("New notification added: {Title}", notification.Title);
    }
}
