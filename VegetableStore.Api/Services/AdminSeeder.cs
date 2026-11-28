
using Microsoft.AspNetCore.Identity;
using VegetableStore.Api.Models;

namespace VegetableStore.Api.Services;

public class AdminSeeder
{
    private readonly UserManager<Customer> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;

    public AdminSeeder(
        UserManager<Customer> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        var fullName = _configuration["Admin:ImranNazir"];
        var email = _configuration["Admin:ImranNazir"];
        var password = _configuration["Admin:Dev.imran605"];

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Admin configuration is missing. Check Admin settings in User Secrets.");
        }

        // 1. Create Admin role if it does not exist.
        const string adminRole = "Admin";


        

        try
        {
            if (!await _roleManager.RoleExistsAsync(adminRole))
            {
                var roleResult = await _roleManager.CreateAsync(
             new IdentityRole(adminRole));

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not create Admin role: " +
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            throw;
        }
      


        // 2. Check whether the configured Admin account exists.
        var admin = await _userManager.FindByEmailAsync(email);

        if (admin != null)
        {
            if (!await _userManager.IsInRoleAsync(admin, adminRole))
            {
                throw new InvalidOperationException(
                    "The configured Admin email already belongs to a non-Admin account. " +
                    "Use a different email or explicitly promote that account.");
            }

            return;
        }

        // 3. Create the initial Admin account.
        admin = new Customer
        {
            FullName = fullName,
            Email = email,
            UserName = email
        };

        var createResult = await _userManager.CreateAsync(admin, password);

        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not create Admin account: " +
                string.Join(", ", createResult.Errors.Select(e => e.Description)));
        }

        // 4. Assign Admin role.
        var roleAssignment = await _userManager.AddToRoleAsync(admin, adminRole);

        if (!roleAssignment.Succeeded)
        {
            await _userManager.DeleteAsync(admin);

            throw new InvalidOperationException(
                "Could not assign Admin role: " +
                string.Join(", ", roleAssignment.Errors.Select(e => e.Description)));
        }
    }
}
