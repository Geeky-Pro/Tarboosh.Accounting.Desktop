using System.Windows;
using System.Windows.Media;

namespace Tarboosh.Accounting.Desktop.Styles;

/// <summary>
/// Tab-strip look aligned with Smart_Acc_Software_Form_2022: pale blue-grey
/// strip (#ECF1F5), white active tab merging into the content, navy text
/// (#0F1F34), burnt-orange accent (#C13E04) — the original shell's palette. Applied by overriding the library's Workspace.*
/// theme resources AFTER ThemeManager.ApplyTheme, because ApplyTheme writes
/// its palette directly into Application.Resources.
/// </summary>
public static class TabTheme
{
    public static void Apply(ResourceDictionary resources)
    {
        // Palette — light, neutral, orange accent (app identity).
        resources["Workspace.Surface"] = Brush("#FFECF1F5");      // strip background
        resources["Workspace.TabSurface"] = Brush("#FFDDE6ED");   // inactive tab
        resources["Workspace.TabHover"] = Brush("#FFEFF6FC");     // hover
        resources["Workspace.TabActive"] = Brush("#FFFFFFFF");    // active merges with content
        resources["Workspace.Border"] = Brush("#FFDDE6ED");
        resources["Workspace.Foreground"] = Brush("#FF0F1F34");
        resources["Workspace.Muted"] = Brush("#FF5B6B7F");
        resources["Workspace.Accent"] = Brush("#FFC13E04");       // Tarboosh orange
        resources["Workspace.DangerHover"] = Brush("#FFFDECEA");
        resources["Workspace.Focus"] = Brush("#FFC13E04");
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
