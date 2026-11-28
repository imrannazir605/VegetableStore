
using System.ComponentModel.DataAnnotations;

namespace VegetableStore.Api.DTOs.Categories;

public class CreateCategoryDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}
