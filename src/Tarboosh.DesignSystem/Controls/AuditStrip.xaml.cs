using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>Audit strip shown under every document screen.</summary>
public partial class AuditStrip : UserControl
{
    public static readonly DependencyProperty SummaryProperty =
        DependencyProperty.Register(nameof(Summary), typeof(string), typeof(AuditStrip),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty FullLogCommandProperty =
        DependencyProperty.Register(nameof(FullLogCommand), typeof(ICommand), typeof(AuditStrip));

    public AuditStrip() => InitializeComponent();

    public string Summary
    {
        get => (string)GetValue(SummaryProperty);
        set => SetValue(SummaryProperty, value);
    }

    public ICommand? FullLogCommand
    {
        get => (ICommand?)GetValue(FullLogCommandProperty);
        set => SetValue(FullLogCommandProperty, value);
    }
}
