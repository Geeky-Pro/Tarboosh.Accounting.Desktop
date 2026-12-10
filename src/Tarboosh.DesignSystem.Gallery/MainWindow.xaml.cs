using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Tarboosh.DesignSystem;
using Tarboosh.DesignSystem.Gallery.Pages;

namespace Tarboosh.DesignSystem.Gallery;

public partial class MainWindow : Window
{
    private sealed record PageInfo(string Key, string Title, string Category, string Icon, string Description);

    // Navigation catalogue, WPF UI Gallery style: categorized pages with icons.
    private static readonly PageInfo[] Pages =
    [
        new("DashboardPage", "الرئيسية", "", "Tb.Icon.Home", "نظرة عامة على نظام تصميم Tarboosh وتصنيفاته."),
        new("GuidePage", "دليل الاستخدام", "", "Tb.Icon.Check", "كيف يستهلك أي مشروع نظام التصميم: الإعداد، الثيم، والقواعد الذهبية."),
        new("ColorsPage", "الألوان والهوية", "إرشادات التصميم", "Tb.Icon.Palette", "الفرش الدلالية Tb.Brush.* بقيمها في الثيمين الفاتح والليلي."),
        new("TypographyPage", "الخطوط والنصوص", "إرشادات التصميم", "Tb.Icon.Text", "IBM Plex Sans Arabic للنصوص، Cairo للعناوين، Tajawal بديلاً — وسلم الأحجام."),
        new("IconsPage", "الأيقونات", "إرشادات التصميم", "Tb.Icon.Grid", "هندسات Tb.Icon.* الجاهزة بمقاس 24×24."),
        new("ButtonsPage", "الأزرار", "الإدخال الأساسي", "Tb.Icon.Add", "أنواع الأزرار وحالاتها وقاعدة الزر الرئيسي الواحد."),
        new("InputsPage", "حقول الإدخال", "الإدخال الأساسي", "Tb.Icon.Edit", "حقول النص وكلمة المرور وحالة الخطأ."),
        new("SelectionPage", "الاختيار والتبديل", "الإدخال الأساسي", "Tb.Icon.Check", "القوائم المنسدلة والتاريخ وخيارات الاختيار."),
        new("DataPage", "الجداول والبيانات", "البيانات والتخطيط", "Tb.Icon.Filter", "جدول البيانات وأشرطة التقدم."),
        new("LayoutPage", "البطاقات والتنبيهات", "البيانات والتخطيط", "Tb.Icon.Grid", "البطاقات وتنبيهات الحالة والتبويبات."),
        new("FormSamplePage", "نموذج شاشة كاملة", "البيانات والتخطيط", "Tb.Icon.Print", "تركيب واقعي لشاشة نموذج من مكونات المكتبة فقط."),
        new("ComponentsPage", "العناصر المركبة", "المكونات", "Tb.Icon.Refresh", "FormField وSearchBox وEmptyState وSectionHeader والشارات."),
        new("SettingsPage", "الإعدادات", "النظام", "Tb.Icon.Settings", "مظهر المعرض: الثيم واتجاه الواجهة."),
    ];

    private readonly Dictionary<string, Func<UserControl>> _factories = new()
    {
        ["DashboardPage"] = () => new DashboardPage(),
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
        ["SettingsPage"] = () => new SettingsPage(),
    };
    private readonly Dictionary<string, UserControl> _cache = new();
    private readonly List<(ListBoxItem Item, TextBlock Label, PageInfo? Page)> _navItems = [];
    private bool _collapsed;

    public MainWindow()
    {
        InitializeComponent();
        BuildNavigation();
        InputBindings.Add(new KeyBinding(new RelayCommand(() => SearchBox.Focus()), Key.F, ModifierKeys.Control));
        SelectPage("DashboardPage");
    }

