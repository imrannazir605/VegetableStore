
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.ViewModels;

public class AdminViewModel : INotifyPropertyChanged
{
    private readonly VegetableApiService _apiService;
    private readonly List<Vegetable> _allVegetables = new();

    public AdminViewModel(VegetableApiService apiService)
    {
        _apiService = apiService;

        Vegetables = new ObservableCollection<Vegetable>();

        LoadVegetablesCommand = new Command(
            async () => await LoadVegetablesAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    public ObservableCollection<Vegetable> Vegetables { get; }

    public Command LoadVegetablesCommand { get; }

    private bool _isRefreshing;

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set
        {
            if (_isRefreshing == value) return;

            _isRefreshing = value;
            OnPropertyChanged();
        }
    }

    private string _searchText = string.Empty;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText == value) return;

            _searchText = value;
            OnPropertyChanged();
            ApplySearch();
        }
    }

    private int _totalProducts;

    public int TotalProducts
    {
        get => _totalProducts;
        private set
        {
            _totalProducts = value;
            OnPropertyChanged();
        }
    }

    private decimal _totalStock;

    public decimal TotalStock
    {
        get => _totalStock;
        private set
        {
            _totalStock = value;
            OnPropertyChanged();
        }
    }

    private int _lowStockCount;

    public int LowStockCount
    {
        get => _lowStockCount;
        private set
        {
            _lowStockCount = value;
            OnPropertyChanged();
        }
    }

    private int _outOfStockCount;

    public int OutOfStockCount
    {
        get => _outOfStockCount;
        private set
        {
            _outOfStockCount = value;
            OnPropertyChanged();
        }
    }

    public async Task LoadVegetablesAsync()
    {
        try
        {
            IsRefreshing = true;

            var vegetables =
                await _apiService.GetVegetablesAsync();

            _allVegetables.Clear();
            _allVegetables.AddRange(vegetables);

            TotalProducts = _allVegetables.Count;
            TotalStock = _allVegetables.Sum(v => v.Quantity);

            LowStockCount = _allVegetables.Count(
                v => v.Quantity > 0 && v.Quantity <= 5);

            OutOfStockCount = _allVegetables.Count(
                v => v.Quantity == 0);

            ApplySearch();
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private void ApplySearch()
    {
        var filtered = _allVegetables
            .Where(v =>
                string.IsNullOrWhiteSpace(SearchText) ||
                v.Name.Contains(
                    SearchText,
                    StringComparison.OrdinalIgnoreCase) ||
                (v.CategoryName?.Contains(
                    SearchText,
                    StringComparison.OrdinalIgnoreCase) ?? false))
            .ToList();

        Vegetables.Clear();

        foreach (var vegetable in filtered)
        {
            Vegetables.Add(vegetable);
        }
    }
}
