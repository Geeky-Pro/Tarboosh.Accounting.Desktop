using System.Windows;

namespace Tarboosh.DesignSystem;

public enum TbTheme { Light, Dark }

/// <summary>
/// Switches light/dark for BOTH token generations that live in this
/// assembly: the original Tb.* palette (Themes/Colors.Light|Dark.xaml,
/// nested inside Themes/Theme.xaml) and the new semantic tokens
/// (Tokens/Semantic.Light|Dark.xaml, nested inside Themes/Generic.xaml).
/// All styles bind colours with DynamicResource, so no restart is needed.
/// The TbTheme API is kept because the app shell and the Gallery already
/// call ThemeManager.Apply(TbTheme) / ThemeManager.Current.
/// </summary>
public static class ThemeManager
{
    public enum Theme { Light, Dark }

    public static TbTheme Current { get; private set; } = TbTheme.Light;

    public static void Apply(Theme theme) =>
        Apply(theme == Theme.Dark ? TbTheme.Dark : TbTheme.Light);

    public static void Toggle() =>
        Apply(Current == TbTheme.Light ? TbTheme.Dark : TbTheme.Light);

    public static void Apply(TbTheme theme)
    {
        Current = theme;
        var app = Application.Current
            ?? throw new InvalidOperationException("No WPF Application is running.");
        var root = app.Resources.MergedDictionaries;

        var paletteUri = new Uri(
            $"/Tarboosh.DesignSystem;component/Themes/Colors.{theme}.xaml",
            UriKind.Relative);
        var semanticUri = new Uri(
            $"/Tarboosh.DesignSystem;component/Tokens/Semantic.{theme}.xaml",
            UriKind.Relative);

        var semanticHandled = false;
        for (int i = 0; i < root.Count; i++)
        {
            var src = root[i].Source?.OriginalString ?? "";
            if (src.Contains("Semantic."))
            {
                root[i] = new ResourceDictionary { Source = semanticUri };
                semanticHandled = true;
                continue;
            }

            // The palettes live nested inside Theme.xaml / Generic.xaml.
            // Replacing a NESTED merged dictionary does not reliably
            // invalidate DynamicResource lookups for elements already in
            // the tree (seen 2026-12-11), so after replacing in place we
            // remove and re-add the top-level dictionary that contains
            // it — that raises the resource-change notification.
            var changed = ReplaceNested(root[i], "Colors.", paletteUri);
            if (ReplaceNested(root[i], "Semantic.", semanticUri))
            {
                changed = true;
                semanticHandled = true;
            }
            if (!changed) continue;
            var top = root[i];
            root.RemoveAt(i);
            root.Insert(i, top);
        }

        if (!semanticHandled)
            root.Add(new ResourceDictionary { Source = semanticUri });
    }

    private static bool ReplaceNested(ResourceDictionary dict, string marker, Uri target)
    {
        var dicts = dict.MergedDictionaries;
        for (int i = 0; i < dicts.Count; i++)
        {
            var src = dicts[i].Source?.OriginalString ?? "";
            if (src.Contains(marker))
            {
                dicts[i] = new ResourceDictionary { Source = target };
                return true;
            }
            if (ReplaceNested(dicts[i], marker, target)) return true;
        }
        return false;
    }
}
