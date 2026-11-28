
using VegetableStore.Mobile.Services;

namespace VegetableStore.Mobile.Pages;

[QueryProperty(nameof(Email), "email")]
public partial class VerifyOtpPage : ContentPage
{
    private readonly AuthService _authService;

    public string Email { get; set; } = string.Empty;

    public VerifyOtpPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnVerifyOtpClicked(
        object sender, EventArgs e)
    {
        var otp = OtpEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(otp) ||
            otp.Length != 6 ||
            !otp.All(char.IsDigit))
        {
            ShowMessage("Enter a valid six-digit OTP.", false);
            return;
        }

        VerifyButton.IsEnabled = false;
        VerifyButton.Text = "Verifying...";

        try
        {
            var result = await _authService.VerifyOtpAsync(
                Email,
                otp);

            ShowMessage(result.Message, result.Success);

            if (result.Success &&
                !string.IsNullOrWhiteSpace(result.ResetGrant))
            {
                await Shell.Current.GoToAsync(
                    nameof(ResetPasswordPage),
                    new Dictionary<string, object>
                    {
                        ["email"] = Email,
                        ["resetGrant"] = result.ResetGrant
                    });
            }
        }
        catch (Exception ex)
        {
            ShowMessage($"Something went wrong: {ex.Message}", false);
        }
        finally
        {
            VerifyButton.IsEnabled = true;
            VerifyButton.Text = "Verify OTP";
        }
    }

    private void ShowMessage(string message, bool success)
    {
        MessageLabel.Text = message;
        MessageLabel.TextColor = success ? Colors.Green : Colors.Red;
        MessageLabel.IsVisible = true;
    }
}
