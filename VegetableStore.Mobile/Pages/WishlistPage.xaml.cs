
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.Pages;

public partial class WishlistPage : ContentPage
{
    private readonly WishlistService _wishlistService;
    private readonly CartService _cartService;

    public WishlistPage(
        WishlistService wishlistService,
        CartService cartService)
    {
        InitializeComponent();

        _wishlistService = wishlistService;
        _cartService = cartService;

        BindingContext = _wishlistService;
    }

    private void OnRemoveClicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is Vegetable vegetable)
        {
            _wishlistService.Remove(vegetable.Id);
        }
    }

    private async void OnAddToCartClicked(
        object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is Vegetable vegetable)
        {
            var cartItem = new CartItem
            {
                VegetableId = vegetable.Id,
                Name = vegetable.Name,
                Price = vegetable.Price,
                ImageUrl = vegetable.ImageUrl,
                Quantity = 1
            };

            _cartService.AddToCart(cartItem);

            await DisplayAlertAsync(
                "Added to Cart",
                $"{vegetable.Name} added to your cart!",
                "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//mainpage");
    }
}
