using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.Pages;

public partial class CheckoutPage : ContentPage
{
    private readonly CheckoutViewModel _viewModel;

    public CheckoutPage(CheckoutViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // Customer taps Confirm Order.
    private async void OnConfirmOrderClicked(
        object sender, EventArgs e)
    {
        // Validate the address before sending the API request.
        if (string.IsNullOrWhiteSpace(_viewModel.DeliveryAddress))
        {
            await DisplayAlertAsync(
                "Address Required",
                "Please enter your complete delivery address.",
                "OK");

            return;
        }

        // If the API previously returned a stock review,
        // ask the customer to approve the revised order.
        if (_viewModel.IsReviewVisible)
        {
            bool confirm = await DisplayAlertAsync(
                "Stock Availability Changed",
                "Some vegetable quantities have changed. Do you want to confirm the revised order?",
                "Confirm",
                "Cancel");

            if (!confirm)
                return;

            await CompleteOrderAsync(
                _viewModel.ConfirmReviewedOrderAsync());

            return;
        }

        // Otherwise, submit the original cart.
        await CompleteOrderAsync(
            _viewModel.PlaceOrderAsync());
    }

    // Handles the result of either order-submission method.
    private async Task CompleteOrderAsync(Task<bool> orderTask)
    {
        bool success = await orderTask;

        if (_viewModel.RequiresLogin)
        {
            _viewModel.RequiresLogin = false;

            bool goToLogin = await DisplayAlertAsync(
                "Login Required",
                "Please login first to place your order.",
                "Login",
                "Cancel");

            if (goToLogin)
            {
                await Shell.Current.GoToAsync(nameof(LoginPage));
            }

            return;
        }

        if (!success)
        {
            return;
        }

        await DisplayAlertAsync(
            "Order Successful",
            "Your order has been placed successfully!",
            "OK");

        await Shell.Current.GoToAsync("//order-history");
    }
    private async void OnCheckBack(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//cart");
    }
}
