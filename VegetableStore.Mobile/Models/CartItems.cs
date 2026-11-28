
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VegetableStore.Mobile.Models;

public class CartItem : INotifyPropertyChanged
{
    public int VegetableId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    private decimal _quantity;

    public decimal Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity == value)
                return;

            _quantity = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TotalPrice));
        }
    }

    public string? ImageUrl { get; set; }

    public decimal TotalPrice => Price * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
