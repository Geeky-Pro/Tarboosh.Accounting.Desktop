using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>
/// Document action bar with Motakamel shortcuts shown on the buttons.
/// One filled button per group; disabled actions stay visible.
/// Posting intentionally has no shortcut, by design decision.
/// </summary>
[ContentProperty(nameof(Actions))]
public partial class ActionBar : UserControl
{
    public ActionBar()
    {
        InitializeComponent();
        Actions = new ObservableCollection<UIElement>();
        Actions.CollectionChanged += (_, _) => Rebuild();
    }

    public ObservableCollection<UIElement> Actions { get; }

    private void Rebuild()
    {
        Host.Children.Clear();
        foreach (UIElement action in Actions)
        {
            if (action is FrameworkElement element)
                element.Margin = new Thickness(0, 0, 8, 0);
            Host.Children.Add(action);
        }
    }

    /// <summary>Creates a neutral action button with its shortcut in the label.</summary>
    public static Button CreateAction(string label, string? shortcut, ICommand? command,
        string styleKey = "Tarboosh.Button.Neutral", string? toolTip = null)
    {
        var button = new Button
        {
            Content = shortcut is null ? label : $"{label}  {shortcut}",
            Command = command,
            ToolTip = toolTip ?? label,
        };
        button.SetResourceReference(StyleProperty, styleKey);
        return button;
    }

    public static Border CreateSeparator()
    {
        var separator = new Border();
        separator.SetResourceReference(StyleProperty, "Tarboosh.ActionBar.Separator");
        return separator;
    }
}
