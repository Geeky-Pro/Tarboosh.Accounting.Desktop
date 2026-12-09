using System.Windows.Controls;

namespace Tarboosh.Accounting.Desktop.Screens;

/// <summary>Stand-in screen used to prove the tab flow before a real screen exists.</summary>
public partial class PlaceholderView : UserControl
{
    public PlaceholderView(string title)
    {
        InitializeComponent();
        TitleText.Text = title;
    }
}
