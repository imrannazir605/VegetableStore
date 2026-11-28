
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;
using Microsoft.Maui.Controls;

namespace VegetableStore.Mobile.ViewModels;

public class VegetablesViewModel : INotifyPropertyChanged
{
    private readonly VegetableApiService _apiService;
    private readonly CartService _cartService;
    private readonly CatalogFilterService _catalogFilter;

    private List<Vegetable> _allVegetables = new();

    public ObservableCollection<Vegetable> Vegetables { get; } = new();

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

    public Command LoadVegetablesCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public VegetablesViewModel(
        VegetableApiService apiService,
        CartService cartService,
        CatalogFilterService catalogFilter)
    {
        _apiService = apiService;
        _cartService = cartService;
        _catalogFilter = catalogFilter;

        _catalogFilter.FiltersChanged += (_, _) => ApplyFilters();

        LoadVegetablesCommand = new Command(
            async () => await LoadVegetablesAsync());
    }

    public void AddToCart(Vegetable vegetable)
    {
        if (vegetable.Quantity <= 0)
            return;

        _cartService.AddToCart(new CartItem
        {
            VegetableId = vegetable.Id,
            Name = vegetable.Name,
            Price = vegetable.Price,
            Quantity = 1,
            ImageUrl = vegetable.ImageUrl
        });
    }

    public async Task LoadVegetablesAsync()
    {
        try
        {
            Message = "Loading vegetables...";

            _allVegetables =
                await _apiService.GetVegetablesAsync();

            ApplyFilters();
        }
        catch (Exception ex)
        {
            Message = "Unable to load vegetables. Please try again.";

            System.Diagnostics.Debug.WriteLine(
                $"Vegetables loading error: {ex}");

            await Shell.Current.DisplayAlertAsync(
                "API Connection Error",
                ex.Message,
                "OK");
        }
    }

    private void ApplyFilters()
    {
        var query = _catalogFilter.SearchText.Trim();

        var results = _allVegetables.Where(vegetable =>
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

        Vegetables.Clear();

        foreach (var vegetable in results)
            Vegetables.Add(vegetable);

        Message = results.Count == 0
            ? "No matching vegetables found."
            : string.Empty;
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
