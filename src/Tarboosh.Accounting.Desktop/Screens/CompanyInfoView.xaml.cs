using System.Windows;
using System.Windows.Controls;

namespace Tarboosh.Accounting.Desktop.Screens;

/// <summary>
/// Company-info screen as a UserControl (converted from the old Window form).
/// It cannot close itself like a Window did; instead:
///  - edits raise <see cref="DirtyChanged"/> so the shell can mark the tab dirty
///    (the library's close guard then asks before discarding changes), and
///  - the close button raises <see cref="CloseRequested"/> and the shell closes
///    the tab through TabManager.CloseAsync.
/// Saving is a placeholder in the trial shell.
/// </summary>
public partial class CompanyInfoView : UserControl
{
    private bool _isDirty;

    public CompanyInfoView()
    {
        InitializeComponent();
    }

    public event EventHandler<bool>? DirtyChanged;
    public event EventHandler? CloseRequested;

    private void Field_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isDirty)
            return;
        _isDirty = true;
        DirtyChanged?.Invoke(this, true);
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        // TODO: persist through the accounting data layer.
        _isDirty = false;
        DirtyChanged?.Invoke(this, false);
        MessageBox.Show("تم حفظ البيانات (حفظ تجريبي — لا قاعدة بيانات بعد).", "بيانات الشركة",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
        => CloseRequested?.Invoke(this, EventArgs.Empty);
}
