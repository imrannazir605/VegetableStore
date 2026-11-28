using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Services;
using VegetableStore.Mobile.ViewModels;

namespace VegetableStore.Mobile.Pages;

public partial class AdminPage : ContentPage
{
    private readonly AdminViewModel _viewModel;
    private readonly VegetableApiService _apiService;

    private readonly AuthService _authService;




    public AdminPage(
        AdminViewModel viewModel,
        VegetableApiService apiService,
        AuthService authService )
    {
        InitializeComponent();

        _viewModel = viewModel;
        _apiService = apiService;

        BindingContext = _viewModel;
        _authService = authService;
    }




    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            // Read the roles saved after login.
            var rolesJson = await SecureStorage.Default.GetAsync("roles");

            if (string.IsNullOrWhiteSpace(rolesJson))
            {
                await Shell.Current.GoToAsync("//account");
                return;
            }

            var roles = System.Text.Json.JsonSerializer
                .Deserialize<List<string>>(rolesJson);

            // Only Admin users can access this dashboard.
            bool isAdmin = roles?.Contains(
                "Admin",
                StringComparer.OrdinalIgnoreCase) == true;

            if (!isAdmin)
            {
                await DisplayAlertAsync(
                    "Access Denied",
                    "You are not authorized to access the Admin dashboard.",
                    "OK");

                await Shell.Current.GoToAsync("//VegetablesPage");
                return;
            }

            // Load inventory only after authorization succeeds.
            await _viewModel.LoadVegetablesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Admin Error",
                ex.Message,
                "OK");
        }
    }


    private async void OnAddProductClicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(AddVegetablePage));
    }

    private async void OnEditProductClicked(
        object sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter
            is not Vegetable vegetable)
            return;

        await Shell.Current.GoToAsync(
            nameof(AddVegetablePage),
            new Dictionary<string, object>
            {
                ["SelectedVegetable"] = vegetable
            });
    }

    private async void OnDeleteProductClicked(
        object sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter
            is not Vegetable vegetable)
            return;

        bool confirmed = await  DisplayAlertAsync(
            "Delete Vegetable",
            $"Are you sure you want to delete {vegetable.Name}?",
            "Delete",
            "Cancel");

        if (!confirmed)
            return;

        try
        {
            await _apiService.DeleteVegetableAsync(
                vegetable.Id);

            await _viewModel.LoadVegetablesAsync();

            await DisplayAlertAsync(
                "Success",
                $"{vegetable.Name} was deleted.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Delete Error",
                ex.Message,
                "OK");
        }
    }
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Logout",
            "Are you sure you want to logout?",
            "Yes",
            "Cancel");

        if (!confirm)
            return;

        await _authService.LogoutAsync();

        await Shell.Current.GoToAsync(nameof(LoginPage));
    }


    private async void OnManageOrdersClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OrdersStatusPage));
    }


}