
using System.Collections.ObjectModel;
using VegetableStore.Mobile.Models;

namespace VegetableStore.Mobile.Services;

public class WishlistService
{
    public ObservableCollection<Vegetable> Items { get; } = new();

    public int Count => Items.Count;

    public event EventHandler? WishlistChanged;

    public bool IsInWishlist(int vegetableId)
    {
        return Items.Any(x => x.Id == vegetableId);
    }

    public void Toggle(Vegetable vegetable)
    {
        var existing = Items.FirstOrDefault(
            x => x.Id == vegetable.Id);

        if (existing != null)
            Items.Remove(existing);
        else
            Items.Add(vegetable);

        WishlistChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Remove(int vegetableId)
    {
        var item = Items.FirstOrDefault(
            x => x.Id == vegetableId);

        if (item == null)
            return;

        Items.Remove(item);
        WishlistChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        Items.Clear();
        WishlistChanged?.Invoke(this, EventArgs.Empty);
    }
}
