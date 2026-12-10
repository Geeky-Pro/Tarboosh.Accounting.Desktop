# Fonts

Embedded open fonts (SIL Open Font License), adopted by the owner on
2026-12-11. Exactly these file names are referenced by
`Tarboosh.DesignSystem.csproj` (conditional includes) and the font tokens
in `Themes/Tokens.xaml` (folder pack URIs):

```
IBMPlexSansArabic-Regular.ttf    Tb.FontFamily          (body / UI)
IBMPlexSansArabic-Medium.ttf
IBMPlexSansArabic-SemiBold.ttf
IBMPlexSansArabic-Bold.ttf
Cairo-Regular.ttf                Tb.FontFamily.Heading  (headings)
Cairo-SemiBold.ttf
Cairo-Bold.ttf
Tajawal-Regular.ttf              Tb.FontFamily.Alt      (alternative)
Tajawal-Medium.ttf
Tajawal-Bold.ttf
```

- Sources: Google Fonts (IBM Plex Sans Arabic, Tajawal as static weights;
  Cairo instantiated from its variable font at wght 400/600/700).
- Without the files the library still builds and runs (the resource
  includes are conditional); text falls back to Segoe UI / Tahoma.
