using System.ComponentModel.DataAnnotations;

namespace VegetableStore.Api.Dtos.Orders;

public class CreateOrderDto
{
    [Required]
    [MinLength(1, ErrorMessage = "An order must contain at least one item.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();

    [Required]
    public string DeliveryAddress { get; set; } = string.Empty;

    public bool ConfirmChanges { get; set; }
}