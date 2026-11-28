
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VegetableStore.Api.Models;

namespace VegetableStore.Api.Data;

public class VegetableStoreDbContext
    : IdentityDbContext<Customer>
{
    public VegetableStoreDbContext(
        DbContextOptions<VegetableStoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Vegetable> Vegetables => Set<Vegetable>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<PasswordResetOtp> PasswordResetOtps
        => Set<PasswordResetOtp>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vegetable>()
            .HasOne(v => v.Category)
            .WithMany(c => c.Vegetables)
            .HasForeignKey(v => v.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(v => v.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(v => v.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Orders)
            .WithOne(o => o.Customer)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PasswordResetOtp>()
            .HasIndex(x => x.CustomerId);
    }
}
