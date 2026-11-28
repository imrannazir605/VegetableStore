using VegetableStore.Mobile.Pages;
using VegetableStore.Mobile.Services;
using VegetableStore.Mobile.Views;

namespace VegetableStore.Mobile.Pages;

public partial class AccountPage : ContentPage
{
    private readonly AuthService _authService;
    private readonly ProfileView _profileView;

    public AccountPage(
        AuthService authService,
        ProfileView profileView)
    {
        InitializeComponent();

        _authService = authService;
        _profileView = profileView;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CheckAuthenticationAsync();
    }

    private async Task CheckAuthenticationAsync()
    {
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        ErrorLabel.IsVisible = false;

        try
        {
            bool isLoggedIn = await _authService.IsLoggedInAsync();

            if (isLoggedIn)
            {
                await _profileView.LoadProfileAsync();

                AccountContent.Content = _profileView;
            }
            else
            {
                AccountContent.Content = null;

                await Shell.Current.GoToAsync(
                    $"{nameof(LoginPage)}?returnTo=account");
            }
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.TextColor = Colors.Red;
            ErrorLabel.IsVisible = true;
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }
}
