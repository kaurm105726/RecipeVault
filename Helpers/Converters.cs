using System.Globalization;

namespace RecipeVault.Helpers;

/// <summary>
/// Converts a boolean to one of two string values supplied via ConverterParameter.
/// Parameter format: "TrueString|FalseString"
/// Example: Converter={StaticResource BoolToTextConverter}, ConverterParameter="★ Saved|☆ Save"
/// </summary>
public class BoolToTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool flag = value is bool b && b;
        var parts = (parameter as string ?? "Yes|No").Split('|');
        return flag ? parts[0] : (parts.Length > 1 ? parts[1] : "No");
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts a boolean to its inverse. Used to disable/enable controls based on loading state.
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : true;
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : false;
}

/// <summary>
/// Converts a boolean favourite flag to a star colour.
/// True → Gold, False → Gray.
/// </summary>
public class FavouriteToColourConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? Colors.Gold : Colors.LightGray;
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts a difficulty int (1–5) to a colour for the difficulty badge.
/// </summary>
public class DifficultyToColourConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is int d ? d switch
        {
            1 => Color.FromArgb("#4CAF50"),   // green – very easy
            2 => Color.FromArgb("#8BC34A"),   // light green – easy
            3 => Color.FromArgb("#FF9800"),   // orange – medium
            4 => Color.FromArgb("#FF5722"),   // deep orange – hard
            5 => Color.FromArgb("#F44336"),   // red – expert
            _ => Colors.Gray
        } : Colors.Gray;
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}