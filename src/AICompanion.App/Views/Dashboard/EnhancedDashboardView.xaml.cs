using System.Windows.Controls;
using AICompanion.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace AICompanion.App.Views.Dashboard;

/// <summary>
/// Enhanced dashboard view with widgets and quick stats.
/// </summary>
public partial class EnhancedDashboardView : UserControl
{
    public EnhancedDashboardView()
    {
        InitializeComponent();

        // Set DataContext from DI container
        DataContext = App.Services.GetRequiredService<DashboardViewModel>();
    }
}
