namespace VegetableStore.Api.Models;

public class Vegetable
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal Quantity { get; set; }

    // Foreign key
    public int CategoryId { get; set; }

    // Navigation property
    public Category? Category { get; set; }

    // Vegetable information
    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public string? Benefits { get; set; }

    public string? Disadvantages { get; set; }

    public string? NutritionalInfo { get; set; }

    public string? StorageTips { get; set; }
}