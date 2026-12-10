using System.Windows;
using System.Windows.Controls;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>Label + input + error message as one unit. Wrap any input control:
/// &lt;ds:FormField Label="اسم العميل" Error="..."&gt;&lt;TextBox .../&gt;&lt;/ds:FormField&gt;
/// Templated control (style in FormField.xaml, merged by Theme.xaml) so named
/// elements inside its content keep working — a UserControl breaks that (MC3093).</summary>
public class FormField : ContentControl
{
    static FormField() => DefaultStyleKeyProperty.OverrideMetadata(
        typeof(FormField), new FrameworkPropertyMetadata(typeof(FormField)));

    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(string), typeof(FormField), new PropertyMetadata(""));
    public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }

    public static readonly DependencyProperty ErrorProperty = DependencyProperty.Register(
        nameof(Error), typeof(string), typeof(FormField), new PropertyMetadata(""));
    public string Error { get => (string)GetValue(ErrorProperty); set => SetValue(ErrorProperty, value); }
}
