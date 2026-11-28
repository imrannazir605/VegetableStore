using System.ComponentModel.DataAnnotations;
namespace VegetableStore.Api.DTOs.Categories;

public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
