
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Services;
using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.ViewModels;

public class StoreHeaderViewModel : INotifyPropertyChanged
{
    private readonly CartService _cartService;

    public decimal CartItemCount => _cartService.TotalItems;

    public event PropertyChangedEventHandler? PropertyChanged;

    public StoreHeaderViewModel(CartService cartService)
    {
        _cartService = cartService;

        _cartService.Items.CollectionChanged += OnCartChanged;
    }

    private void OnCartChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(CartItemCount));
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
