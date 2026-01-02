using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace AICompanion.App.Views.Components;

public partial class BreadcrumbBar : UserControl
{
    public ObservableCollection<BreadcrumbItem> Items { get; }

    public event EventHandler<string>? BreadcrumbClicked;

    public BreadcrumbBar()
    {
        InitializeComponent();
        Items = new ObservableCollection<BreadcrumbItem>();
        BreadcrumbItems.ItemsSource = Items;
    }

    public void SetPath(params BreadcrumbItem[] items)
    {
        Items.Clear();
        foreach (var item in items)
        {
            Items.Add(item);
        }
    }

    private void Breadcrumb_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string target)
        {
            BreadcrumbClicked?.Invoke(this, target);
        }
    }
}

public class BreadcrumbItem
{
    public string Title { get; set; } = string.Empty;
    public string NavigationTarget { get; set; } = string.Empty;
}
