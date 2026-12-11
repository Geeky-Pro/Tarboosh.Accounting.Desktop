using System.Windows;
using System.Windows.Controls;
using Tarboosh.Accounting.Desktop.Services;
using Tarboosh.UI;

namespace Tarboosh.Accounting.Desktop.Screens;

/// <summary>
/// The dashboard is an ordinary catalog screen (pinned, not closable).
/// Its shortcuts open screens through the same one-line catalog API as the menu.
/// </summary>
public partial class DashboardView : UserControl
{
    private readonly Func<string, object?, ValueTask<ScreenOpenResult>>? _openScreen;
    private readonly Func<InvoiceParameters>? _nextInvoice;

    // Parameterless constructor satisfies the catalog's TView constraint;
    // the registered ViewFactory always uses the constructor below.
    public DashboardView()
    {
        InitializeComponent();
    }

    public DashboardView(
        Func<string, object?, ValueTask<ScreenOpenResult>> openScreen,
        Func<InvoiceParameters> nextInvoice)
    {
        _openScreen = openScreen;
        _nextInvoice = nextInvoice;
        InitializeComponent();
    }

    private async void CompanyInfo_Click(object sender, RoutedEventArgs e)
        => await _openScreen!("company-info", null);

    private async void NewSalesInvoice_Click(object sender, RoutedEventArgs e)
        => await _openScreen!("sales-invoice", _nextInvoice!());

    private async void ChartOfAccounts_Click(object sender, RoutedEventArgs e)
        => await _openScreen!("chart-of-accounts", null);
}
