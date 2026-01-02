using AICompanion.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace AICompanion.App.Views;

/// <summary>
/// Window for viewing conversation history between AI workers.
/// </summary>
public partial class ConversationHistoryWindow : Window
{
    private readonly ConversationHistoryViewModel _viewModel;

    public ConversationHistoryWindow()
    {
        InitializeComponent();

        _viewModel = App.Services.GetRequiredService<ConversationHistoryViewModel>();
        DataContext = _viewModel;

        Loaded += ConversationHistoryWindow_Loaded;
    }

    private async void ConversationHistoryWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // Load all conversations on window load
        await _viewModel.LoadConversationsAsync();
    }
}
