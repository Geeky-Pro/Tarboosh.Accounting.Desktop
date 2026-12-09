using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>Empty-list / no-results placeholder: icon, title, message and an optional action (as Content).</summary>
public partial class EmptyState : UserControl
{
    public EmptyState() => InitializeComponent();
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(EmptyState), new PropertyMetadata(""));
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message), typeof(string), typeof(EmptyState), new PropertyMetadata(""));
    public string Message { get => (string)GetValue(MessageProperty); set => SetValue(MessageProperty, value); }
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon), typeof(Geometry), typeof(EmptyState), new PropertyMetadata(null));
    public Geometry Icon { get => (Geometry)GetValue(IconProperty); set => SetValue(IconProperty, value); }
}
