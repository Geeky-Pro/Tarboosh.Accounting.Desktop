using System.Windows;
using System.Windows.Controls;
using Tarboosh.DesignSystem;

namespace Tarboosh.DesignSystem.Gallery.Pages;

public partial class SettingsPage : UserControl
{
    public event Action<TbTheme>? ThemeRequested;
    public event Action<FlowDirection>? DirectionRequested;

    public SettingsPage() => InitializeComponent();

    private void OnThemeChecked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        ThemeRequested?.Invoke(DarkRadio.IsChecked == true ? TbTheme.Dark : TbTheme.Light);
    }

    private void OnDirectionChecked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        DirectionRequested?.Invoke(LtrRadio.IsChecked == true ? FlowDirection.LeftToRight : FlowDirection.RightToLeft);
    }
}
