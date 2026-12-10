using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Tarboosh.DesignSystem.Gallery.Pages;

/// <summary>Gallery home: hero + category cards that navigate to pages.</summary>
public partial class DashboardPage : UserControl
{
    public event Action<string>? NavigateRequested;

    private static readonly (string Key, string Icon, string Title, string Description)[] Cards =
    [
        ("GuidePage", "Tb.Icon.Check", "دليل الاستخدام", "الإعداد والثيم والقواعد الذهبية بأكواد جاهزة."),
        ("ColorsPage", "Tb.Icon.Palette", "إرشادات التصميم", "الألوان والخطوط والأيقونات — أساس الهوية."),
        ("ButtonsPage", "Tb.Icon.Add", "الإدخال الأساسي", "الأزرار وحقول الإدخال والاختيار والتبديل."),
        ("DataPage", "Tb.Icon.Filter", "البيانات والتخطيط", "الجداول والبطاقات والتنبيهات ونموذج شاشة كاملة."),
        ("ComponentsPage", "Tb.Icon.Refresh", "العناصر المركبة", "FormField وبحث وحالة فارغة وعناوين أقسام وشارات."),
        ("SettingsPage", "Tb.Icon.Settings", "الإعدادات", "الثيم الليلي واتجاه الواجهة."),
    ];

    public DashboardPage()
    {
        InitializeComponent();
        foreach (var (key, iconKey, title, description) in Cards)
            CardsPanel.Children.Add(BuildCard(key, iconKey, title, description));
    }

    private Border BuildCard(string key, string iconKey, string title, string description)
    {
        var stack = new StackPanel();
        var icon = new System.Windows.Shapes.Path { Width = 26, Height = 26, Stretch = Stretch.Uniform, HorizontalAlignment = HorizontalAlignment.Left };
        icon.SetResourceReference(System.Windows.Shapes.Path.DataProperty, iconKey);
        icon.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, "Tb.Brush.Accent");
        stack.Children.Add(icon);
        var heading = new TextBlock { Text = title, Margin = new Thickness(0, 12, 0, 4) };
        heading.SetResourceReference(StyleProperty, "Tb.Heading");
        stack.Children.Add(heading);
        var body = new TextBlock { Text = description, TextWrapping = TextWrapping.Wrap };
        body.SetResourceReference(StyleProperty, "Tb.Muted");
        stack.Children.Add(body);
        var open = new Button { Content = "افتح", Margin = new Thickness(0, 14, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
        open.SetResourceReference(StyleProperty, "Tb.Button.Ghost");
        open.Click += (_, _) => NavigateRequested?.Invoke(key);
        stack.Children.Add(open);

        var card = new Border { Width = 300, Margin = new Thickness(0, 0, 16, 16), Child = stack };
        card.SetResourceReference(StyleProperty, "Tb.Card");
        return card;
    }
}
