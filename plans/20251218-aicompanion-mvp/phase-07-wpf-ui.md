# Phase 7: WPF UI

## Context Links
- [Main Plan](./plan.md) | [Phase 6: AI Brain](./phase-06-ai-companion-brain.md) | [Phase 8: Webhook](./phase-08-zalo-webhook.md)
- [WPF Patterns Research](./research/researcher-02-wpf-postgres-patterns.md)

## Overview
| Priority | Status | Est. Hours | Dependencies |
|----------|--------|------------|--------------|
| P1 | Pending | 8-10 | Phase 3, 5 |

Implement WPF desktop UI: main window, system tray integration, task list view, companion status display, and settings panel.

## Key Insights (from Research)
- H.NotifyIcon for .NET 8 system tray (no WinForms dependency)
- CommunityToolkit.Mvvm for MVVM boilerplate reduction
- Hide to tray on close, don't exit
- Toast notifications via Microsoft.Toolkit.Uwp.Notifications

## Requirements
- [x] Main window shows companion status and task list
- [x] System tray icon with context menu
- [x] Minimize to tray on window close
- [x] Settings panel for schedule configuration
- [x] Task creation/editing dialog
- [x] Toast notification click brings app to foreground

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                        Views                             │
├──────────────┬──────────────┬───────────────────────────┤
│ MainWindow   │ TaskListView │ SettingsView              │
│ (Shell)      │ (Tasks)      │ (Config)                  │
├──────────────┴──────────────┴───────────────────────────┤
│                      ViewModels                          │
├──────────────┬──────────────┬───────────────────────────┤
│ MainWindowVM │ TaskListVM   │ SettingsVM                │
│              │ TaskItemVM   │                           │
└──────────────┴──────────────┴───────────────────────────┘
                          │
                          ▼
              ┌─────────────────────┐
              │ Services Layer      │
              └─────────────────────┘
```

## Related Code Files

### Create
| File Path | Purpose |
|-----------|---------|
| `C:\...\Views\MainWindow.xaml` | Main window shell |
| `C:\...\Views\MainWindow.xaml.cs` | Code-behind (minimal) |
| `C:\...\Views\TaskListView.xaml` | Task list user control |
| `C:\...\Views\TaskEditDialog.xaml` | Task create/edit dialog |
| `C:\...\Views\SettingsView.xaml` | Settings panel |
| `C:\...\ViewModels\MainWindowViewModel.cs` | Main window logic |
| `C:\...\ViewModels\TaskListViewModel.cs` | Task list logic |
| `C:\...\ViewModels\TaskItemViewModel.cs` | Single task VM |
| `C:\...\ViewModels\SettingsViewModel.cs` | Settings logic |
| `C:\...\Resources\Styles.xaml` | Global styles |
| `C:\...\Resources\icon.ico` | Tray icon |

## MainWindow Implementation

### XAML
```xml
<Window x:Class="AICompanion.App.Views.MainWindow"
        xmlns:ui="using:H.NotifyIcon"
        Title="AICompanion" Height="600" Width="400"
        WindowStartupLocation="CenterScreen">

    <ui:TaskbarIcon x:Name="TrayIcon"
                    IconSource="/Resources/icon.ico"
                    ToolTipText="AICompanion"
                    DoubleClickCommand="{Binding ShowWindowCommand}">
        <ui:TaskbarIcon.ContextMenu>
            <ContextMenu>
                <MenuItem Header="Show" Command="{Binding ShowWindowCommand}"/>
                <Separator/>
                <MenuItem Header="Status: {Binding CompanionStatus}"/>
                <Separator/>
                <MenuItem Header="Exit" Command="{Binding ExitCommand}"/>
            </ContextMenu>
        </ui:TaskbarIcon.ContextMenu>
    </ui:TaskbarIcon>

    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
            <RowDefinition Height="Auto"/>
        </Grid.RowDefinitions>

        <!-- Status Bar -->
        <Border Grid.Row="0" Padding="10" Background="{Binding StatusColor}">
            <TextBlock Text="{Binding StatusText}" FontSize="14"/>
        </Border>

        <!-- Task List -->
        <ContentControl Grid.Row="1" Content="{Binding TaskListView}"/>

        <!-- Action Bar -->
        <StackPanel Grid.Row="2" Orientation="Horizontal" HorizontalAlignment="Right" Margin="10">
            <Button Content="Add Task" Command="{Binding AddTaskCommand}"/>
            <Button Content="Settings" Command="{Binding OpenSettingsCommand}"/>
        </StackPanel>
    </Grid>
