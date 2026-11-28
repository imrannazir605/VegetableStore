
namespace VegetableStore.Api.Models;

public class PasswordResetOtp
{
    public int Id { get; set; }

    public string CustomerId { get; set; } = string.Empty;

    public string OtpHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public int FailedAttempts { get; set; }

    public bool IsUsed { get; set; }

    public string? ResetGrantHash { get; set; }

    public DateTime? ResetGrantExpiresAtUtc { get; set; }
}
