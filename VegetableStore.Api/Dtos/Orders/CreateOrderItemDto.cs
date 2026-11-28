using System.ComponentModel.DataAnnotations;

namespace VegetableStore.Api.Dtos.Orders
{
    public class CreateOrderItemDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid vegetable ID")]
        public int VegetableId { get; set; }

        [Range(typeof(decimal), "0.01", "999999")]
        public decimal Quantity { get; set; }
    }
}
