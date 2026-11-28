
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.ViewModels;

public class CartViewModel : INotifyPropertyChanged
{
    private readonly CartService _cartService;

    public ObservableCollection<CartItem> Items =>
        _cartService.Items;

    public decimal TotalItems => _cartService.TotalItems;

    public decimal GrandTotal => _cartService.GrandTotal;

    public CartViewModel(CartService cartService)
    {
        _cartService = cartService;
        _cartService.CartChanged += (_, _) => RefreshTotals();
    }

    public void IncreaseQuantity(CartItem item)
    {
        _cartService.IncreaseQuantity(item);
    }

    public void DecreaseQuantity(CartItem item)
    {
        _cartService.DecreaseQuantity(item);
    }

    public void RemoveItem(CartItem item)
    {
        _cartService.RemoveItem(item);
    }

    public void ClearCart()
    {
        _cartService.ClearCart();
    }

    private void RefreshTotals()
    {
        OnPropertyChanged(nameof(TotalItems));
        OnPropertyChanged(nameof(GrandTotal));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
