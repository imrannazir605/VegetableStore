
using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.Pages;

public partial class OrderHistoryPage : ContentPage
{
    private readonly OrderHistoryViewModel _viewModel;

    public OrderHistoryPage(OrderHistoryViewModel viewModel)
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
    private async void OnBackHome(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//mainpage");
    }
}
