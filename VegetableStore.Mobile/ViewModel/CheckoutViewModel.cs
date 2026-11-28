
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.ViewModels;

public class CheckoutViewModel : INotifyPropertyChanged
{
    private readonly CartService _cartService;
    private readonly OrderApiService _orderApiService;

    public IEnumerable<CartItem> CartItems => _cartService.Items;

    public decimal GrandTotal => _cartService.GrandTotal;

    private string _deliveryAddress = string.Empty;

    // The delivery address entered by the user.
    public string DeliveryAddress
    {
        get => _deliveryAddress;
        set
        {
            _deliveryAddress = value;
            OnPropertyChanged();
        }
    }


    // The message to display to the user,
    // such as errors or success messages.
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


    // Indicates whether the ViewModel is busy processing an order.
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


    // Indicates whether the stock review section is visible to the user.
    private bool _isReviewVisible;
    public bool IsReviewVisible
    {
        get => _isReviewVisible;
        set
        {
            _isReviewVisible = value;
            OnPropertyChanged();
        }
    }

    private OrderReviewResponse? _review;
    public OrderReviewResponse? Review
    {
        get => _review;
        set
        {
            _review = value;
            OnPropertyChanged();
        }
    }

    public CheckoutViewModel(
        CartService cartService,
        OrderApiService orderApiService)
    {
        _cartService = cartService;
        _orderApiService = orderApiService;
    }

    // Indicates whether the user must log in before placing an order.
    private bool _requiresLogin;

    public bool RequiresLogin
    {
        get => _requiresLogin;
        set
        {
            _requiresLogin = value;
            OnPropertyChanged();
        }
    }


    public async Task<bool> PlaceOrderAsync(bool confirmChanges = false)
    {
        if (IsBusy)
            return false;

        if (!_cartService.Items.Any())
        {
            Message = "Your cart is empty.";
            return false;
        }

        // Validate the delivery address.
        if (string.IsNullOrWhiteSpace(DeliveryAddress) ||
            DeliveryAddress.Trim().Length < 10)
        {
            Message = "Please enter a complete delivery address (at least 10 characters).";
            return false;
        }

        try
        {
            IsBusy = true;
            Message = "Processing your order...";

            var request = new CreateOrderRequest
            {
                DeliveryAddress = DeliveryAddress.Trim(),
                ConfirmChanges = confirmChanges,

                // Send the actual cart items to the API.
                Items = _cartService.Items.Select(item =>
                    new CreateOrderItemRequest
                    {
                        VegetableId = item.VegetableId,
                        Quantity = item.Quantity
                    }).ToList()
            };

            var result = await _orderApiService.CreateOrderAsync(request);

            // API found a stock availability change.
            if (result.Review != null)
            {
                Review = result.Review;
                IsReviewVisible = true;

                Message = "Stock availability changed. Please confirm the revised order.";

                return false;
            }

            if (result.Order == null)
            {
                Message = "The API did not return an order.";
                return false;
            }

            // Order successfully created.
            _cartService.ClearCart();

            Review = null;
            IsReviewVisible = false;

            Message = "Your order has been placed successfully!";

            return true;
        }
        catch (Exception ex)
        {
            Message = $"Unable to place order: {ex.Message}";
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task<bool> ConfirmReviewedOrderAsync()
    {
        if (Review == null)
            return false;

        // Use the revised quantities returned by the API.
        var revisedItems = Review.Items
            .Where(item => item.FinalQuantity > 0)
            .ToList();

        if (!revisedItems.Any())
        {
            Message = "No items are available to order.";
            return false;
        }

        // Build a new request with the customer's reviewed quantities.
        if (IsBusy)
            return false;

        try
        {
            IsBusy = true;
            Message = "Confirming revised order...";

            var request = new CreateOrderRequest
            {
                DeliveryAddress = DeliveryAddress,
                ConfirmChanges = true,

                Items = revisedItems.Select(item =>
                    new CreateOrderItemRequest
                    {
                        VegetableId = item.VegetableId,
                        Quantity = item.FinalQuantity
                    }).ToList()
            };

            var result = await _orderApiService.CreateOrderAsync(request);

            if (result.Review != null)
            {
                Review = result.Review;
                Message = "Stock changed again. Please review the new quantities.";
                return false;
            }

            if (result.Order == null)
            {
                Message = "The API did not return an order.";
                return false;
            }

            _cartService.ClearCart();

            Review = null;
            IsReviewVisible = false;

            Message = "Your revised order has been placed successfully!";

            return true;
        }
        catch (Exception ex)
        {
            Message = $"Unable to confirm order: {ex.Message}";
            return false;
        }
        finally
        {
            IsBusy = false;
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
