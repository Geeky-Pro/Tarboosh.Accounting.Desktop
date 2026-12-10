using System.Windows;

namespace Tarboosh.DesignSystem;

public enum TbTheme { Light, Dark }

/// <summary>Swaps the colour palette dictionary at runtime. All control styles
/// bind colours with DynamicResource, so no restart or style reload is needed.</summary>
public static class ThemeManager
{
    private static readonly Uri LightUri = new("/Tarboosh.DesignSystem;component/Themes/Colors.Light.xaml", UriKind.Relative);
    private static readonly Uri DarkUri  = new("/Tarboosh.DesignSystem;component/Themes/Colors.Dark.xaml", UriKind.Relative);
    public static TbTheme Current { get; private set; } = TbTheme.Light;

    public static void Apply(TbTheme theme)
    {
        Current = theme;
        var app = Application.Current ?? throw new InvalidOperationException("No application.");
        var target = theme == TbTheme.Dark ? DarkUri : LightUri;
        var root = app.Resources.MergedDictionaries;

        // The palette lives nested inside Theme.xaml, which the host merges into
        // Application resources. Replacing a NESTED merged dictionary does not
        // reliably invalidate DynamicResource lookups for elements already in
        // the tree (seen 2026-12-11: the Gallery only recoloured after
        // navigating to a new page). So: replace the palette in place, then
        // remove and re-add the top-level dictionary that contains it — that
        // raises the resource-change notification every live element needs.
        for (int i = 0; i < root.Count; i++)
        {
            if (!ReplacePalette(root[i], target)) continue;
            var top = root[i];
            root.RemoveAt(i);
            root.Insert(i, top);
            return;
        }
    }

    private static bool ReplacePalette(ResourceDictionary dict, Uri target)
    {
        var dicts = dict.MergedDictionaries;
        for (int i = 0; i < dicts.Count; i++)
        {
            var src = dicts[i].Source?.OriginalString ?? "";
            if (src.Contains("Colors.Light.xaml") || src.Contains("Colors.Dark.xaml"))
            { dicts[i] = new ResourceDictionary { Source = target }; return true; }
            if (ReplacePalette(dicts[i], target)) return true;
        }
        return false;
    }
}
