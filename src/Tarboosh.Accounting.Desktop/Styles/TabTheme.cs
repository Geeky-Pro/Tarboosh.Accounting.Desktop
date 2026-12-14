using System.Windows;
using System.Windows.Media;

namespace Tarboosh.Accounting.Desktop.Styles;

/// <summary>
/// App identity only. All strip geometry and palette defaults now come from
/// the library's Chrome-like theme; the single override left is the active
/// tab merging into the orange menu bar below it, with white text and a
/// blue pin/dirty accent that stays visible on orange.
/// </summary>
public static class TabTheme
{
    public static void Apply(ResourceDictionary resources)
    {
        resources["Workspace.TabActive"] = Brush("#FFC13E04");
        resources["Workspace.TabActiveForeground"] = Brush("#FFFFFFFF");
        resources["Workspace.Accent"] = Brush("#FF2563EB");
    }

    private static SolidColorBrush Brush(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}
