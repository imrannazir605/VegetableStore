using Microsoft.AspNetCore.Identity;

namespace VegetableStore.Api.Models;


//identity is provide id username email etc
public class Customer : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}