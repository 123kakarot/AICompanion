using System.Windows;
using AICompanion.App.ViewModels;

namespace AICompanion.App.Views;

/// <summary>
/// Interaction logic for AiWorkerGridWindow.xaml
/// </summary>
public partial class AiWorkerGridWindow : Window
{
    private readonly AiWorkerGridViewModel _viewModel;

    public AiWorkerGridWindow(AiWorkerGridViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        GridView.SetViewModel(_viewModel);

        Loaded += OnLoaded;
        Closing += OnClosing;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Initialize the AI worker grid
        await _viewModel.InitializeAsync();
    }

    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        // Stop timers when closing
        _viewModel.StopTimers();
    }
}
