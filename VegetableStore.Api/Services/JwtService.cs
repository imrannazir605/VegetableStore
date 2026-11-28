
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VegetableStore.Api.Models;

namespace VegetableStore.Api.Services;

public class JwtService : IJwtService
{

    // The IConfiguration is used to read JWT settings from the appsettings.json file.
    private readonly IConfiguration _configuration;

    // The UserManager is used to retrieve the roles of the customer.
    private readonly UserManager<Customer> _userManager;


    // Constructor that initializes the JwtService with configuration and user manager.
    public JwtService(
        IConfiguration configuration,
        UserManager<Customer> userManager)
    {
        _configuration = configuration;
        _userManager = userManager;
    }


    // Generates a JWT token for the given customer.
    public async Task<(string Token, DateTime ExpiresAt)> GenerateTokenAsync(
        Customer customer)
    {
        // Get the customer's roles from Identity
        var roles = await _userManager.GetRolesAsync(customer);

        // Create claims containing customer information
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, customer.Id),
            new Claim(ClaimTypes.Email, customer.Email!),
            new Claim(ClaimTypes.Name, customer.FullName)
        };

        // Add each role as a claim
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        // Read JWT settings from configuration
        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT key is missing.");

        var issuer = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT issuer is missing.");

        var audience = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT audience is missing.");

        var expiryMinutes = _configuration.GetValue<int>("Jwt:ExpiryMinutes");

        if (expiryMinutes <= 0)
            throw new InvalidOperationException("JWT expiry must be greater than zero.");

        // Create the signing key
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        // Calculate token expiration
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        // Create the JWT
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        // Convert JWT object into a string
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return (tokenString, expiresAt);
    }
}
