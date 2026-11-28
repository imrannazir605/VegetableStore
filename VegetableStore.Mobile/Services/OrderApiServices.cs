
using System.Net.Http.Json;
using System.Text.Json;
using VegetableStore.Mobile.Models;

namespace VegetableStore.Mobile.Services;

public class OrderApiService
{
    private readonly HttpClient _httpClient;

    public OrderApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<OrderResponse>> GetMyOrdersAsync()
    {
        var orders = await _httpClient.GetFromJsonAsync<List<OrderResponse>>(
            "api/Orders/my-orders");

        return orders ?? new List<OrderResponse>();
    }


    public async Task<OrderSubmissionResult> CreateOrderAsync(
        CreateOrderRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Orders", request);

        var json = await response.Content.ReadAsStringAsync();

        // User is not logged in or their token is invalid.
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "Please login first to place your order.");
        }

        // Handle other API errors.
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Order failed: {response.StatusCode}. {json}");
        }

        using var document = JsonDocument.Parse(json);

        var options = new JsonSerializerOptions(
            JsonSerializerDefaults.Web);

        var root = document.RootElement;

        if (root.TryGetProperty(
                "requiresConfirmation",
                out var requiresConfirmation)
            && requiresConfirmation.GetBoolean())
        {
            return new OrderSubmissionResult
            {
                Review = root.Deserialize<OrderReviewResponse>(options)
            };
        }

        return new OrderSubmissionResult
        {
            Order = root.Deserialize<OrderResponse>(options)
        };
    }


    // Get all customers' orders (Admin only)
    public async Task<List<AdminOrderResponse>> GetAllOrdersAsync()
    {
        var orders = await _httpClient.GetFromJsonAsync<List<AdminOrderResponse>>(
            "api/Orders/admin/all");

        return orders ?? new List<AdminOrderResponse>();
    }

    // Update an order's status (Admin only)
    public async Task UpdateOrderStatusAsync(int orderId, string status)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/Orders/admin/{orderId}/status",
            new UpdateOrderStatusRequest
            {
                Status = status
            });

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Unable to update order status: {response.StatusCode}. {error}");
        }
    }
}

public class OrderSubmissionResult
{
    public OrderResponse? Order { get; set; }

    public OrderReviewResponse? Review { get; set; }
}
