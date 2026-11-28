namespace VegetableStore.Api.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // One category can have many vegetables
    public ICollection<Vegetable> Vegetables { get; set; }
        = new List<Vegetable>();
}