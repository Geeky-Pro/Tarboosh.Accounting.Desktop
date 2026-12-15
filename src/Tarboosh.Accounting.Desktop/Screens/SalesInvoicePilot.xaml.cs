using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace Tarboosh.Accounting.Desktop.Screens;

/// <summary>Sales-invoice pilot screen built on Tarboosh.DesignSystem.</summary>
public partial class SalesInvoicePilot : UserControl, INotifyPropertyChanged
{
    public sealed class Line : INotifyPropertyChanged
    {
        private decimal _quantity;
        private decimal _price;
        private decimal _discount;

        public string Item { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;

        public decimal Quantity
        {
            get => _quantity;
            set { _quantity = value; Raise(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; Raise(); }
        }

        public decimal Discount
        {
            get => _discount;
            set { _discount = value; Raise(); }
        }

        public decimal LineTotal => Quantity * Price * (1 - Discount / 100m);

        public event PropertyChangedEventHandler? PropertyChanged;

        private void Raise([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LineTotal)));
        }
    }

    public SalesInvoicePilot()
    {
        InitializeComponent();
        Lines =
        [
            new Line { Item = "إسمنت بورتلاندي 50كجم", Unit = "كيس", Quantity = 100, Price = 4850 },
            new Line { Item = "حديد تسليح 12مم", Unit = "طن", Quantity = 2, Price = 685000, Discount = 5 },
            new Line { Item = "كابل نحاس 2.5مم", Unit = "لفة", Quantity = 10, Price = 38500 },
        ];
        foreach (var line in Lines)
            line.PropertyChanged += (_, _) => RaiseTotals();
        DataContext = this;
    }

    public ObservableCollection<Line> Lines { get; }

    public string[] Currencies { get; } = ["ر.ي", "ر.س", "دولار"];

    public decimal Gross => Lines.Sum(l => l.Quantity * l.Price);

    public decimal DiscountTotal => Lines.Sum(l => l.Quantity * l.Price * l.Discount / 100m);

    public decimal NetDue => Gross - DiscountTotal + 45000m;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void RaiseTotals()
    {
        foreach (var name in new[] { nameof(Gross), nameof(DiscountTotal), nameof(NetDue) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
