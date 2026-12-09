using System.Windows;
using Tarboosh.TabbedWorkspace;
using Tarboosh.TabbedWorkspace.Models;
using Tarboosh.Accounting.Desktop.Screens;
using Tarboosh.Accounting.Desktop.Services;
using Tarboosh.UI;

namespace Tarboosh.Accounting.Desktop.Shell;

/// <summary>
/// The shell: caption row with tabs, the fixed orange menu bar, the active tab's
/// content, and the status bar. Screens never see the shell; they only talk to
/// <see cref="WorkspaceService"/>.
/// </summary>
public partial class MainWindow : ChromelessWindow
{
    private readonly WorkspaceManager _workspaceManager = new();
    private readonly WorkspaceWindow _mainWorkspaceWindow;
    private readonly WorkspaceService _service;
    private readonly FloatingWindowManager _floatingWindowManager;

    // Bound from MainWindow.xaml (TabStrip)
    public TabManager TabManager => _mainWorkspaceWindow.TabManager;
    public WorkspaceWindow MainWorkspaceWindow => _mainWorkspaceWindow;
    public FloatingWindowManager FloatingWindowManager => _floatingWindowManager;

    public MainWindow()
    {
        _mainWorkspaceWindow = _workspaceManager.CreateWindow("main");
        _service = new WorkspaceService(_workspaceManager);
        _floatingWindowManager = new FloatingWindowManager(
            _workspaceManager,
            workspaceWindow => FloatingWindowFactory.Create(workspaceWindow, _service));
        _service.FloatingWindowManager = _floatingWindowManager;
        _service.PrimaryManager = _mainWorkspaceWindow.TabManager;
        _service.ConfirmUnsavedChangesAsync = ConfirmUnsavedChangesAsync;

        InitializeComponent();
        DataContext = this;
        ThemeManager.ApplyTheme(Application.Current.Resources, WorkspaceTheme.Light);
        _floatingWindowManager.RegisterPrimaryWindow(_mainWorkspaceWindow.Id, this);
        _service.RegisterHost(_mainWorkspaceWindow, ActiveContent, this);

        RegisterScreenFactories();

        WorkspaceTabs.ConfirmUnsavedChangesAsync = ConfirmUnsavedChangesAsync;
        WorkspaceTabs.NewTabRequested += (_, _) => _service.OpenNew("sales-invoice", "فاتورة مبيعات جديدة");
        Closing += (_, _) => _floatingWindowManager.Shutdown();

        // The dashboard is a tab like any other — pinned first and not closable.
        TabManager.Add(new WorkspaceTab("dashboard", "الصفحة الرئيسية", "dashboard",
            isPinned: true, canClose: false));
    }

    private void RegisterScreenFactories()
    {
        _service.RegisterFactory("dashboard", _ => new DashboardView(_service));
        _service.RegisterFactory("company-info", tab =>
        {
            var view = new CompanyInfoView();
            view.DirtyChanged += (_, isDirty) => tab.HasUnsavedChanges = isDirty;
            view.CloseRequested += async (_, _) => await _service.CloseTabAsync(tab);
            return view;
        });
        _service.DefaultFactory = tab => new PlaceholderView(tab.Title);
    }

    private static ValueTask<bool> ConfirmUnsavedChangesAsync(WorkspaceTab tab, CancellationToken cancellationToken)
    {
        var result = MessageBox.Show(
            $"التبويب «{tab.Title}» فيه تغييرات غير محفوظة.\nإغلاقه بدون حفظ؟",
            "تغييرات غير محفوظة",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        return ValueTask.FromResult(result == MessageBoxResult.Yes);
    }

    // ---------------------------------------------------------------
    // Orange-bar menu actions — every one goes through WorkspaceService
    // ---------------------------------------------------------------

    private void CompanyInfo_Click(object sender, RoutedEventArgs e)
        => _service.OpenOrActivate("company-info", "بيانات الشركة", "company-info");

    private void NewSalesInvoice_Click(object sender, RoutedEventArgs e)
        => _service.OpenNew("sales-invoice", "فاتورة مبيعات جديدة");

    private void NewPurchaseInvoice_Click(object sender, RoutedEventArgs e)
        => _service.OpenNew("purchase-invoice", "فاتورة مشتريات جديدة");

    private void SalesReview_Click(object sender, RoutedEventArgs e)
        => _service.OpenOrActivate("sales-review", "مراجعة مبيعات", "placeholder");

    private void ChartOfAccounts_Click(object sender, RoutedEventArgs e)
        => _service.OpenOrActivate("chart-of-accounts", "شجرة الحسابات", "placeholder");

    private void Items_Click(object sender, RoutedEventArgs e)
        => _service.OpenOrActivate("items", "الأصناف", "placeholder");

    private void Customers_Click(object sender, RoutedEventArgs e)
        => _service.OpenOrActivate("customers", "العملاء", "placeholder");

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}
