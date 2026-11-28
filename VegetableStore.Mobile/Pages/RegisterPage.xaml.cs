
using VegetableStore.Mobile.Models.Auth;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.Pages;

public partial class RegisterPage : ContentPage
{
    private readonly AuthService _authService;

    public RegisterPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        MessageLabel.IsVisible = false;

        var fullName = FullNameEntry.Text?.Trim();
        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;
        var confirmPassword = ConfirmPasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            ShowMessage("Please fill in all fields.");
            return;
        }

        if (password != confirmPassword)
        {
            ShowMessage("Passwords do not match.");
            return;
        }

        if (password.Length < 8)
        {
            ShowMessage("Password must contain at least 8 characters.");
            return;
        }

        var request = new RegisterRequest
        {
            FullName = fullName,
            Email = email,
            Password = password
        };

        var result = await _authService.RegisterAsync(request);

        if (!result.Success)
        {
            ShowMessage(result.Message);
            return;
        }

        await DisplayAlertAsync(
     "Success",
     "Your account has been created!",
     "OK");

        await Shell.Current.GoToAsync("//account");
    }

    private void ShowMessage(string message)
    {
        MessageLabel.Text = message;
        MessageLabel.IsVisible = true;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LoginPage));
    }
}
