namespace VegetableStore.Api.Models
{
    public class OrderItem
    {
        public int Id{ get; set; }
        public int OrderId { get; set; }

        public int VegetableId { get; set; }

        public string VegetableName { get; set; } = "";

        public decimal UnitPrice { get; set; }

        public decimal Quantity { get; set; }

        public decimal Subtotal { get; set; }

        public Order? Order { get; set; }

    }
}
