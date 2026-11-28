
namespace VegetableStore.Mobile.Models;

public class OrderReviewResponse
{
    public List<OrderReviewItemResponse> Items { get; set; } = new();

    public decimal TotalAmount { get; set; }

    public bool RequiresConfirmation { get; set; }

    public List<string> Messages { get; set; } = new();
}

public class OrderReviewItemResponse
{
    public int VegetableId { get; set; }

    public string VegetableName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public decimal RequestedQuantity { get; set; }

    public decimal AvailableQuantity { get; set; }

    public decimal FinalQuantity { get; set; }

    public decimal Subtotal { get; set; }
}
