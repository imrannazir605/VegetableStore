
using VegetableStore.Api.Models;

namespace VegetableStore.Api.Services;

public interface IJwtService
{
    Task<(string Token, DateTime ExpiresAt)> GenerateTokenAsync(
        Customer customer);
}
