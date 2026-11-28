
namespace VegetableStore.Api.Dtos.Orders;

public class OrderReviewItemDto
{
    public int VegetableId { get; set; }

    public string VegetableName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public decimal RequestedQuantity { get; set; }

    public decimal AvailableQuantity { get; set; }

    public decimal FinalQuantity { get; set; }

    public decimal Subtotal { get; set; }
}
