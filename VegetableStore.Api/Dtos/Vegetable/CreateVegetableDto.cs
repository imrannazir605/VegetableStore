using System.ComponentModel.DataAnnotations;

namespace VegetableStore.Api.DTOs.Vegetables;

public class CreateVegetableDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal Price { get; set; }

    [Range(typeof(decimal), "0.02", "999999999")]
    public decimal Quantity { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    // Additional vegetable information
    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public string? Benefits { get; set; }

    public string? Disadvantages { get; set; }

    public string? NutritionalInfo { get; set; }

    public string? StorageTips { get; set; }
}