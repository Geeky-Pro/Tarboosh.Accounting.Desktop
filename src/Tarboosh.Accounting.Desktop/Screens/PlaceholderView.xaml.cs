using System.Windows.Controls;

namespace Tarboosh.Accounting.Desktop.Screens;

/// <summary>
/// Stand-in screen used to prove the tab flow before a real screen exists.
/// The parameterless constructor satisfies the catalog's TView constraint;
/// factories set <see cref="Title"/> right after creating it.
/// </summary>
public partial class PlaceholderView : UserControl
{
    public PlaceholderView()
    {
        InitializeComponent();
    }

    public PlaceholderView(string title) : this()
    {
        Title = title;
    }

    public string Title
    {
        get => TitleText.Text;
        set => TitleText.Text = value;
    }
}
