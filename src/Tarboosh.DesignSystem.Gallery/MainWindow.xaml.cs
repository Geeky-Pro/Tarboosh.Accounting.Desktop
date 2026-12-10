using System.Windows;
using System.Windows.Controls;
using Tarboosh.DesignSystem;
using Tarboosh.DesignSystem.Gallery.Pages;

namespace Tarboosh.DesignSystem.Gallery;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, Func<UserControl>> _factories = new()
    {
        ["GuidePage"] = () => new GuidePage(),
        ["ColorsPage"] = () => new ColorsPage(),
        ["TypographyPage"] = () => new TypographyPage(),
        ["ButtonsPage"] = () => new ButtonsPage(),
        ["InputsPage"] = () => new InputsPage(),
        ["SelectionPage"] = () => new SelectionPage(),
        ["DataPage"] = () => new DataPage(),
        ["LayoutPage"] = () => new LayoutPage(),
        ["FormSamplePage"] = () => new FormSamplePage(),
        ["IconsPage"] = () => new IconsPage(),
        ["ComponentsPage"] = () => new ComponentsPage(),
    };
    private readonly Dictionary<string, UserControl> _cache = new();

    public MainWindow() => InitializeComponent();

    private void OnNavChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Nav.SelectedItem is not ListBoxItem item || Host is null) return;
        var key = (string)item.Tag;
        if (!_cache.TryGetValue(key, out var page)) { page = _factories[key](); _cache[key] = page; }
        Host.Content = page;
        StatusText.Text = $"Tarboosh.DesignSystem 0.1.0 — {item.Content}";
    }

    private void OnToggleTheme(object sender, RoutedEventArgs e)
    {
        var next = ThemeManager.Current == TbTheme.Light ? TbTheme.Dark : TbTheme.Light;
        ThemeManager.Apply(next);
        ThemeBtn.Content = next == TbTheme.Dark ? "الوضع النهاري" : "الوضع الليلي";
    }

    private void OnToggleDirection(object sender, RoutedEventArgs e)
    {
        FlowDirection = FlowDirection == FlowDirection.RightToLeft ? FlowDirection.LeftToRight : FlowDirection.RightToLeft;
        DirBtn.Content = FlowDirection == FlowDirection.RightToLeft ? "LTR" : "RTL";
    }
}
