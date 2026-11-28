
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;
using VegetableStore.Mobile.ViewModels;
using VegetableStore.Mobile.Views;

namespace VegetableStore.Mobile.Pages;

public partial class VegetablesPage : ContentPage
{
    private readonly VegetablesViewModel _viewModel;
    private readonly AuthService _authService;
    

    public VegetablesPage(
        VegetablesViewModel viewModel,
        AuthService authService,
        CartService cartService,
        VegetableApiService vegetableApiService)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _authService = authService;

        BindingContext = _viewModel;

        // Create the reusable store header
        var storeHeader = new StoreHeader(
            cartService,
            vegetableApiService);

        // Add header to the first row
        PageLayout.Add(storeHeader, 0, 0);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadVegetablesAsync();
    }

    private async void onVegetableTapped(
        object sender,
        TappedEventArgs e)
    {
        if (e.Parameter is not Vegetable vegetable)
            return;

        await Shell.Current.GoToAsync(
            nameof(VegetableDetailsPage),
            new Dictionary<string, object>
            {
                ["SelectedVegetable"] = vegetable
            });
    }

    private async void OnLogoutClicked(
        object sender,
        EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Logout",
            "Are you sure you want to logout?",
            "Yes",
            "Cancel");

        if (!confirm)
            return;

        await _authService.LogoutAsync();

        await Shell.Current.GoToAsync(
            nameof(LoginPage));
    }

    private async void OnCartClicked(
        object sender,
        EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is Vegetable vegetable)
        {
            _viewModel.AddToCart(vegetable);

            await DisplayAlertAsync(
                "Added to Cart",
                $"{vegetable.Name} added successfully!",
                "Continue Shopping");
        }
    }
}
