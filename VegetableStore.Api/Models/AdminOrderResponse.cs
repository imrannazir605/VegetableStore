namespace VegetableStore.Mobile.Models;

public class AdminOrderResponse
{
    public int Id { get; set; }

    public string CustomerId { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string CustomerPhone { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string DeliveryAddress { get; set; } = string.Empty;

    public List<AdminOrderItemResponse> Items { get; set; } = new();
}