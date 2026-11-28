namespace VegetableStore.Api.Dtos.Orders
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        
        public List<OrderItemResponseDto> Items { get; set; } = new();
    }
}
