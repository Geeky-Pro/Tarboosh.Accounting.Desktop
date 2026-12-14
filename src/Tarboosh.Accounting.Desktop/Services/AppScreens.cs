using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Tarboosh.Accounting.Desktop.Screens;
using Tarboosh.TabbedWorkspace.Models;
using Tarboosh.UI;

namespace Tarboosh.Accounting.Desktop.Services;

/// <summary>Parameters for one sales-invoice document tab.</summary>
public sealed record InvoiceParameters(int InvoiceId);

/// <summary>
/// The application's screen catalog — every screen registered once at startup
/// (key + title + factory + duplicate policy), opened anywhere with one line:
/// <c>await window.OpenScreenAsync("company-info")</c>.
/// This replaces the trial shell's private WorkspaceService: the pattern we
/// hand-built on 2026-12-09 is now the library's official API (ADR 0012).
/// </summary>
public static class AppScreens
{
    private static int _nextInvoiceNumber = 1;

    /// <param name="openScreen">Opens a screen in the shell window (menu/dashboard shortcuts).</param>
    /// <param name="closeTab">Closes one tab through the shell's tab manager (screen close buttons).</param>
    public static ScreenCatalog Create(
        Func<string, object?, ValueTask<ScreenOpenResult>> openScreen,
        Func<WorkspaceTab, Task> closeTab)
    {
        var catalog = new ScreenCatalog();

        // Dashboard: pinned first, not closable, one instance.
        catalog.RegisterScreen<DashboardView>("dashboard", screen =>
        {
            screen.Title = "الصفحة الرئيسية";
            screen.Icon = LetterIcon("ر", "#F26522");
            screen.IsPinned = true;
            screen.CanClose = false;
            screen.ViewFactory = _ => new DashboardView(openScreen, NextInvoice);
        });

        // Company info: a singleton screen. Parameterless registrations default
        // to ActivateExisting, so opening it twice focuses the same tab.
        catalog.RegisterScreen<CompanyInfoView>("company-info", screen =>
        {
            screen.Title = "بيانات الشركة";
            screen.Icon = LetterIcon("ش", "#2563EB");
            screen.ViewFactory = context =>
            {
                var view = new CompanyInfoView();
                view.DirtyChanged += (_, isDirty) => context.Tab.HasUnsavedChanges = isDirty;
                view.CloseRequested += async (_, _) => await closeTab(context.Tab);
                return view;
            };
        });

        // Sales invoice: a document screen. Identity comes from the invoice
        // number, so the same invoice can never open twice, while different
        // invoices get separate tabs.
        catalog.RegisterScreen<InvoiceParameters, PlaceholderView>("sales-invoice", screen =>
        {
            screen.Icon = LetterIcon("ف", "#16834A");
            screen.TitleSelector = p => $"فاتورة مبيعات #{p.InvoiceId}";
            screen.TabKeySelector = p => $"sales-invoice:{p.InvoiceId}";
            screen.ViewFactory = context =>
                new PlaceholderView($"فاتورة مبيعات #{context.Parameters.InvoiceId}");
        });

        // Placeholder singleton screens until the real ones are built.
        RegisterPlaceholder(catalog, "items", "الأصناف");
        RegisterPlaceholder(catalog, "sales-review", "مراجعة مبيعات");
        RegisterPlaceholder(catalog, "purchase-invoice", "فاتورة مشتريات جديدة");
        // Chart of accounts: first real data screen (Phase 1, read-only
        // against EFA12025 through Tarboosh.Data). Singleton like company info.
        catalog.RegisterScreen<ChartOfAccountsView>("chart-of-accounts", screen =>
        {
            screen.Title = "شجرة الحسابات";
            screen.ViewFactory = _ => new ChartOfAccountsView();
        });
        RegisterPlaceholder(catalog, "customers", "العملاء");

        return catalog;
    }

    /// <summary>Next trial invoice number (stands in for the document counter).</summary>
    public static InvoiceParameters NextInvoice() => new(_nextInvoiceNumber++);

    private static void RegisterPlaceholder(ScreenCatalog catalog, string key, string title)
        => catalog.RegisterScreen<PlaceholderView>(key, screen =>
        {
            screen.Title = title;
            screen.Icon = LetterIcon(title[..1], "#7C3AED");
            screen.ViewFactory = _ => new PlaceholderView(title);
        });

    /// <summary>
    /// Flat letter badge as a tab icon (Chrome favicon-fallback style):
    /// rounded square, identity color, first letter of the screen name.
    /// No icon-font dependency, so it renders identically everywhere.
    /// </summary>
    private static ScreenIcon LetterIcon(string letter, string hex)
    {
        var template = new DataTemplate();
        var border = new FrameworkElementFactory(typeof(Border));
        border.SetValue(Border.WidthProperty, 18d);
        border.SetValue(Border.HeightProperty, 18d);
        border.SetValue(Border.CornerRadiusProperty, new CornerRadius(5));
        border.SetValue(Border.BackgroundProperty,
            new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)));
        var text = new FrameworkElementFactory(typeof(TextBlock));
        text.SetValue(TextBlock.TextProperty, letter);
        text.SetValue(TextBlock.ForegroundProperty, Brushes.White);
        text.SetValue(TextBlock.FontSizeProperty, 11d);
        text.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
        text.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        text.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
        border.AppendChild(text);
        template.VisualTree = border;
        return ScreenIcon.FromTemplate(template);
    }
}
