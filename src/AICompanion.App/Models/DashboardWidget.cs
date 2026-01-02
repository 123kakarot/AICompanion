namespace AICompanion.App.Models;

/// <summary>
/// Base model for dashboard widgets.
/// </summary>
public class DashboardWidget
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Position { get; set; }
    public WidgetSize Size { get; set; } = WidgetSize.Medium;
    public bool IsVisible { get; set; } = true;
}

/// <summary>
/// Widget size options.
/// </summary>
public enum WidgetSize
{
    Small,
    Medium,
    Large
}

/// <summary>
/// Quick stat model for hero section.
/// </summary>
public class QuickStat
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Color { get; set; } = "#667eea";
    public string TrendIcon { get; set; } = string.Empty;
    public string TrendText { get; set; } = string.Empty;
}
