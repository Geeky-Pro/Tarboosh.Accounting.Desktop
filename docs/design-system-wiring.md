# ربط مكتبة نظام التصميم بالتطبيق

المكتبة الجديدة نزلت داخل مشروع `src/Tarboosh.DesignSystem` الموجود أصلاً
في الحل، والتطبيق يرجع إليه أصلاً — فلا تضف مشروعاً ولا مرجعاً جديداً.

الخطوة الوحيدة في `src/Tarboosh.Accounting.Desktop/App.xaml`: أضف سطر
القاموس العام الجديد **بعد** سطر `Themes/Theme.xaml` الموجود، واترك
بقية القواميس كما هي (لا تستبدل كتلة `Application.Resources` كلها):

```xml
<ResourceDictionary.MergedDictionaries>
    <!-- Central design system (Tb.* tokens, styles, fonts) -->
    <ResourceDictionary Source="/Tarboosh.DesignSystem;component/Themes/Theme.xaml" />
    <!-- New design system (semantic tokens, styles, controls) -->
    <ResourceDictionary Source="/Tarboosh.DesignSystem;component/Themes/Generic.xaml" />
    <!-- App-local styles -->
    <ResourceDictionary Source="Styles/Colors.xaml" />
    <ResourceDictionary Source="Styles/Controls.xaml" />
    <ResourceDictionary Source="Styles/Menu.xaml" />
    <ResourceDictionary Source="Styles/SmartControls.xaml" />
</ResourceDictionary.MergedDictionaries>
```

ثم:

1. بدّل السمة من الكود: `ThemeManager.Toggle();`
   (يبدّل لوحة Tb.* القديمة والتوكنز الدلالية الجديدة معاً.)
2. سجّل شاشة `SalesInvoicePilot` بكتالوج الشاشات وافتحها للتجربة البصرية.
