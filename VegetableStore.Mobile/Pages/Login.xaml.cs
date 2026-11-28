
using VegetableStore.Mobile.Models;
using VegetableStore.Mobile.Models.Auth;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.Pages;

[QueryProperty(nameof(ReturnTo), "returnTo")]
public partial class LoginPage : ContentPage
{
    public string ReturnTo { get; set; } = string.Empty;

    private readonly AuthService _authService;

    public LoginPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Hide any previous validation or login error message.
        MessageLabel.IsVisible = false;

        // Get the email and remove unnecessary spaces.
        var email = EmailEntry.Text?.Trim();

        // Get the password entered by the user.
        var password = PasswordEntry.Text;

        // Validate login fields.
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            ShowMessage("Please enter your email and password.");
            return;
        }

        // Create login request.
        var request = new LoginRequest
        {
            Email = email,
            Password = password
        };

        // Authenticate with API.
        var result = await _authService.LoginAsync(request);

        // Stop if authentication failed.
        if (!result.Success || result.Data == null)
        {
            ShowMessage(result.Message);
            return;
        }

        // Get authenticated user's roles.
        var roles = result.Data.Roles ?? new List<string>();

        // Admin login.
        if (roles.Contains("Admin", StringComparer.OrdinalIgnoreCase))
        {
            await DisplayAlertAsync(
                "Welcome",
                $"Welcome Admin {result.Data.FullName}!",
                "Continue");

            await Shell.Current.GoToAsync(nameof(AdminPage));
        }

        // Customer login.
        else if (roles.Contains("Customer", StringComparer.OrdinalIgnoreCase))
        {
            await DisplayAlertAsync(
                "Welcome",
                $"Welcome {result.Data.FullName}!",
                "Continue");

            // If customer came from checkout, continue checkout.
            // Customer came from Checkout.
            if (ReturnTo == "checkout")
            {
                await Shell.Current.GoToAsync(nameof(CheckoutPage));
            }

            // Customer came from Account tab.
            else if (ReturnTo == "account")
            {
                await Shell.Current.GoToAsync("//account");
            }

            // Normal login.
            else
            {
                await Shell.Current.GoToAsync("//mainpage");
            }
        }

        // Unauthorized role.
        else
        {
            await _authService.LogoutAsync();

            ShowMessage(
                "Your account does not have an authorized role.");
        }
    }

    private void ShowMessage(string message)
    {
        MessageLabel.Text = message;
        MessageLabel.IsVisible = true;
    }

    private async void OnForgotPasswordClicked(
    object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ForgotPasswordPage));
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RegisterPage));
    }
}
