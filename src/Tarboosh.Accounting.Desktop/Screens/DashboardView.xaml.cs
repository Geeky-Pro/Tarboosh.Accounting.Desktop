using System.Windows;
using System.Windows.Controls;
using Tarboosh.Accounting.Desktop.Services;

namespace Tarboosh.Accounting.Desktop.Screens;

/// <summary>
/// The dashboard is an ordinary tab screen (pinned, not closable).
/// Its shortcuts go through the same WorkspaceService as the menu bar.
/// </summary>
public partial class DashboardView : UserControl
{
    private readonly WorkspaceService _service;

    public DashboardView(WorkspaceService service)
    {
        _service = service;
        InitializeComponent();
    }

    private void CompanyInfo_Click(object sender, RoutedEventArgs e)
        => _service.OpenOrActivate("company-info", "بيانات الشركة", "company-info");

    private void NewSalesInvoice_Click(object sender, RoutedEventArgs e)
        => _service.OpenNew("sales-invoice", "فاتورة مبيعات جديدة");

    private void ChartOfAccounts_Click(object sender, RoutedEventArgs e)
        => _service.OpenOrActivate("chart-of-accounts", "شجرة الحسابات", "placeholder");
}
