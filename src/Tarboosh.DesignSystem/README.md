# Tarboosh.DesignSystem — structure

> The governing plan (references, token/color/type/layout rules, component
> waves, roadmap and open founder decisions) lives in
> [DESIGN_SYSTEM_PLAN.md](DESIGN_SYSTEM_PLAN.md).

A layered WPF design system. Each layer only depends on the layers above it;
a screen in any host app should only ever touch layers 2–5, never layer 0–1
values directly.

```
Tarboosh.DesignSystem/
├── Themes/
│   ├── Theme.xaml            PUBLIC ENTRY — host apps merge only this file
│   ├── Primitives.xaml       Layer 0: raw palette scales (Tb.Color.*) — never use from screens
│   ├── Tokens.xaml           Layer 1: typography, spacing scale, radii, control height (Tb.FontSize.* …)
│   ├── Colors.Light.xaml     Layer 2: semantic brushes, Light (Tb.Brush.*)
│   ├── Colors.Dark.xaml      Layer 2: semantic brushes, Dark — SAME keys, swapped by ThemeManager
│   ├── Icons.xaml            Layer 3: icon geometries 24×24 (Tb.Icon.*)
│   ├── Controls/             Layer 4: one file per control family, keys Tb.<Control>[.<Variant>]
│   │   ├── Text.xaml         Title / Heading / Body / Muted / FieldLabel / ErrorText
│   │   ├── Button.xaml       Primary / Accent / Danger / Secondary / Ghost
│   │   ├── Input.xaml        TextBox (+Error) / PasswordBox / ComboBox / DatePicker / CheckBox / RadioButton
│   │   ├── Data.xaml         DataGrid / ListBox / ProgressBar
│   │   ├── Layout.xaml       Card / Alert.* / ToolBar / TabControl / Separator
│   │   ├── Menu.xaml         Menu / TopMenuItem / ContextMenu / StatusBar
│   │   ├── Navigation.xaml   TreeView / Expander / NavItem / TabItem
│   │   ├── Feedback.xaml     ToolTip / ProgressBar.Small / Slider
│   │   └── Scroll.xaml       ScrollBar / ScrollViewer (sizing only, no custom template yet)
│   └── Components.xaml       Layer 4b: Badge (+Success/Warning/Danger/Info) / BadgeText / Chip
├── Controls/                 Layer 5: composite controls (real UserControls, code + XAML)
│   ├── FormField             Label + input + error as one unit (Label / Error DPs)
│   ├── SearchBox             Search input + clear button (Text DP, two-way)
│   ├── EmptyState            Icon + title + message + action slot (Title / Message / Icon DPs)
│   └── SectionHeader         Section title + description (Title / Description DPs)
├── Converters/               BooleanToVisibility / NullOrEmptyToVisibility / InverseBoolean
├── Assets/Fonts/          Embedded fonts (OFL, owner decision 2026-12-11):
│                             IBM Plex Sans Arabic = Tb.FontFamily (body/UI),
│                             Cairo = Tb.FontFamily.Heading, Tajawal = Tb.FontFamily.Alt.
│                             Includes are conditional: without the files the library
│                             builds and runs, falling back to Segoe UI / Tahoma.
└── ThemeManager.cs           Apply(TbTheme.Light | Dark) — live palette swap, no restart
```

## Naming rules

- Every public resource key starts with `Tb.` — no exceptions, no collisions
  with host-app resources.
- Variants are suffixes: `Tb.Button.Danger`, `Tb.TextBox.Error`,
  `Tb.Badge.Success`, `Tb.ProgressBar.Small`.
- Token values in styles are **always** `{DynamicResource Tb.*}` (colours,
  fonts, sizes, spacing) — required for live theme/density switching and
  for the VS XAML designer, which rejects StaticResource in Setter.Value
  (XDG001C). `BasedOn` is the one exception: it stays StaticResource.
  Hard-coding a hex value outside `Primitives.xaml` / `Colors.*.xaml` is a bug.
- Sizes come from tokens (`Tb.FontSize.*`, `Tb.Radius.*`, spacing scale
  4 / 8 / 12 / 16 / 24 / 32) — no magic numbers in screens.

## How to add something

1. **New colour** → add the raw value to `Primitives.xaml`, then map a
   semantic brush in BOTH `Colors.Light.xaml` and `Colors.Dark.xaml`.
2. **New style** → put it in the matching `Controls/<Family>.xaml` file
   (create the family file if needed) and make sure `Theme.xaml` merges it.
3. **New composite control** → `Controls/<Name>.xaml` + `.xaml.cs` with
   DependencyProperties; no business logic, presentation only.
4. **Whatever you add, showcase it in the Gallery** in the same change —
   a component that is not in the Gallery does not exist.

## Host-app usage

```xml
<ResourceDictionary Source="/Tarboosh.DesignSystem;component/Themes/Theme.xaml" />
```

```csharp
ThemeManager.Apply(TbTheme.Dark);   // instant, app-wide
```
