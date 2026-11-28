namespace VegetableStore.Mobile.Models;

public class CreateOrderRequest
{
    public List<CreateOrderItemRequest> Items { get; set; } = new();
    public string DeliveryAddress { get; set; } = string.Empty;
    public bool ConfirmChanges { get; set; }
}

public class CreateOrderItemRequest
{
    public int VegetableId { get; set; }
    public decimal Quantity { get; set; }
}