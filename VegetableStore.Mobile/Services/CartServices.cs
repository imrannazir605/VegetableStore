
using System.Collections.ObjectModel;
using VegetableStore.Mobile.Models;

namespace VegetableStore.Mobile.Services;

public class CartService
{
    public ObservableCollection<CartItem> Items { get; } = new();

    public decimal TotalItems =>
        Items.Sum(item => item.Quantity);

    public decimal GrandTotal =>
        Items.Sum(item => item.TotalPrice);

    public event EventHandler? CartChanged;

    public void AddToCart(CartItem newItem)
    {
        var existingItem = Items.FirstOrDefault(
            item => item.VegetableId == newItem.VegetableId);

        if (existingItem != null)
        {
            existingItem.Quantity += newItem.Quantity;
        }
        else
        {
            Items.Add(newItem);
        }

        NotifyCartChanged();
    }

    public void IncreaseQuantity(CartItem item)
    {
        item.Quantity++;
        NotifyCartChanged();
    }

    public void DecreaseQuantity(CartItem item)
    {
        if (item.Quantity > 1)
            item.Quantity--;
        else
            Items.Remove(item);

        NotifyCartChanged();
    }

    public void RemoveItem(CartItem item)
    {
        Items.Remove(item);
        NotifyCartChanged();
    }

    public void ClearCart()
    {
        Items.Clear();
        NotifyCartChanged();
    }

    private void NotifyCartChanged()
    {
        CartChanged?.Invoke(this, EventArgs.Empty);
    }
}
