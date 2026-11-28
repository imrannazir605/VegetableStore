namespace VegetableStore.Api.Dtos.Orders
{
    public class OrderItemResponseDto
    {
        public int VegetableId { get; set; }

        public string VegetableName { get; set; } = string.Empty;

        public decimal  UnitPrice { get; set; }

        public decimal Quantity { get; set; }

        public decimal Subtotal { get; set; }
    }
}
