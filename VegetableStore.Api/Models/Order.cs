namespace VegetableStore.Api.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "";
        public string DeliveryAddress { get; set; } = "";

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public Customer? Customer { get; set; }
    }
}
