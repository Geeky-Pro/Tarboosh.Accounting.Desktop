using System.Windows;
using System.Windows.Media;

namespace Tarboosh.Accounting.Desktop.Styles;

/// <summary>
/// Modern tab-strip look for the trial shell, inspired by WinUI TabView:
/// neutral strip, white active tab merging into the content, soft hover,
/// orange identity accent. Applied by overriding the library's Workspace.*
/// theme resources AFTER ThemeManager.ApplyTheme, because ApplyTheme writes
/// its palette directly into Application.Resources.
/// </summary>
public static class TabTheme
{
    public static void Apply(ResourceDictionary resources)
    {
        // Palette — light, neutral, orange accent (app identity).
        resources["Workspace.Surface"] = Brush("#FFD9D9D9");      // strip background
        resources["Workspace.TabSurface"] = Brush("#00000000");   // inactive tab
        resources["Workspace.TabHover"] = Brush("#FFE8E8E8");     // hover
        resources["Workspace.TabActive"] = Brush("#FFC13E04");    // active merges with the orange bar below
        resources["Workspace.TabActiveForeground"] = Brush("#FFFFFFFF");
        resources["Workspace.Border"] = Brush("#FFD6D6D6");
        resources["Workspace.Foreground"] = Brush("#FF1B1B1B");
        resources["Workspace.Muted"] = Brush("#FF616161");
        resources["Workspace.Accent"] = Brush("#FF2563EB");       // pin/dirty stay visible on the orange active tab
        resources["Workspace.DangerHover"] = Brush("#FFFDECEA");
        resources["Workspace.Focus"] = Brush("#FFF26522");
        resources["Workspace.Disabled"] = Brush("#FFBDBDBD");

        // Geometry — rounder, airier tabs like the WinUI gallery.
        resources["Workspace.TabCornerRadius"] = new CornerRadius(10, 10, 0, 0);
        resources["Workspace.TabHeaderMargin"] = new Thickness(0, 6, 3, 0);
        resources["Workspace.TabHeaderPadding"] = new Thickness(12, 5, 12, 5);
        resources["Workspace.TabHeaderMinWidth"] = 130d;
        resources["Workspace.TabHeaderMaxWidth"] = 250d;
    }

    private static SolidColorBrush Brush(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}
