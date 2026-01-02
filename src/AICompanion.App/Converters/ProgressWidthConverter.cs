using System.Globalization;
using System.Windows.Data;

namespace AICompanion.App.Converters;

/// <summary>
/// Converts progress percentage (0-100) to pixel width based on container width.
/// </summary>
public class ProgressWidthConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2 || values[0] is not double progress || values[1] is not double containerWidth)
        {
            return 0.0;
        }

        // Clamp progress between 0 and 100
        progress = Math.Max(0, Math.Min(100, progress));

        // Calculate width as percentage of container
        return (progress / 100.0) * containerWidth;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
