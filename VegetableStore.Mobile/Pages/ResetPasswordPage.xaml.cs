
using VegetableStore.Mobile.Models.Auth;
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.Pages;

[QueryProperty(nameof(Email), "email")]
[QueryProperty(nameof(ResetGrant), "resetGrant")]
public partial class ResetPasswordPage : ContentPage
{
    private readonly AuthService _authService;

    public string Email { get; set; } = string.Empty;

    public string ResetGrant { get; set; } = string.Empty;

    public ResetPasswordPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnResetPasswordClicked(
        object sender, EventArgs e)
    {
        var newPassword = NewPasswordEntry.Text;
        var confirmPassword = ConfirmPasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(newPassword) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            ShowMessage("Enter both passwords.", false);
            return;
        }

        if (newPassword != confirmPassword)
        {
            ShowMessage("Passwords do not match.", false);
            return;
        }

        if (string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(ResetGrant))
        {
            ShowMessage("Your verification session is invalid.", false);
            return;
        }

        ResetButton.IsEnabled = false;
        ResetButton.Text = "Updating...";

        try
        {
            var request = new ResetPasswordRequest
            {
                Email = Email,
                ResetGrant = ResetGrant,
                NewPassword = newPassword,
                ConfirmPassword = confirmPassword
            };

            var result = await _authService.ResetPasswordAsync(request);

            ShowMessage(result.Message, result.Success);

            if (result.Success)
            {
                ResetGrant = string.Empty;

                await Task.Delay(1500);

                await Shell.Current.GoToAsync("mainpage");
            }
        }
        finally
        {
            ResetButton.IsEnabled = true;
            ResetButton.Text = "Reset Password";
        }
    }

    private void ShowMessage(string message, bool success)
    {
        MessageLabel.Text = message;
        MessageLabel.TextColor = success ? Colors.Green : Colors.Red;
        MessageLabel.IsVisible = true;
    }
}
