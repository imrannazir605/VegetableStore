
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;
using VegetableStore.Mobile.ViewModels;


namespace VegetableStore.Mobile.Pages;

public partial class CartPage : ContentPage
{
    private readonly CartViewModel _viewModel;
    private readonly AuthService _authService;

    public CartPage(CartViewModel viewModel, AuthService authService)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _authService = authService; 
        BindingContext = _viewModel;
    }

    private void OnIncreaseClicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is CartItem item)
        {
            _viewModel.IncreaseQuantity(item);
        }
    }

    private void OnDecreaseClicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is CartItem item)
        {
            _viewModel.DecreaseQuantity(item);
        }
    }

    private void OnRemoveClicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is CartItem item)
        {
            _viewModel.RemoveItem(item);
        }
    }

    private async void OnCheckoutClicked(object sender, EventArgs e)
    {
        if (!_viewModel.Items.Any())
        {
            await DisplayAlertAsync(
                "Empty Cart",
                "Please add vegetables before checkout.",
                "OK");

            return;
        }

        bool isLoggedIn = await _authService.IsLoggedInAsync();

        if (!isLoggedIn)
        {
            await Shell.Current.GoToAsync(
                $"{nameof(LoginPage)}?returnTo=checkout");

            return;
        }

        await Shell.Current.GoToAsync(nameof(CheckoutPage));
    }
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//mainpage");
    }
}
