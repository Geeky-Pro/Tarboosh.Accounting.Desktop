using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Tarboosh.DesignSystem.Gallery.Controls;

/// <summary>One live example with its source code, WPF UI Gallery style:
/// header, example card, collapsible XAML/C# source beneath it.</summary>
[ContentProperty(nameof(ExampleContent))]
public partial class ControlExample : UserControl
{
    public static readonly DependencyProperty HeaderTextProperty =
        DependencyProperty.Register(nameof(HeaderText), typeof(string), typeof(ControlExample));
    public static readonly DependencyProperty ExampleContentProperty =
        DependencyProperty.Register(nameof(ExampleContent), typeof(object), typeof(ControlExample));
    public static readonly DependencyProperty XamlCodeProperty =
        DependencyProperty.Register(nameof(XamlCode), typeof(string), typeof(ControlExample));
    public static readonly DependencyProperty CsharpCodeProperty =
        DependencyProperty.Register(nameof(CsharpCode), typeof(string), typeof(ControlExample));

    public ControlExample() => InitializeComponent();

    public string? HeaderText { get => (string?)GetValue(HeaderTextProperty); set => SetValue(HeaderTextProperty, value); }
    public object? ExampleContent { get => GetValue(ExampleContentProperty); set => SetValue(ExampleContentProperty, value); }
    public string? XamlCode { get => (string?)GetValue(XamlCodeProperty); set => SetValue(XamlCodeProperty, value); }
    public string? CsharpCode { get => (string?)GetValue(CsharpCodeProperty); set => SetValue(CsharpCodeProperty, value); }
}
