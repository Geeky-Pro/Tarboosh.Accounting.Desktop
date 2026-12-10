# Fonts

Drop the application font file here with exactly this name:

```
DEXEF.TTF
```

- The file is the **Dexef ERP** font (Regular), embedded by the library as a
  WPF resource and used through `Tb.FontFamily`.
- `DEXEF.TTF` was uploaded to this folder by the owner (2026-12-09); the
  library references it by exactly this name — do not rename it without
  updating `Tarboosh.DesignSystem.csproj` and `Themes/Tokens.xaml` together.
- Without the file the library still builds and runs (the resource include
  is conditional); text falls back to Segoe UI / Tahoma.
