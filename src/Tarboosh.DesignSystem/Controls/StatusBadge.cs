using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>Document status badge: color and text together, never color alone.</summary>
public sealed class StatusBadge : Border
{
    public enum StatusKind { Draft, Review, Posted, Rejected }

    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(nameof(Status), typeof(StatusKind), typeof(StatusBadge),
            new PropertyMetadata(StatusKind.Draft, (d, _) => ((StatusBadge)d).Refresh()));

    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(StatusBadge),
            new PropertyMetadata(string.Empty, (d, _) => ((StatusBadge)d).Refresh()));

    private readonly TextBlock _label = new() { FontSize = 12, FontWeight = FontWeights.Bold };

    public StatusBadge()
    {
        CornerRadius = new CornerRadius(999);
        Padding = new Thickness(12, 3, 12, 3);
        Child = _label;
        Refresh();
    }

    public StatusKind Status
    {
        get => (StatusKind)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    private void Refresh()
    {
        var key = Status switch
        {
            StatusKind.Review => "review",
            StatusKind.Posted => "posted",
            StatusKind.Rejected => "rejected",
            _ => "draft",
        };
        SetResourceReference(BackgroundProperty, $"status.{key}.bg");
        _label.SetResourceReference(TextBlock.ForegroundProperty, $"status.{key}.text");
        _label.Text = string.IsNullOrWhiteSpace(Text) ? Status.ToString() : Text;
    }
}
