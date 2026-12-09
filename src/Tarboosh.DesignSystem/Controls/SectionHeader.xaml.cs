using System.Windows;
using System.Windows.Controls;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>Section title + optional description, used at the top of form sections and settings groups.</summary>
public partial class SectionHeader : UserControl
{
    public SectionHeader() => InitializeComponent();
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(SectionHeader), new PropertyMetadata(""));
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
        nameof(Description), typeof(string), typeof(SectionHeader), new PropertyMetadata(""));
    public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }
}
