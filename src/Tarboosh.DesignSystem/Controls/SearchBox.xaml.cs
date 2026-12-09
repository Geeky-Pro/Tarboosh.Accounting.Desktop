using System.Windows;
using System.Windows.Controls;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>Search input with a clear button. Bind Text two-way to a view-model property.</summary>
public partial class SearchBox : UserControl
{
    public SearchBox() => InitializeComponent();
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(SearchBox),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    private void OnClear(object sender, RoutedEventArgs e) => Text = "";
}
