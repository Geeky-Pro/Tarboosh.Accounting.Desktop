using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>
/// Search-as-you-type picker. The consumer supplies items and a filter;
/// Enter picks, Esc closes, arrows navigate.
/// </summary>
public partial class AutocompletePicker : UserControl
{
    public static readonly DependencyProperty ItemsProperty =
        DependencyProperty.Register(nameof(Items), typeof(IEnumerable), typeof(AutocompletePicker));

    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(AutocompletePicker),
            new FrameworkPropertyMetadata(null,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty FilterProperty =
        DependencyProperty.Register(nameof(Filter), typeof(Func<object, string, bool>),
            typeof(AutocompletePicker));

    public AutocompletePicker() => InitializeComponent();

    public IEnumerable? Items
    {
        get => (IEnumerable?)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Returns true when the item matches the search text.</summary>
    public Func<object, string, bool>? Filter
    {
        get => (Func<object, string, bool>?)GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        var text = SearchBox.Text.Trim();
        if (Items is null || text.Length == 0)
        {
            ResultsPopup.IsOpen = false;
            return;
        }
        var matches = Items.Cast<object>()
            .Where(item => Filter?.Invoke(item, text)
                ?? item.ToString()?.Contains(text, StringComparison.OrdinalIgnoreCase) == true)
            .Take(50)
            .ToList();
        ResultsList.ItemsSource = matches;
        ResultsList.SelectedIndex = matches.Count > 0 ? 0 : -1;
        ResultsPopup.IsOpen = true;
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (!ResultsPopup.IsOpen) return;
        switch (e.Key)
        {
            case Key.Down:
                ResultsList.SelectedIndex = Math.Min(
                    ResultsList.SelectedIndex + 1, ResultsList.Items.Count - 1);
                e.Handled = true;
                break;
            case Key.Up:
                ResultsList.SelectedIndex = Math.Max(ResultsList.SelectedIndex - 1, 0);
                e.Handled = true;
                break;
            case Key.Enter:
                Pick();
                e.Handled = true;
                break;
            case Key.Escape:
                ResultsPopup.IsOpen = false;
                e.Handled = true;
                break;
        }
    }

    private void OnPick(object sender, MouseButtonEventArgs e) => Pick();

    private void Pick()
    {
        if (ResultsList.SelectedItem is { } item)
        {
            SelectedItem = item;
            SearchBox.Text = item.ToString() ?? string.Empty;
        }
        ResultsPopup.IsOpen = false;
    }
}
