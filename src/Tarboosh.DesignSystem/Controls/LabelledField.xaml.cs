using System.Windows;
using System.Windows.Controls;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>Labelled text field with required mark and helper/error text.</summary>
public partial class LabelledField : UserControl
{
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(LabelledField),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(LabelledField),
            new FrameworkPropertyMetadata(string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty HelperTextProperty =
        DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(LabelledField),
            new PropertyMetadata(string.Empty, (d, _) => ((LabelledField)d).RefreshHelper()));

    public static readonly DependencyProperty IsRequiredProperty =
        DependencyProperty.Register(nameof(IsRequired), typeof(bool), typeof(LabelledField),
            new PropertyMetadata(false, (d, _) => ((LabelledField)d).RefreshHelper()));

    public static readonly DependencyProperty HasErrorProperty =
        DependencyProperty.Register(nameof(HasError), typeof(bool), typeof(LabelledField),
            new PropertyMetadata(false, (d, _) => ((LabelledField)d).RefreshHelper()));

    public LabelledField()
    {
        InitializeComponent();
        RefreshHelper();
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string HelperText
    {
        get => (string)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    public bool HasError
    {
        get => (bool)GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    private void RefreshHelper()
    {
        RequiredMark.Visibility = IsRequired ? Visibility.Visible : Visibility.Collapsed;
        Helper.Visibility = string.IsNullOrWhiteSpace(HelperText)
            ? Visibility.Collapsed : Visibility.Visible;
        if (HasError)
            Helper.SetResourceReference(TextBlock.ForegroundProperty, "action.danger");
        else
            Helper.SetResourceReference(TextBlock.ForegroundProperty, "text.secondary");
        Input.SetResourceReference(BorderBrushProperty,
            HasError ? "action.danger" : "border.default");
    }
}
