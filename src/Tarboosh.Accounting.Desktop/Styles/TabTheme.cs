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
        resources["Workspace.Surface"] = Brush("#FFF3F3F3");      // strip background
        resources["Workspace.TabSurface"] = Brush("#FFE7E7E7");   // inactive tab
        resources["Workspace.TabHover"] = Brush("#FFDCDCDC");     // hover
        resources["Workspace.TabActive"] = Brush("#FFFFFFFF");    // active merges with content
        resources["Workspace.Border"] = Brush("#FFD6D6D6");
        resources["Workspace.Foreground"] = Brush("#FF1B1B1B");
        resources["Workspace.Muted"] = Brush("#FF616161");
        resources["Workspace.Accent"] = Brush("#FFF26522");       // Tarboosh orange
        resources["Workspace.DangerHover"] = Brush("#FFFDECEA");
        resources["Workspace.Focus"] = Brush("#FFF26522");
        resources["Workspace.Disabled"] = Brush("#FFBDBDBD");

        // Geometry — rounder, airier tabs like the WinUI gallery.
        resources["Workspace.TabCornerRadius"] = new CornerRadius(10, 10, 0, 0);
        resources["Workspace.TabHeaderMargin"] = new Thickness(0, 4, 3, 0);
        resources["Workspace.TabHeaderPadding"] = new Thickness(14, 9, 14, 9);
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
