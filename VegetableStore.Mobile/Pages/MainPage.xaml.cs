
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Pages;
using VegetableStore.Mobile.Services;
using VegetableStore.Mobile.ViewModels;
using VegetableStore.Mobile.Views;

namespace VegetableStore.Mobile.Pages;

public partial class MainPage : ContentPage
{

    //the view model for the main page
    private readonly MainPageViewModel _viewModel;

    private readonly WishlistService _wishlistService;

    public MainPage( MainPageViewModel viewModel,
                     CartService cartService,
                     VegetableApiService vegetableApiService,
                     WishlistService wishlistService    )
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        var storeHeader = new StoreHeader(
            cartService,
            vegetableApiService);

        storeHeader.SearchRequested += (_, searchText) =>
        {
            _viewModel.SearchText = searchText;
        };
        storeHeader.WishlistClicked += async (_, _) =>
        {
            await Shell.Current.GoToAsync(nameof(WishlistPage));
        };

        PageLayout.Add(storeHeader, 0, 0);
        _wishlistService = wishlistService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadDashboardAsync();
    }

    private async void OnAddVegetableClicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(AddVegetablePage));
    }

    private async void OnBrowseVegetablesClicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//VegetablesPage");
    }

    private async void OnCartClicked(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CartPage));
    }


    //
    private async void OnAddToCartClicked(object sender, EventArgs e)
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

    private async void OnRefreshClicked(
        object sender, EventArgs e)
    {
        await _viewModel.LoadDashboardAsync();
    }

 
    private async void OnMainpagedTapped(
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

    private async void OnAddToWishlistClicked(
    object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is Vegetable vegetable)
        {
            bool alreadyAdded =
                _wishlistService.IsInWishlist(vegetable.Id);

            _wishlistService.Toggle(vegetable);

            string message = alreadyAdded
                ? $"{vegetable.Name} removed from wishlist."
                : $"{vegetable.Name} added to wishlist.";

            await DisplayAlertAsync(
                "Wishlist",
                message,
                "OK");
        }
    }
}
