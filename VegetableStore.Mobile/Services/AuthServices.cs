
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using VegetableStore.Mobile.Models.Auth;

namespace VegetableStore.Mobile.Services;

public class AuthService
{

    // The AuthService class is responsible for handling user authentication,
    // including registration, login, and logout operations.
    // It communicates with the backend API to perform these actions and securely stores
    // the authentication token and user information on the device.
    private readonly HttpClient _httpClient;

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    // The RegisterAsync method sends a registration request to the backend API
    // and handles
    public async Task<(bool Success, string Message, AuthResponse? Data)>
        RegisterAsync(RegisterRequest request)
    {
        return await SendAuthRequestAsync("api/Auth/register", request);
    }




    // The LoginAsync method sends a login request to the backend API and handles
    // the response.
    public async Task<(bool Success, string Message, AuthResponse? Data)>
        LoginAsync(LoginRequest request)
    {
        return await SendAuthRequestAsync("api/Auth/login", request);
    }


    // The ForgotPasswordAsync method sends a request to the
    // backend API to initiate
    public async Task<(bool Success, string Message)>
        ForgotPasswordAsync(string email)
    {
        try
        {
            var request = new ForgotPasswordRequest
            {
                Email = email
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/Auth/forgot-password",
                request);

            var result = await response.Content
                .ReadFromJsonAsync<JsonElement>();

            if (!response.IsSuccessStatusCode)
            {
                return (false, ExtractErrorMessage(
                    result.ToString()));
            }

            var message = result.TryGetProperty(
                "message", out var property)
                ? property.GetString()
                : "If an account exists, an OTP will be sent.";

            return (true, message ?? "OTP request submitted.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"FORGOT PASSWORD ERROR: {ex}");

            return (false, "Unable to send OTP. Please try again.");
        }
    }

    // The VerifyOtpAsync method
    // sends a request to the backend API to verify the OTP
    public async Task<(bool Success, string Message, string? ResetGrant)>
        VerifyOtpAsync(string email, string otp)
    {
        try
        {
            var request = new VerifyOtpRequest
            {
                Email = email,
                Otp = otp
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/Auth/verify-otp",
                request);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return (false, ExtractErrorMessage(responseText), null);
            }

            var result = JsonDocument.Parse(responseText).RootElement;

            var resetGrant = result.TryGetProperty(
                "resetGrant", out var grantProperty)
                ? grantProperty.GetString()
                : null;

            if (string.IsNullOrWhiteSpace(resetGrant))
                return (false, "Invalid server response.", null);

            return (
                true,
                "Email verified successfully.",
                resetGrant);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"OTP VERIFICATION ERROR: {ex}");

            return (false, "Unable to verify OTP. Please try again.", null);
        }
    }


    public async Task<(bool Success, string Message)>
        ResetPasswordAsync(ResetPasswordRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/Auth/reset-password",
                request);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return (false, ExtractErrorMessage(responseText));
            }

            using var document = JsonDocument.Parse(responseText);

            var message = document.RootElement.TryGetProperty(
                "message", out var property)
                ? property.GetString()
                : "Your password has been reset successfully.";

            return (true, message ?? "Password reset successful.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"RESET PASSWORD ERROR: {ex}");

            return (false, "Unable to reset password. Please try again.");
        }
    }





    // The SendAuthRequestAsync method is a private helper method that sends an
    // authentication request

    private async Task<(bool Success, string Message, AuthResponse? Data)>
        SendAuthRequestAsync(string endpoint, object request)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("LOGIN: Sending API request...");

            var response = await _httpClient.PostAsJsonAsync(endpoint, request);

            System.Diagnostics.Debug.WriteLine(
                $"LOGIN: API Status: {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                Debug.WriteLine($"REGISTER/LOGIN STATUS: {response.StatusCode}");
                Debug.WriteLine($"REGISTER/LOGIN RESPONSE: {error}");

                return (false, ExtractErrorMessage(error), null);
            }

            System.Diagnostics.Debug.WriteLine(
                "LOGIN: Deserializing response...");

            var data = await response.Content.ReadFromJsonAsync<AuthResponse>();

            if (data == null || string.IsNullOrWhiteSpace(data.Token))
                return (false, "The server returned an invalid response.", null);

            System.Diagnostics.Debug.WriteLine(
                "LOGIN: Response received successfully.");

            System.Diagnostics.Debug.WriteLine(
                "LOGIN: Saving authentication information...");

            await SecureStorage.Default.SetAsync("auth_token", data.Token);

            System.Diagnostics.Debug.WriteLine("LOGIN: Token saved.");

            if (!string.IsNullOrWhiteSpace(data.CustomerId))
                await SecureStorage.Default.SetAsync("customer_id", data.CustomerId);

            if (!string.IsNullOrWhiteSpace(data.FullName))
                await SecureStorage.Default.SetAsync("full_name", data.FullName);

            if (!string.IsNullOrWhiteSpace(data.Email))
                await SecureStorage.Default.SetAsync("email", data.Email);

            await SecureStorage.Default.SetAsync(
                "roles",
                JsonSerializer.Serialize(data.Roles ?? new List<string>()));

            System.Diagnostics.Debug.WriteLine(
                "LOGIN: Authentication information saved.");

            return (true, "Authentication successful.", data);
        }
        catch (HttpRequestException ex)
        {
            System.Diagnostics.Debug.WriteLine($"LOGIN HTTP ERROR: {ex}");

            return (false, "Unable to connect to the server.", null);
        }
        catch (TaskCanceledException ex)
        {
            System.Diagnostics.Debug.WriteLine($"LOGIN TIMEOUT: {ex}");

            return (false, "The request timed out.", null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"LOGIN UNEXPECTED ERROR: {ex}");

            return (false, $"Login failed: {ex.Message}", null);
        }
    }



    // The ExtractErrorMessage method is a private helper method that
    // extracts a user-friendly error message

    private static string ExtractErrorMessage(string error)
    {
        if (string.IsNullOrWhiteSpace(error))
            return "Request failed.";

        try
        {
            using var document = JsonDocument.Parse(error);

            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.String)
                return root.GetString() ?? "Request failed.";

            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("title", out var title))
                    return title.GetString() ?? "Request failed.";

                if (root.TryGetProperty("message", out var message))
                    return message.GetString() ?? "Request failed.";

                if (root.TryGetProperty("detail", out var detail))
                    return detail.GetString() ?? "Request failed.";
            }
        }
        catch (JsonException)
        {
            // The response is plain text, not JSON.
        }

        return error;
    }

    public async Task LogoutAsync()
    {
        SecureStorage.Default.Remove("auth_token");
        SecureStorage.Default.Remove("customer_id");
        SecureStorage.Default.Remove("full_name");
        SecureStorage.Default.Remove("email");
        SecureStorage.Default.Remove("roles");
    }


    //determines if the user is logged in by checking for a
    //stored authentication token.
    public async Task<bool> IsLoggedInAsync()
    {
        var token = await SecureStorage.Default.GetAsync("auth_token");

        return !string.IsNullOrWhiteSpace(token);
    }
}
