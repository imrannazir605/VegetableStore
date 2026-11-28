namespace VegetableStore.Api.DTOs.Vegetables;

public class VegetableResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal Quantity { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public string? Benefits { get; set; }

    public string? Disadvantages { get; set; }

    public string? NutritionalInfo { get; set; }

    public string? StorageTips { get; set; }
}