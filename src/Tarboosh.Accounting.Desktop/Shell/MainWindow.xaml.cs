using System.Windows;
using System.Windows.Input;
using Tarboosh.Accounting.Desktop.Services;
using Tarboosh.Accounting.Desktop.Styles;
using Tarboosh.TabbedWorkspace.Models;
using Tarboosh.UI;

namespace Tarboosh.Accounting.Desktop.Shell;

/// <summary>
/// The shell is now the library's TabbedWindow façade: tabs in the caption row,
/// the orange bar in the header region, floating windows and tear-off handled
/// by the library. Screens are opened through the Screen Catalog with one line.
/// The old hand-built WorkspaceService and FloatingWindowFactory are gone.
/// </summary>
public partial class MainWindow : TabbedWindow
{
    public MainWindow()
    {
        InitializeComponent();
        ThemeManager.ApplyTheme(Application.Current.Resources, WorkspaceTheme.Light);
        TabTheme.Apply(Application.Current.Resources);

        // One catalog for the whole workspace; floating windows inherit it.
        ScreenCatalog = AppScreens.Create(
            openScreen: (key, parameters) => OpenScreenAsync(key, parameters),
            closeTab: async tab => await TabManager.CloseAsync(tab.Id));

        ConfirmUnsavedChangesAsync = ConfirmUnsavedChanges;
        NewTabCommand = new RelayCommand(
            async () => await OpenScreenAsync("sales-invoice", AppScreens.NextInvoice()));

        Loaded += async (_, _) => await OpenScreenAsync("dashboard");
    }

    private static ValueTask<bool> ConfirmUnsavedChanges(
        WorkspaceTab tab, CancellationToken cancellationToken)
    {
        var result = MessageBox.Show(
            $"التبويب «{tab.Title}» فيه تغييرات غير محفوظة.\nإغلاقه بدون حفظ؟",
            "تغييرات غير محفوظة",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        return ValueTask.FromResult(result == MessageBoxResult.Yes);
    }

    // ---------------------------------------------------------------
    // Orange-bar menu actions — every one is a one-line catalog open
    // ---------------------------------------------------------------

    private async void CompanyInfo_Click(object sender, RoutedEventArgs e)
        => await OpenScreenAsync("company-info");

    private async void NewSalesInvoice_Click(object sender, RoutedEventArgs e)
        => await OpenScreenAsync("sales-invoice", AppScreens.NextInvoice());

    private async void NewPurchaseInvoice_Click(object sender, RoutedEventArgs e)
        => await OpenScreenAsync("purchase-invoice");

    private async void SalesReview_Click(object sender, RoutedEventArgs e)
        => await OpenScreenAsync("sales-review");

    private async void ChartOfAccounts_Click(object sender, RoutedEventArgs e)
        => await OpenScreenAsync("chart-of-accounts");

    private async void Items_Click(object sender, RoutedEventArgs e)
        => await OpenScreenAsync("items");

    private async void Customers_Click(object sender, RoutedEventArgs e)
        => await OpenScreenAsync("customers");

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    private sealed class RelayCommand(Func<Task> execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => true;
        public async void Execute(object? parameter) => await execute();
    }
}
