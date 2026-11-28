
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.ViewModels;

public class OrderHistoryViewModel : INotifyPropertyChanged
{
    private readonly OrderApiService _orderApiService;

    public ObservableCollection<OrderResponse> Orders { get; } = new();

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    private string _message = string.Empty;
    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            OnPropertyChanged();
        }
    }

    public OrderHistoryViewModel(OrderApiService orderApiService)
    {
        _orderApiService = orderApiService;
    }

    public async Task LoadOrdersAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            Message = "Loading your orders...";

            Orders.Clear();

            var orders = await _orderApiService.GetMyOrdersAsync();

            foreach (var order in orders)
            {
                Orders.Add(order);
            }

            Message = Orders.Count == 0
                ? "You haven't placed any orders yet."
                : string.Empty;
        }
        catch (Exception ex)
        {
            Message = $"Unable to load orders: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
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
