using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;
using System.Windows.Input;

namespace VegetableStore.Mobile.ViewModels;

public class OrdersStatusViewModel : INotifyPropertyChanged
{
    public Command LoadOrdersCommand { get; }
    private readonly OrderApiService _orderApiService;

    public ObservableCollection<AdminOrderResponse> Orders { get; set; }
        = new();

    public ObservableCollection<string> StatusOptions { get; set; }
        = new()
        {
            "Pending",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled"
        };

    private bool _isBusy;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            _isBusy = value;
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

    public OrdersStatusViewModel(OrderApiService orderApiService)
    {
        _orderApiService = orderApiService;

        LoadOrdersCommand = new Command(async () =>
        {
            await LoadOrdersAsync();
        });
    }

    public async Task LoadOrdersAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            Message = "Loading customer orders...";

            var orders = await _orderApiService.GetAllOrdersAsync();

            Orders.Clear();

            foreach (var order in orders)
            {
                order.SelectedStatus = order.Status;
                Orders.Add(order);
            }

            Message = Orders.Count == 0
                ? "No customer orders found."
                : $"{Orders.Count} orders found.";
        }
        catch (Exception ex)
        {
            Message = $"Unable to load orders: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task<bool> UpdateStatusAsync(AdminOrderResponse order)
    {
        if (IsBusy)
            return false;

        if (string.IsNullOrWhiteSpace(order.SelectedStatus))
        {
            Message = "Please select a status.";
            return false;
        }

        if (order.SelectedStatus == order.Status)
        {
            Message = "This order already has that status.";
            return false;
        }

        try
        {
            IsBusy = true;

            await _orderApiService.UpdateOrderStatusAsync(
                order.Id,
                order.SelectedStatus);

            // Update the displayed saved status only after API success.
            order.Status = order.SelectedStatus;

            Message = $"Order #{order.Id} status updated to {order.Status}.";

            return true;
        }
        catch (Exception ex)
        {
            // Restore the selection if the API update fails.
            order.SelectedStatus = order.Status;

            Message = $"Unable to update order: {ex.Message}";

            return false;
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(Orders));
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