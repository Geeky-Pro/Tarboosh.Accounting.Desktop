# Fonts

Drop the application font file here with exactly this name:

```
DexefERP.ttf
```

- The file is the **Dexef ERP** font (Regular), embedded by the library as a
  WPF resource and used through `Tb.FontFamily`.
- `*.ttf` in this folder is **git-ignored** (binary, local only), so the font
  file itself is never committed by accident — this README exists only to keep
  the folder in the repository.
- Without the file the library still builds and runs; text falls back to
  Segoe UI / Tahoma.
