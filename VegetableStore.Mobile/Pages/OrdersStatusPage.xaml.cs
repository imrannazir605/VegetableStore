
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.Pages;

public partial class OrdersStatusPage : ContentPage
{
    private readonly OrdersStatusViewModel _viewModel;

    public OrdersStatusPage(OrdersStatusViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadOrdersAsync();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await _viewModel.LoadOrdersAsync();
    }

    private async void OnUpdateStatusClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not AdminOrderResponse order)
            return;

        bool confirmed = await DisplayAlertAsync(
            "Update Order Status",
            $"Change order #{order.Id} status from {order.Status} to {order.SelectedStatus}?",
            "Confirm",
            "Cancel");

        if (!confirmed)
        {
            order.SelectedStatus = order.Status;
            return;
        }

        bool success = await _viewModel.UpdateStatusAsync(order);

        if (success)
        {
            await DisplayAlertAsync(
                "Success",
                $"Order #{order.Id} is now {order.Status}.",
                "OK");
        }
        else
        {
            await DisplayAlertAsync(
                "Update Failed",
                _viewModel.Message,
                "OK");
        }
    }

    private async void OnBackHome(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//mainpage");
    }
}