    private void BuildNavigation()
    {
        string? category = null;
        foreach (var page in Pages)
        {
            if (page.Category != category)
            {
                category = page.Category;
                if (category.Length > 0)
                {
                    var header = new ListBoxItem
                    {
                        Content = new TextBlock { Text = category },
                        IsEnabled = false,
                        FontSize = 11.5,
                        FontWeight = FontWeights.SemiBold,
                        Padding = new Thickness(16, 14, 16, 4),
                    };
                    header.SetResourceReference(ForegroundProperty, "Tb.Brush.TextMuted");
                    Nav.Items.Add(header);
                    _navItems.Add((header, (TextBlock)header.Content, null));
                }
            }

            var label = new TextBlock { Text = page.Title, VerticalAlignment = VerticalAlignment.Center };
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            var icon = new System.Windows.Shapes.Path { Width = 18, Height = 18, Stretch = Stretch.Uniform, Margin = new Thickness(0, 0, 10, 0) };
            icon.SetResourceReference(System.Windows.Shapes.Path.DataProperty, page.Icon);
            icon.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, "Tb.Brush.TextMuted");
            row.Children.Add(icon);
            row.Children.Add(label);
            var item = new ListBoxItem { Content = row, Tag = page.Key, ToolTip = page.Title };
            item.SetResourceReference(StyleProperty, "Tb.NavItem");
            Nav.Items.Add(item);
            _navItems.Add((item, label, page));
        }
    }

    private void SelectPage(string key)
    {
        foreach (var (item, _, page) in _navItems)
            if (page?.Key == key) { Nav.SelectedItem = item; return; }
    }

    private void OnNavChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Nav.SelectedItem is not ListBoxItem { Tag: string key } || Host is null) return;
        var info = Pages.First(p => p.Key == key);
        if (!_cache.TryGetValue(key, out var page))
        {
            page = _factories[key]();
            if (page is DashboardPage dashboard) dashboard.NavigateRequested += SelectPage;
            if (page is SettingsPage settings)
            {
                settings.ThemeRequested += theme => ApplyTheme(theme);
                settings.DirectionRequested += dir => ApplyDirection(dir);
            }
            _cache[key] = page;
        }
        Host.Content = page;
        Breadcrumb.Text = info.Category.Length > 0 ? $"المعرض  /  {info.Category}  /  {info.Title}" : $"المعرض  /  {info.Title}";
        PageTitle.Text = info.Title;
        PageDescription.Text = info.Description;
        StatusText.Text = $"Tarboosh.DesignSystem 0.1.0 — {info.Title}";
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        var query = SearchBox.Text.Trim();
        SearchHint.Visibility = query.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        foreach (var (item, _, page) in _navItems)
            if (page is not null)
                item.Visibility = query.Length == 0 || page.Title.Contains(query) || page.Category.Contains(query)
                    ? Visibility.Visible : Visibility.Collapsed;
        // Hide a category header when none of its pages match.
        for (int i = 0; i < _navItems.Count; i++)
        {
            if (_navItems[i].Page is not null) continue;
            bool anyVisible = false;
            for (int j = i + 1; j < _navItems.Count && _navItems[j].Page is not null; j++)
                anyVisible |= _navItems[j].Item.Visibility == Visibility.Visible;
            _navItems[i].Item.Visibility = anyVisible ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private void OnToggleSidebar(object sender, RoutedEventArgs e)
    {
        _collapsed = !_collapsed;
        SidebarColumn.Width = new GridLength(_collapsed ? 68 : 264);
        BrandPanel.Visibility = _collapsed ? Visibility.Collapsed : Visibility.Visible;
        SearchPanel.Visibility = _collapsed ? Visibility.Collapsed : Visibility.Visible;
        ThemeBtn.Content = _collapsed ? "◐" : (ThemeManager.Current == TbTheme.Dark ? "الوضع النهاري" : "الوضع الليلي");
        foreach (var (_, label, page) in _navItems)
            label.Visibility = _collapsed ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnToggleTheme(object sender, RoutedEventArgs e)
        => ApplyTheme(ThemeManager.Current == TbTheme.Light ? TbTheme.Dark : TbTheme.Light);

    private void ApplyTheme(TbTheme theme)
    {
        ThemeManager.Apply(theme);
        if (!_collapsed) ThemeBtn.Content = theme == TbTheme.Dark ? "الوضع النهاري" : "الوضع الليلي";
    }

    private void ApplyDirection(FlowDirection direction) => FlowDirection = direction;

    private sealed class RelayCommand(Action execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
    }
}
