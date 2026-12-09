# Tarboosh.Accounting.Desktop (trial shell)

A .NET 10 WPF trial shell for the Tarboosh accounting desktop app, built on the
**Tarboosh.TabbedWorkspace** library: browser-style tabs inside the window title
bar, a fixed orange application menu bar, a dashboard home tab, tear-off floating
windows, and an unsaved-changes close guard — the DEXEF-style experience.

> Status: trial shell. Screens are placeholders except the dashboard and the
> company-info form (layout converted from the old `Frm_Company_Info` Window into
> a UserControl). No database yet.

## Layout of this repo

```
Tarboosh.Accounting.Desktop.sln     (3 projects, all under src/)
nuget.config                        (nuget.org + ../local-nuget feed)
src/Tarboosh.DesignSystem/          (central design system library: tokens, Light/Dark palettes, Tb.* styles, ThemeManager)
src/Tarboosh.DesignSystem.Gallery/  (showcase app for the design system: 8 pages, live Light/Dark + RTL/LTR switches; references the library)
src/Tarboosh.Accounting.Desktop/
├── App.xaml                        (merges the app style dictionaries)
├── Shell/
│   ├── MainWindow.xaml/.cs         (ChromelessWindow shell: tabs | orange bar | content | status bar)
│   └── FloatingWindowFactory.cs    (floating hosts: tab strip + content only)
├── Screens/                        (all screens are UserControl — never Window, never Page)
│   ├── DashboardView               (home tab: pinned, not closable)
│   ├── CompanyInfoView             (singleton screen, dirty tracking + close request)
│   └── PlaceholderView             (stand-in for screens not built yet)
├── Services/
│   └── WorkspaceService.cs         (open-or-activate, open-new, per-tab view cache)
└── Styles/
    ├── Colors.xaml                 (orange/blue palette — replace with exact original values)
    ├── Menu.xaml                   (orange bar styles)
    └── Controls.xaml               (buttons, text boxes, labels, section blocks)
```

## Getting the library

Clone the library repo **next to this one** (the .csproj references it by relative path):

```
Dev/
├── Tarboosh.TabbedWorkspace/       (branch: feature/public-api-productization or main)
└── Tarboosh.Accounting.Desktop/    (this repo)
```

Package mode: pack the library, copy the `.nupkg` files to `../local-nuget`, then
follow the comment inside the `.csproj` to switch from ProjectReference to
PackageReference (`0.1.0-preview.1`).

## Build & run (Windows)

Requires the .NET 10 SDK and Visual Studio 2026 (or equivalent).

```
dotnet restore Tarboosh.Accounting.Desktop.sln
dotnet build   Tarboosh.Accounting.Desktop.sln -c Release
dotnet run --project src/Tarboosh.Accounting.Desktop
```

## How screens work (the rules)

1. Every screen is a **UserControl** registered by content key in
   `MainWindow.RegisterScreenFactories`.
2. Singleton screens (company info, chart of accounts) open through
   `WorkspaceService.OpenOrActivate(id, title, contentKey)` — a second click
   activates the existing tab, even if it was torn off into a floating window.
3. Document screens (invoices) open through `OpenNew(contentKey, title)` — every
   call creates a new tab; pass a document key (`OpenNew(..., "279")`) so the tab
   id becomes `sales-invoice:279`.
4. A screen reports edits by marking its tab `HasUnsavedChanges`; the library's
   async close guard asks the user (Arabic dialog in `MainWindow`) before closing.
5. A screen never closes itself: it raises a close request and the shell closes
   the tab through `TabManager.CloseAsync`.
6. Views are cached per tab id by `WorkspaceService`; switching tabs or tearing a
   tab off never recreates the screen, so in-progress work is preserved.

## Try it

- ملف ← بيانات الشركة → type something → close the tab: you get the unsaved-changes prompt.
- المبيعات ← فاتورة مبيعات جديدة, twice: two independent invoice tabs.
- Drag an invoice tab out of the window: it becomes a floating window; close it
  and its tab returns to the main window.
- Ctrl+W / Ctrl+Tab / Ctrl+Shift+T work like a browser.
