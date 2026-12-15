using System.Windows;

namespace Tarboosh.DesignSystem;

/// <summary>Switches the semantic token dictionary between light and dark.</summary>
public static class ThemeManager
{
    public enum Theme { Light, Dark }

    public static Theme Current { get; private set; } = Theme.Light;

    public static void Apply(Theme theme)
    {
        var app = Application.Current
            ?? throw new InvalidOperationException("No WPF Application is running.");
        var source = new Uri(
            $"/Tarboosh.DesignSystem;component/Tokens/Semantic.{theme}.xaml",
            UriKind.Relative);
        var next = new ResourceDictionary { Source = source };
        var merged = app.Resources.MergedDictionaries;
        for (var i = 0; i < merged.Count; i++)
        {
            if (merged[i].Source?.OriginalString.Contains("Semantic.") == true)
            {
                merged[i] = next;
                Current = theme;
                return;
            }
        }
        merged.Add(next);
        Current = theme;
    }

    public static void Toggle() =>
        Apply(Current == Theme.Light ? Theme.Dark : Theme.Light);
}
