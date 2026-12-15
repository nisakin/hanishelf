using System.Linq;
using Hanishelf.Entities.Models;
using Microsoft.EntityFrameworkCore;


namespace Hanishelf.DataAccess.Context
{
    public class HanishelfDbContext : DbContext

    {
      public HanishelfDbContext(DbContextOptions<HanishelfDbContext> options)
      : base(options)
      {
      }

      public DbSet<Company> Companies { get; set; } = null!;
      public DbSet<User> Users { get; set; } = null!;
      public DbSet<Category> Categories { get; set; } = null!;
      public DbSet<Product> Products { get; set; } = null!;
      public DbSet<Warehouse> Warehouses { get; set; } = null!;
      public DbSet<WarehouseStock> WarehouseStocks { get; set; } = null!;
      public DbSet<StockMovement> StockMovements { get; set; } = null!;
      public DbSet<Order> Orders { get; set; } = null!;
      public DbSet<OrderItem> OrderItems { get; set; } = null!;

      protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Product>()
        .Property(p => p.PurchasePrice)
        .HasPrecision(18, 2);

    modelBuilder.Entity<Product>()
        .Property(p => p.SalePrice)
        .HasPrecision(18, 2);

    modelBuilder.Entity<Order>()
        .Property(o => o.TotalAmount)
        .HasPrecision(18, 2);

    modelBuilder.Entity<OrderItem>()
        .Property(oi => oi.UnitPrice)
        .HasPrecision(18, 2);

    modelBuilder.Entity<OrderItem>()
        .Property(oi => oi.TotalPrice)
        .HasPrecision(18, 2);

        foreach (var foreignKey in modelBuilder.Model
    .GetEntityTypes()
    .SelectMany(entity => entity.GetForeignKeys()))
{
    foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
}
}
    } 
}