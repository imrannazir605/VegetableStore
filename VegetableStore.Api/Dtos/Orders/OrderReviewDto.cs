
namespace VegetableStore.Api.Dtos.Orders;

public class OrderReviewDto
{
    public List<OrderReviewItemDto> Items { get; set; } = new();

    public decimal TotalAmount { get; set; }

    public bool RequiresConfirmation { get; set; }

    public List<string> Messages { get; set; } = new();
}
