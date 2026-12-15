# ربط مكتبة نظام التصميم بالتطبيق

1. أضف مشروع `src/Tarboosh.DesignSystem/Tarboosh.DesignSystem.csproj` إلى الحل.
2. أضف مرجع مشروع من `Tarboosh.Accounting.Desktop` إلى `Tarboosh.DesignSystem`.
3. ادمج القاموس العام في `App.xaml`:

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceDictionary Source="/Tarboosh.DesignSystem;component/Themes/Generic.xaml"/>
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>
```

4. بدّل السمة من الكود: `ThemeManager.Toggle();`
5. سجّل شاشة `SalesInvoicePilot` بكتالوج الشاشات وافتحها للتجربة البصرية.
