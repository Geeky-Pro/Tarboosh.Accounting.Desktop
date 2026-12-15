using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Tarboosh.DesignSystem.Controls;

/// <summary>
/// Amount field with the currency selector inside it, exchange rate and
/// local equivalent underneath. Changing currency recalculates immediately.
/// </summary>
public partial class CurrencyField : UserControl, INotifyPropertyChanged
{
    public static readonly DependencyProperty CurrenciesProperty =
        DependencyProperty.Register(nameof(Currencies), typeof(IEnumerable), typeof(CurrencyField));

    public static readonly DependencyProperty CurrencyProperty =
        DependencyProperty.Register(nameof(Currency), typeof(string), typeof(CurrencyField),
            new FrameworkPropertyMetadata(string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (d, _) => ((CurrencyField)d).RefreshRate()));

    public static readonly DependencyProperty AmountProperty =
        DependencyProperty.Register(nameof(Amount), typeof(decimal), typeof(CurrencyField),
            new FrameworkPropertyMetadata(0m,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (d, _) => ((CurrencyField)d).OnAmountChanged()));

    public static readonly DependencyProperty ExchangeRateProperty =
        DependencyProperty.Register(nameof(ExchangeRate), typeof(decimal), typeof(CurrencyField),
            new PropertyMetadata(1m, (d, _) => ((CurrencyField)d).RefreshRate()));

    public static readonly DependencyProperty BaseCurrencyProperty =
        DependencyProperty.Register(nameof(BaseCurrency), typeof(string), typeof(CurrencyField),
            new PropertyMetadata("ر.ي", (d, _) => ((CurrencyField)d).RefreshRate()));

    public CurrencyField() => InitializeComponent();

    public IEnumerable? Currencies
    {
        get => (IEnumerable?)GetValue(CurrenciesProperty);
        set => SetValue(CurrenciesProperty, value);
    }

    public string Currency
    {
        get => (string)GetValue(CurrencyProperty);
        set => SetValue(CurrencyProperty, value);
    }

    public decimal Amount
    {
        get => (decimal)GetValue(AmountProperty);
        set => SetValue(AmountProperty, value);
    }

    public decimal ExchangeRate
    {
        get => (decimal)GetValue(ExchangeRateProperty);
        set => SetValue(ExchangeRateProperty, value);
    }

    public string BaseCurrency
    {
        get => (string)GetValue(BaseCurrencyProperty);
        set => SetValue(BaseCurrencyProperty, value);
    }

    private bool _amountFromText;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string AmountText
    {
        get => Amount.ToString("N2", CultureInfo.InvariantCulture);
        set
        {
            if (decimal.TryParse(value, NumberStyles.Number,
                    CultureInfo.InvariantCulture, out var parsed))
            {
                // Guard: reformatting the text while the user is typing
                // would fight their input ("1" -> "1.00" mid-keystroke).
                _amountFromText = true;
                try { Amount = parsed; }
                finally { _amountFromText = false; }
            }
        }
    }

    private void OnAmountChanged()
    {
        RefreshRate();
        if (!_amountFromText)
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(AmountText)));
    }

    private void RefreshRate()
    {
        if (RateText is null) return;
        RateText.Text = ExchangeRate == 1m || Currency == BaseCurrency
            ? "العملة الأساسية، بلا تحويل"
            : $"سعر الصرف {ExchangeRate:N2} — المقابل {Amount * ExchangeRate:N0} {BaseCurrency}";
    }

    private void OnClear(object sender, RoutedEventArgs e) => Amount = 0m;
}
