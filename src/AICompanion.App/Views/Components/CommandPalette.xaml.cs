using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AICompanion.App.Views.Components;

public partial class CommandPalette : UserControl
{
    private readonly ObservableCollection<CommandItem> _allCommands;
    private readonly ObservableCollection<CommandItem> _filteredCommands;

    public event EventHandler<CommandItem>? CommandExecuted;

    public CommandPalette()
    {
        InitializeComponent();

        _allCommands = new ObservableCollection<CommandItem>();
        _filteredCommands = new ObservableCollection<CommandItem>();
        CommandsList.ItemsSource = _filteredCommands;

        InitializeCommands();
    }

    private void InitializeCommands()
    {
        _allCommands.Add(new CommandItem
        {
            Icon = "📊",
            Title = "Go to Dashboard",
            Description = "Navigate to the main dashboard",
            Action = "navigate:dashboard",
            Shortcut = "Ctrl+1"
        });

        _allCommands.Add(new CommandItem
        {
            Icon = "👥",
            Title = "Go to AI Workers",
            Description = "View and manage AI workers",
            Action = "navigate:workers",
            Shortcut = "Ctrl+2"
        });

        _allCommands.Add(new CommandItem
        {
            Icon = "📺",
            Title = "Go to Live Monitor",
            Description = "Monitor AI worker activities in real-time",
            Action = "navigate:monitor",
            Shortcut = "Ctrl+3"
        });

        _allCommands.Add(new CommandItem
        {
            Icon = "📋",
            Title = "Go to Tasks",
            Description = "View and manage tasks",
            Action = "navigate:tasks",
            Shortcut = "Ctrl+4"
        });

        _allCommands.Add(new CommandItem
        {
            Icon = "⚙️",
            Title = "Go to Settings",
            Description = "Configure application settings",
            Action = "navigate:settings",
            Shortcut = "Ctrl+5"
        });

        _allCommands.Add(new CommandItem
        {
            Icon = "🌙",
            Title = "Toggle Dark Mode",
            Description = "Switch between light and dark themes",
            Action = "theme:toggle",
            Shortcut = "Ctrl+Shift+T"
        });

        _allCommands.Add(new CommandItem
        {
            Icon = "🔍",
            Title = "Global Search",
            Description = "Search across all entities",
            Action = "search:global",
            Shortcut = "Ctrl+Shift+F"
        });

        RefreshFilteredCommands();
    }

    public void Show()
    {
        Visibility = Visibility.Visible;
        SearchBox.Text = string.Empty;
        SearchBox.Focus();
        RefreshFilteredCommands();
    }

    public void Hide()
    {
        Visibility = Visibility.Collapsed;
    }

    private void RefreshFilteredCommands(string? filter = null)
    {
        _filteredCommands.Clear();

        var commands = string.IsNullOrWhiteSpace(filter)
            ? _allCommands
            : _allCommands.Where(c =>
                c.Title.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                c.Description.Contains(filter, StringComparison.OrdinalIgnoreCase));

        foreach (var command in commands)
        {
            _filteredCommands.Add(command);
        }

        if (_filteredCommands.Count > 0)
        {
            CommandsList.SelectedIndex = 0;
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        RefreshFilteredCommands(SearchBox.Text);
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Hide();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter)
        {
            ExecuteSelectedCommand();
            e.Handled = true;
        }
        else if (e.Key == Key.Down)
        {
            if (CommandsList.SelectedIndex < _filteredCommands.Count - 1)
            {
                CommandsList.SelectedIndex++;
            }
            e.Handled = true;
        }
        else if (e.Key == Key.Up)
        {
            if (CommandsList.SelectedIndex > 0)
            {
                CommandsList.SelectedIndex--;
            }
            e.Handled = true;
        }
    }

    private void CommandsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Ensure selected item is visible
        if (CommandsList.SelectedItem != null)
        {
            CommandsList.ScrollIntoView(CommandsList.SelectedItem);
        }
    }

    private void CommandsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        ExecuteSelectedCommand();
    }

    private void Overlay_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource == OverlayGrid)
        {
            Hide();
        }
    }

    private void ExecuteSelectedCommand()
    {
        if (CommandsList.SelectedItem is CommandItem command)
        {
            CommandExecuted?.Invoke(this, command);
            Hide();
        }
    }
}

public class CommandItem
{
    public string Icon { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Shortcut { get; set; } = string.Empty;
}
