
using System.Net.Http.Json;
using VegetableStore.Mobile.Models;

namespace VegetableStore.Mobile.Services;

public class VegetableApiService
{
    public const string RequestUri = "api/Vegetables";

    private readonly HttpClient _httpClient;

    public VegetableApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Fetch vegetables from API
    public async Task<List<Vegetable>> GetVegetablesAsync()
    {
        var baseAddress = _httpClient.BaseAddress
            ?? throw new InvalidOperationException(
                "HttpClient BaseAddress has not been configured.");

        var requestUrl = new Uri(baseAddress, RequestUri);

        System.Diagnostics.Debug.WriteLine(
            $"API REQUEST URL: {requestUrl}");

        var response = await _httpClient.GetAsync(requestUrl);

        System.Diagnostics.Debug.WriteLine(
            $"API STATUS: {response.StatusCode}");

        response.EnsureSuccessStatusCode();

        var vegetables =
            await response.Content.ReadFromJsonAsync<List<Vegetable>>()
            ?? new List<Vegetable>();

        System.Diagnostics.Debug.WriteLine(
            $"Vegetables API Status: {(int)response.StatusCode} - {response.StatusCode}");

        // Convert image paths into platform-compatible URLs.
        foreach (var vegetable in vegetables)
        {
            if (string.IsNullOrWhiteSpace(vegetable.ImageUrl))
                continue;

            var imagePath = Uri.TryCreate(
                vegetable.ImageUrl,
                UriKind.Absolute,
                out var oldUri)
                    ? oldUri.PathAndQuery
                    : vegetable.ImageUrl;

            vegetable.ImageUrl = new Uri(
                baseAddress,
                imagePath.TrimStart('/')).ToString();
        }

        return vegetables;
    }

    // Create a new vegetable
    public async Task CreateVegetableAsync(
        string name,
        decimal price,
        decimal quantity,
        int categoryId,
        string? imageUrl,
        string? description,
        string? benefits,
        string? disadvantages,
        string? nutritionalInfo,
        string? storageTips)
    {
        var newVegetable = new
        {
            Name = name,
            Price = price,
            Quantity = quantity,
            CategoryId = categoryId,
            ImageUrl = imageUrl,
            Description = description,
            Benefits = benefits,
            Disadvantages = disadvantages,
            NutritionalInfo = nutritionalInfo,
            StorageTips = storageTips
        };

        var response = await _httpClient.PostAsJsonAsync(
            RequestUri,
            newVegetable);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"API Error ({(int)response.StatusCode}): {error}");
        }
    }

    // Update an existing vegetable
    public async Task UpdateVegetableAsync(
        int id,
        string name,
        decimal price,
        decimal quantity,
        int categoryId,
        string? imageUrl,
        string? description,
        string? benefits,
        string? disadvantages,
        string? nutritionalInfo,
        string? storageTips)
    {
        var updatedVegetable = new
        {
            Name = name,
            Price = price,
            Quantity = quantity,
            CategoryId = categoryId,
            ImageUrl = imageUrl,
            Description = description,
            Benefits = benefits,
            Disadvantages = disadvantages,
            NutritionalInfo = nutritionalInfo,
            StorageTips = storageTips
        };

        var response = await _httpClient.PutAsJsonAsync(
            $"{RequestUri}/{id}",
            updatedVegetable);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"API Error ({(int)response.StatusCode}): {error}");
        }
    }

    // Upload vegetable image
    public async Task<string> UploadImageAsync(FileResult imageFile)
    {
        using var content = new MultipartFormDataContent();

        await using var stream = await imageFile.OpenReadAsync();

        using var imageContent = new StreamContent(stream);

        imageContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(
                imageFile.ContentType ?? "application/octet-stream");

        content.Add(imageContent, "file", imageFile.FileName);

        var response = await _httpClient.PostAsync(
            "api/Images/upload",
            content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Image upload failed ({(int)response.StatusCode}): {error}");
        }

        var result =
            await response.Content.ReadFromJsonAsync<ImageUploadResponse>();

        return result?.ImageUrl
            ?? throw new InvalidOperationException(
                "API did not return an image URL.");
    }

    private class ImageUploadResponse
    {
        public string ImageUrl { get; set; } = string.Empty;
    }

    // Fetch categories from API
    public async Task<List<Category>> GetCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/Categories");

            System.Diagnostics.Debug.WriteLine(
                $"Categories API Status: {response.StatusCode}");

            response.EnsureSuccessStatusCode();

            var categories = await response.Content
                .ReadFromJsonAsync<List<Category>>();

            return categories ?? new List<Category>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Categories API Error: {ex}");

            throw;
        }
    }

    // Delete vegetable
    public async Task DeleteVegetableAsync(int id)
    {
        var response = await _httpClient.DeleteAsync(
            $"{RequestUri}/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Delete failed ({(int)response.StatusCode}): {error}");
        }
    }

    // Register user or admin
    public async Task RegisterUserAsync(
        string username,
        string email,
        string password,
        string role)
    {
        var newUser = new
        {
            Username = username,
            Email = email,
            Password = password,
            Role = role
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/Users/register",
            newUser);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Registration failed ({(int)response.StatusCode}): {error}");
        }
    }
}