</Window>
```

### ViewModel
```csharp
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ICompanionStateService _state;
    private readonly ITaskService _tasks;

    [ObservableProperty]
    private string _statusText = "Resting";

    [ObservableProperty]
    private string _statusColor = "#808080";

    [ObservableProperty]
    private TaskListViewModel _taskListView;

    public MainWindowViewModel(
        ICompanionStateService state,
        ITaskService tasks,
        TaskListViewModel taskListVm)
    {
        _state = state;
        _tasks = tasks;
        TaskListView = taskListVm;

        _state.StatusChanged += OnStatusChanged;
    }

    [RelayCommand]
    private void ShowWindow()
    {
        Application.Current.MainWindow.Show();
        Application.Current.MainWindow.WindowState = WindowState.Normal;
        Application.Current.MainWindow.Activate();
    }

    [RelayCommand]
    private void Exit()
    {
        Application.Current.Shutdown();
    }

    [RelayCommand]
    private async Task AddTask()
    {
        var dialog = new TaskEditDialog();
        if (dialog.ShowDialog() == true)
        {
            await _tasks.CreateTaskAsync(dialog.Result);
            await TaskListView.RefreshAsync();
        }
    }

    private void OnStatusChanged(CompanionStatus status)
    {
        StatusText = status.ToString();
        StatusColor = status == CompanionStatus.Active ? "#4CAF50" : "#808080";
    }
}
```

## System Tray Behavior

```csharp
// MainWindow.xaml.cs
protected override void OnClosing(CancelEventArgs e)
{
    e.Cancel = true; // Prevent actual close
    this.Hide();     // Minimize to tray
    base.OnClosing(e);
}

// App.xaml.cs
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Register toast notification handler
        ToastNotificationManagerCompat.OnActivated += args =>
        {
            Dispatcher.Invoke(() =>
            {
                MainWindow.Show();
                MainWindow.WindowState = WindowState.Normal;
                MainWindow.Activate();
            });
        };

        base.OnStartup(e);
    }
}
```

## Implementation Steps

1. Create `MainWindow.xaml` with basic layout
2. Create `MainWindowViewModel` with DI
3. Implement system tray icon with H.NotifyIcon
4. Implement hide-to-tray on close
5. Create `TaskListView` user control
6. Create `TaskListViewModel` with observable collection
7. Create `TaskEditDialog` for task creation
8. Create `SettingsView` for schedule config
9. Implement toast notification click handler
10. Style with consistent theme

## Todo List
- [ ] Create MainWindow.xaml
- [ ] Create MainWindowViewModel
- [ ] Implement system tray icon
- [ ] Implement hide-to-tray
- [ ] Create TaskListView
- [ ] Create TaskListViewModel
- [ ] Create TaskEditDialog
- [ ] Create SettingsView
- [ ] Implement toast click handler
- [ ] Apply styles and theming

## Success Criteria
- App starts and shows main window
- System tray icon visible
- Close button hides to tray
- Tray double-click shows window
- Task list displays correctly
- Add task dialog works
- Toast click activates window

## Risk Assessment
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Tray icon not showing | Low | High | Test on clean Windows |
| Toast notifications blocked | Medium | Medium | Check Windows settings |
| UI thread blocking | Medium | Medium | Use async commands |

## Security Considerations
- Don't display sensitive data in toast notifications
- Validate user input in dialogs
- Handle window closing gracefully

## Next Steps
After completion: Proceed to [Phase 8: Zalo Webhook](./phase-08-zalo-webhook.md)
