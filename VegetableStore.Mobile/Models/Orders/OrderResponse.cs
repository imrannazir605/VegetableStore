namespace VegetableStore.Mobile.Models;

public class OrderResponse
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;

    public List<OrderItemResponse> Items { get; set; } = new();
}

public class OrderItemResponse
{
    public int VegetableId { get; set; }
    public string VegetableName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal Quantity { get; set; }
    public decimal Subtotal { get; set; }
}