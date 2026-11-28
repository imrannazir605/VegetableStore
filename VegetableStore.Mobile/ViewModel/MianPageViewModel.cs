
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.ViewModels;

public class MainPageViewModel : INotifyPropertyChanged
{
    private readonly VegetableApiService _vegetableApiService;
    private readonly CartService _cartService;
    private readonly CatalogFilterService _catalogFilter;

    private List<Vegetable> _allVegetables = new();

    public ObservableCollection<Vegetable> DisplayedVegetables { get; } = new();

    public decimal CartItemCount => _cartService.TotalItems;

    public MainPageViewModel(
        VegetableApiService vegetableApiService,
        CartService cartService,
        CatalogFilterService catalogFilter)
    {
        _vegetableApiService = vegetableApiService;
        _cartService = cartService;
        _catalogFilter = catalogFilter;

        // Listen for shared search and category changes.
        _catalogFilter.FiltersChanged += (_, _) => ApplySearch();

        // Listen for all cart changes.
        _cartService.CartChanged += (_, _) =>
            OnPropertyChanged(nameof(CartItemCount));
    }

    // Total Vegetables
    private int _totalVegetables;

    public int TotalVegetables
    {
        get => _totalVegetables;
        set
        {
            if (_totalVegetables == value)
                return;

            _totalVegetables = value;
            OnPropertyChanged();
        }
    }

    // Low Stock Count
    private int _lowStockCount;

    public int LowStockCount
    {
        get => _lowStockCount;
        set
        {
            if (_lowStockCount == value)
                return;

            _lowStockCount = value;
            OnPropertyChanged();
        }
    }

    // Shared Search Text
    public string SearchText
    {
        get => _catalogFilter.SearchText;
        set => _catalogFilter.SearchText = value;
    }

    // Message
    private string _message = "Loading vegetables...";

    public string Message
    {
        get => _message;
        set
        {
            if (_message == value)
                return;

            _message = value;
            OnPropertyChanged();
        }
    }

    // Add Vegetable to Shared Cart
    public void AddToCart(Vegetable vegetable)
    {
        if (vegetable.Quantity <= 0)
            return;

        var cartItem = new CartItem
        {
            VegetableId = vegetable.Id,
            Name = vegetable.Name,
            Price = vegetable.Price,
            Quantity = 1,
            ImageUrl = vegetable.ImageUrl
        };

        _cartService.AddToCart(cartItem);
    }

    // Load Dashboard
    public async Task LoadDashboardAsync()
    {
        try
        {
            Message = "Loading vegetables...";

            var vegetables =
                await _vegetableApiService.GetVegetablesAsync();

            _allVegetables = vegetables;

            TotalVegetables = vegetables.Count;

            LowStockCount = vegetables.Count(
                vegetable => vegetable.Quantity <= 5);

            ApplySearch();
        }
        catch (Exception ex)
        {
            Message = "Unable to load vegetables. Please try again.";

            System.Diagnostics.Debug.WriteLine(
                $"MainPage loading error: {ex}");
        }
    }

    // Apply Shared Search and Category Filters
    private void ApplySearch()
    {
        var query = _catalogFilter.SearchText.Trim();

        var results = _allVegetables
            .Where(vegetable =>
                (string.IsNullOrWhiteSpace(query) ||
                 vegetable.Name.Contains(
                     query,
                     StringComparison.OrdinalIgnoreCase) ||
                 vegetable.CategoryName.Contains(
                     query,
                     StringComparison.OrdinalIgnoreCase)) &&
                (!_catalogFilter.SelectedCategoryId.HasValue ||
                 vegetable.CategoryId ==
                     _catalogFilter.SelectedCategoryId.Value))
            .ToList();

        DisplayedVegetables.Clear();

        foreach (var vegetable in results)
        {
            DisplayedVegetables.Add(vegetable);
        }

        Message = DisplayedVegetables.Count == 0
            ? "No matching vegetables found."
            : string.Empty;
    }

    // INotifyPropertyChanged
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
