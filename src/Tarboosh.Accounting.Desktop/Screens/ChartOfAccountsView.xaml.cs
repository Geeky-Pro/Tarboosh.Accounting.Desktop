using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using Tarboosh.Data.Services;

namespace Tarboosh.Accounting.Desktop.Screens;

/// <summary>
/// Chart of accounts, read live from EFA12025 through Tarboosh.Data.
/// First real screen of the trial app (Phase 1): tree + search, no writes.
/// </summary>
public partial class ChartOfAccountsView : UserControl
{
    private readonly IChartOfAccountsService _accounts;

    public ChartOfAccountsView()
    {
        InitializeComponent();
        _accounts = App.Services.GetRequiredService<IChartOfAccountsService>();
        Loaded += async (_, _) => await LoadTreeAsync();
    }

    private async Task LoadTreeAsync()
    {
        StatusText.Text = "جاري تحميل شجرة الحسابات من EFA12025...";
        try
        {
            var roots = await _accounts.GetTreeAsync();
            AccountsTree.ItemsSource = roots;
            StatusText.Text = $"تم التحميل: {CountNodes(roots)} حساباً.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"تعذر الاتصال بالقاعدة: {ex.Message}";
        }
    }

    private async Task SearchAsync()
    {
        var term = SearchBox.Text.Trim();
        if (term.Length == 0)
        {
            await LoadTreeAsync();
            return;
        }

        StatusText.Text = "جاري البحث...";
        try
        {
            var matches = await _accounts.SearchAsync(term);
            AccountsTree.ItemsSource = matches;
            StatusText.Text = $"نتائج البحث عن «{term}»: {matches.Count} حساباً. امسح البحث واضغط بحث لعرض الشجرة كاملة.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"تعذر البحث: {ex.Message}";
        }
    }

    private static int CountNodes(IEnumerable<AccountNode> nodes)
        => nodes.Sum(n => 1 + CountNodes(n.Children));

    private async void Search_Click(object sender, RoutedEventArgs e) => await SearchAsync();

    private async void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            await SearchAsync();
    }
}
