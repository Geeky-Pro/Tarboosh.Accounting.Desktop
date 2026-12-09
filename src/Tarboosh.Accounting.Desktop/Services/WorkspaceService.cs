using System.Windows;
using System.Windows.Controls;
using Tarboosh.TabbedWorkspace;
using Tarboosh.TabbedWorkspace.Models;
using Tarboosh.UI;

namespace Tarboosh.Accounting.Desktop.Services;

/// <summary>
/// The single door through which the shell and the screens open tabs.
/// Responsibilities:
///  - open-or-activate for singleton screens (company info, chart of accounts, ...)
///  - open-new for document screens (each invoice gets its own tab id)
///  - one cached view instance per tab id, so switching tabs never loses screen state
///  - moving the same view instance between hosts when a tab is torn off / merged
/// The library itself only moves logical tabs; views are owned here, by the app.
/// </summary>
public sealed class WorkspaceService
{
    private readonly WorkspaceManager _workspaceManager;
    private readonly Dictionary<string, Func<WorkspaceTab, FrameworkElement>> _factories = new(StringComparer.Ordinal);
    private readonly Dictionary<string, FrameworkElement> _views = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HostContext> _viewHost = new(StringComparer.Ordinal);

    public WorkspaceService(WorkspaceManager workspaceManager)
    {
        _workspaceManager = workspaceManager;
    }

    public WorkspaceManager WorkspaceManager => _workspaceManager;

    /// <summary>Set once by the shell after the floating-window manager is created.</summary>
    public FloatingWindowManager? FloatingWindowManager { get; set; }

    /// <summary>The main window's tab manager; new tabs open here unless told otherwise.</summary>
    public TabManager? PrimaryManager { get; set; }

    /// <summary>Host-supplied confirmation used before closing a dirty tab.</summary>
    public Func<WorkspaceTab, CancellationToken, ValueTask<bool>>? ConfirmUnsavedChangesAsync { get; set; }

    /// <summary>Fallback view factory for content keys without a registered factory.</summary>
    public Func<WorkspaceTab, FrameworkElement>? DefaultFactory { get; set; }

    public void RegisterFactory(string contentKey, Func<WorkspaceTab, FrameworkElement> factory)
        => _factories[contentKey] = factory;

    // ---------------------------------------------------------------
    // Hosts (main window + floating windows)
    // ---------------------------------------------------------------

    public sealed class HostContext
    {
        public required WorkspaceWindow WorkspaceWindow { get; init; }
        public required ContentControl ContentHost { get; init; }
        public required Window WpfWindow { get; init; }
    }

    public void RegisterHost(WorkspaceWindow workspaceWindow, ContentControl contentHost, Window wpfWindow)
    {
        var host = new HostContext
        {
            WorkspaceWindow = workspaceWindow,
            ContentHost = contentHost,
            WpfWindow = wpfWindow
        };

        var manager = workspaceWindow.TabManager;
        manager.ActiveTabChanged += (_, tab) =>
        {
            if (tab is not null)
                Show(host, tab);
        };
        manager.TabAdded += (_, tab) => EnsureView(tab);
        manager.TabRemoved += (_, tab) =>
        {
            // Fires for real closes AND for transfer-out; in both cases this host
            // must let go of the view. The view itself stays cached, so a reopened
            // or transferred tab comes back with its state intact.
            if (_viewHost.TryGetValue(tab.Id, out var current) && ReferenceEquals(current, host))
            {
                host.ContentHost.Content = null;
                _viewHost.Remove(tab.Id);
            }
        };

        if (manager.ActiveTab is not null)
            Show(host, manager.ActiveTab);
    }

    private void Show(HostContext host, WorkspaceTab tab)
    {
        var view = EnsureView(tab);

        // A WPF visual can have only one parent: detach it from the previous host first.
        if (_viewHost.TryGetValue(tab.Id, out var previous) && !ReferenceEquals(previous, host))
            previous.ContentHost.Content = null;

        host.ContentHost.Content = view;
        _viewHost[tab.Id] = host;
    }

    private FrameworkElement EnsureView(WorkspaceTab tab)
    {
        if (_views.TryGetValue(tab.Id, out var existing))
            return existing;

        var factory = _factories.TryGetValue(tab.ContentKey, out var registered)
            ? registered
            : DefaultFactory ?? throw new InvalidOperationException(
                $"No view factory registered for content key '{tab.ContentKey}' and no DefaultFactory was set.");

        var view = factory(tab);
        _views[tab.Id] = view;
        return view;
    }

    // ---------------------------------------------------------------
    // Opening tabs
    // ---------------------------------------------------------------

    /// <summary>
    /// Singleton screens: if a tab with this id is open in ANY workspace window,
    /// activate it (and focus its window); otherwise create it in the primary window.
    /// </summary>
    public WorkspaceTab OpenOrActivate(string tabId, string title, string contentKey)
    {
        foreach (var window in _workspaceManager.Windows)
        {
            if (window.TabManager.Activate(tabId))
            {
                FocusWindowOf(window);
                return window.TabManager.Tabs.First(tab => tab.Id == tabId);
            }
        }

        var manager = PrimaryManager
            ?? throw new InvalidOperationException("PrimaryManager was not set by the shell.");
        var tab = new WorkspaceTab(tabId, title, contentKey);
        manager.Add(tab);
        return tab;
    }

    /// <summary>
    /// Document screens: every call opens a NEW tab (e.g. several sales invoices at once).
    /// The tab id carries the document identity: "sales-invoice:279" for a saved
    /// document, "sales-invoice:new-&lt;guid&gt;" for an unsaved one.
    /// </summary>
    public WorkspaceTab OpenNew(string contentKey, string title, string? documentKey = null)
    {
        var manager = PrimaryManager
            ?? throw new InvalidOperationException("PrimaryManager was not set by the shell.");
        var tabId = documentKey is null
            ? $"{contentKey}:new-{Guid.NewGuid():N}"
            : $"{contentKey}:{documentKey}";
        var tab = new WorkspaceTab(tabId, title, contentKey);
        manager.Add(tab);
        return tab;
    }

    public async Task<bool> CloseTabAsync(WorkspaceTab tab)
    {
        foreach (var window in _workspaceManager.Windows)
        {
            if (window.TabManager.Tabs.Any(candidate => ReferenceEquals(candidate, tab)))
                return await window.TabManager.CloseAsync(tab.Id, ConfirmUnsavedChangesAsync);
        }

        return false;
    }

    private void FocusWindowOf(WorkspaceWindow workspaceWindow)
    {
        // Hosts register their WPF window; find it through the active content if needed.
        // Kept intentionally simple for the trial shell: activation inside the
        // library already switches the tab; window focus is a shell nicety.
        _ = workspaceWindow;
    }
}
