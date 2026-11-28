
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using VegetableStore.Api.Data;
using VegetableStore.Api.Dtos.Auth;
using VegetableStore.Api.Models;
using VegetableStore.Api.Services;

namespace VegetableStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Customer> _userManager;
    private readonly SignInManager<Customer> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;
    private readonly VegetableStoreDbContext _dbContext;

    private readonly PasswordHasher<PasswordResetOtp>
        _passwordHasher = new();

    public AuthController(
        UserManager<Customer> userManager,
        SignInManager<Customer> signInManager,
        RoleManager<IdentityRole> roleManager,
        IJwtService jwtService,
        IEmailService emailService,
        VegetableStoreDbContext dbContext)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _jwtService = jwtService;
        _emailService = emailService;
        _dbContext = dbContext;
    }

    // POST: api/auth/register
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var existingCustomer =
            await _userManager.FindByEmailAsync(request.Email);

        if (existingCustomer != null)
            return BadRequest("An account with this email already exists.");

        if (!await _roleManager.RoleExistsAsync("Customer"))
        {
            var roleResult =
                await _roleManager.CreateAsync(new IdentityRole("Customer"));

            if (!roleResult.Succeeded)
                return BadRequest(roleResult.Errors);
        }

        var customer = new Customer
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email
        };

        var createResult =
            await _userManager.CreateAsync(customer, request.Password);

        if (!createResult.Succeeded)
            return BadRequest(createResult.Errors);

        var roleAssignment =
            await _userManager.AddToRoleAsync(customer, "Customer");

        if (!roleAssignment.Succeeded)
        {
            await _userManager.DeleteAsync(customer);
            return BadRequest(roleAssignment.Errors);
        }

        return await CreateAuthResponse(customer);
    }

    // POST: api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LogInRequest request)
    {
        var customer =
            await _userManager.FindByEmailAsync(request.Email);

        if (customer == null)
            return Unauthorized("Invalid email or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(
            customer,
            request.Password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
            return Unauthorized("Invalid email or password.");

        return await CreateAuthResponse(customer);
    }

    // POST: api/auth/forgot-password
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordRequest request)
    {
        const string message =
            "If an account exists with this email, an OTP will be sent.";

        var customer =
            await _userManager.FindByEmailAsync(request.Email);

        if (customer == null)
            return Ok(new { Message = message });

        var now = DateTime.UtcNow;

        // Prevent frequent OTP resend requests.
        var recentOtp = await _dbContext.PasswordResetOtps
            .Where(x => x.CustomerId == customer.Id)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (recentOtp != null &&
            recentOtp.CreatedAtUtc > now.AddSeconds(-60))
        {
            return Ok(new { Message = message });
        }

        // Invalidate all previous OTPs and reset authorizations.
        var oldOtps = await _dbContext.PasswordResetOtps
            .Where(x => x.CustomerId == customer.Id)
            .ToListAsync();

        foreach (var oldOtp in oldOtps)
        {
            oldOtp.IsUsed = true;
            oldOtp.ResetGrantHash = null;
            oldOtp.ResetGrantExpiresAtUtc = null;
        }

        // Generate a cryptographically random six-digit OTP.
        var otp = RandomNumberGenerator.GetInt32(100000, 1000000)
            .ToString();

        var otpRecord = new PasswordResetOtp
        {
            CustomerId = customer.Id,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(5),
            FailedAttempts = 0,
            IsUsed = false
        };

        // Store only the hashed OTP.
        otpRecord.OtpHash =
            _passwordHasher.HashPassword(otpRecord, otp);

        _dbContext.PasswordResetOtps.Add(otpRecord);

        await _dbContext.SaveChangesAsync();

        // Send OTP through MailKit.
        var emailBody = $"""
        <h2>VegetableStore Password Reset</h2>
        <p>Your password reset verification code is:</p>
        <h1 style="letter-spacing:8px;">{otp}</h1>
        <p>This code expires in 5 minutes.</p>
        <p>If you did not request this, ignore this email.</p>
        """;

        try
        {
            await _emailService.SendEmailAsync(
                customer.Email!,
                "VegetableStore - Password Reset OTP",
                emailBody);
        }
        catch
        {
            otpRecord.IsUsed = true;
            await _dbContext.SaveChangesAsync();

            return StatusCode(
                500,
                new
                {
                    Message = "Unable to send the verification email."
                });
        }

        return Ok(new { Message = message });
    }

    // POST: api/auth/verify-otp
    [HttpPost("verify-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOtp(
        VerifyOtpRequest request)
    {
        // Validate the six-digit OTP.
        if (string.IsNullOrEmpty(request.Otp) ||
            request.Otp.Length != 6 ||
            !request.Otp.All(char.IsDigit))
        {
            return BadRequest("Invalid or expired verification code.");
        }

        var customer =
            await _userManager.FindByEmailAsync(request.Email);

        if (customer == null)
            return BadRequest("Invalid or expired verification code.");

        var otpRecord = await _dbContext.PasswordResetOtps
            .Where(x => x.CustomerId == customer.Id && !x.IsUsed)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (otpRecord == null ||
            otpRecord.ExpiresAtUtc <= DateTime.UtcNow ||
            otpRecord.FailedAttempts >= 5)
        {
            return BadRequest("Invalid or expired verification code.");
        }

        var verification =
            _passwordHasher.VerifyHashedPassword(
                otpRecord,
                otpRecord.OtpHash,
                request.Otp);

        if (verification == PasswordVerificationResult.Failed)
        {
            otpRecord.FailedAttempts++;

            if (otpRecord.FailedAttempts >= 5)
                otpRecord.IsUsed = true;

            await _dbContext.SaveChangesAsync();

            return BadRequest("Incorrect verification code.");
        }

        // OTP is now consumed and cannot be reused.
        otpRecord.IsUsed = true;

        // Generate a separate random reset authorization.
        var resetGrant = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(32))
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        otpRecord.ResetGrantHash =
            _passwordHasher.HashPassword(otpRecord, resetGrant);

        otpRecord.ResetGrantExpiresAtUtc =
            DateTime.UtcNow.AddMinutes(10);

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            Message = "Email verified successfully.",
            ResetGrant = resetGrant
        });
    }

    // POST: api/auth/reset-password
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword) ||
            request.NewPassword != request.ConfirmPassword)
        {
            return BadRequest("Passwords do not match.");
        }

        var customer =
            await _userManager.FindByEmailAsync(request.Email);

        if (customer == null)
            return BadRequest("Invalid password reset request.");

        var otpRecord = await _dbContext.PasswordResetOtps
            .Where(x => x.CustomerId == customer.Id &&
                        x.IsUsed &&
                        x.ResetGrantHash != null)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (otpRecord == null ||
            otpRecord.ResetGrantExpiresAtUtc == null ||
            otpRecord.ResetGrantExpiresAtUtc <= DateTime.UtcNow)
        {
            return BadRequest(
                "Password reset authorization expired.");
        }

        var grantResult =
            _passwordHasher.VerifyHashedPassword(
                otpRecord,
                otpRecord.ResetGrantHash!,
                request.ResetGrant);

        if (grantResult == PasswordVerificationResult.Failed)
        {
            return BadRequest(
                "Invalid password reset authorization.");
        }

        // Generate an Identity reset token on the server.
        var identityToken =
            await _userManager.GeneratePasswordResetTokenAsync(customer);

        var result = await _userManager.ResetPasswordAsync(
            customer,
            identityToken,
            request.NewPassword);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Errors = result.Errors.Select(x => x.Description)
            });
        }

        // Consume the reset authorization.
        otpRecord.ResetGrantHash = null;
        otpRecord.ResetGrantExpiresAtUtc = null;

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            Message = "Your password has been reset successfully."
        });
    }

    // Create authentication response.
    private async Task<IActionResult> CreateAuthResponse(
        Customer customer)
    {
        var (token, expiresAt) =
            await _jwtService.GenerateTokenAsync(customer);

        var roles =
            await _userManager.GetRolesAsync(customer);

        var response = new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            CustomerId = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email ?? string.Empty,
            Roles = roles
        };

        return Ok(response);
    }
}
