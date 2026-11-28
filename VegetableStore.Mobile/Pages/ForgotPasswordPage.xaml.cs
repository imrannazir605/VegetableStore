
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.Pages;

public partial class ForgotPasswordPage : ContentPage
{
    private readonly AuthService _authService;

    public ForgotPasswordPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnSendOtpClicked(
        object sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            ShowMessage("Please enter your email.", false);
            return;
        }

        SendResetButton.IsEnabled = false;
        SendResetButton.Text = "Sending...";

        try
        {
            var result = await _authService.ForgotPasswordAsync(email);

            ShowMessage(result.Message, result.Success);

            if (result.Success)
            {
                await Shell.Current.GoToAsync(
                    nameof(VerifyOtpPage),
                    new Dictionary<string, object>
                    {
                        ["email"] = email
                    });
            }
        }
        finally
        {
            SendResetButton.IsEnabled = true;
            SendResetButton.Text = "Send OTP";
        }
    }

    private void ShowMessage(string message, bool success)
    {
        MessageLabel.Text = message;
        MessageLabel.TextColor = success ? Colors.Green : Colors.Red;
        MessageLabel.IsVisible = true;
    }
}
