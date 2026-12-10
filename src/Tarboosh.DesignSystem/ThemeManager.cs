using System.Collections.ObjectModel;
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
        var dicts = app.Resources.MergedDictionaries;
        // Theme.xaml is merged into App resources; search nested dictionaries too.
        Replace(dicts, target);
    }

    private static bool Replace(Collection<ResourceDictionary> dicts, Uri target)
    {
        for (int i = 0; i < dicts.Count; i++)
        {
            var src = dicts[i].Source?.OriginalString ?? "";
            if (src.Contains("Colors.Light.xaml") || src.Contains("Colors.Dark.xaml"))
            { dicts[i] = new ResourceDictionary { Source = target }; return true; }
            if (Replace(dicts[i].MergedDictionaries, target)) return true;
        }
        return false;
    }
}
