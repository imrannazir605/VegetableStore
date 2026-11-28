
namespace VegetableStore.Mobile.Models.Auth;

public class ResetPasswordRequest
{
    public string Email { get; set; } = string.Empty;

    public string ResetGrant { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}
