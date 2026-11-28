namespace VegetableStore.Mobile.Models;

public class Vegetable
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal Quantity { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    // Vegetable information
    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public string? Benefits { get; set; }

    public string? Disadvantages { get; set; }

    public string? NutritionalInfo { get; set; }

    public string? StorageTips { get; set; }

    public string StockStatus =>
        Quantity == 0 ? "Out Of Stock" : Quantity <= 5 ? "Low Stock" : "In Stock";
}