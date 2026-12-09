using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Tarboosh.TabbedWorkspace;
using Tarboosh.Accounting.Desktop.Screens;
using Tarboosh.Accounting.Desktop.Services;
using Tarboosh.UI;
using Tarboosh.UI.Controls;

namespace Tarboosh.Accounting.Desktop.Shell;

/// <summary>
/// Builds a floating host window: caption row (tab strip + window controls) and a
/// content area. Floating windows intentionally do NOT repeat the orange menu bar;
/// the menus live in the main window only, like detached browser windows.
/// </summary>
public static class FloatingWindowFactory
{
    public static Window Create(WorkspaceWindow workspaceWindow, WorkspaceService service)
    {
        var window = new ChromelessWindow
        {
            Title = "Tarboosh Workspace",
            Width = 980,
            Height = 640,
            MinWidth = 640,
            MinHeight = 420,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Background = (Brush)Application.Current.FindResource("Workspace.Surface")
        };

        var layout = new Grid { FlowDirection = FlowDirection.RightToLeft };
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(44) });
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

        var content = new ContentControl();
        var tabStrip = new TabStrip
        {
            FlowDirection = FlowDirection.RightToLeft,
            Manager = workspaceWindow.TabManager,
            WorkspaceWindowId = workspaceWindow.Id,
            FloatingWindowManager = service.FloatingWindowManager,
            ConfirmUnsavedChangesAsync = service.ConfirmUnsavedChangesAsync
        };
        tabStrip.NewTabRequested += (_, _) => service.OpenNew("sales-invoice", "فاتورة مبيعات جديدة");

        var captionBar = new DockPanel
        {
            Background = (Brush)Application.Current.FindResource("Workspace.TabSurface"),
            LastChildFill = true,
            FlowDirection = FlowDirection.LeftToRight
        };
        var windowControls = new WindowChromeControls();
        DockPanel.SetDock(windowControls, Dock.Left);
        captionBar.Children.Add(windowControls);
        captionBar.Children.Add(tabStrip);

        var contentBorder = new Border
        {
            Margin = new Thickness(12),
            Padding = new Thickness(16),
            CornerRadius = new CornerRadius(8),
            BorderThickness = new Thickness(1),
            BorderBrush = (Brush)Application.Current.FindResource("Workspace.Border"),
            Background = (Brush)Application.Current.FindResource("Workspace.TabActive"),
            Child = content
        };

        Grid.SetRow(captionBar, 0);
        Grid.SetRow(contentBorder, 1);
        layout.Children.Add(captionBar);
        layout.Children.Add(contentBorder);
        window.Content = layout;

        service.RegisterHost(workspaceWindow, content, window);
        return window;
    }
}
