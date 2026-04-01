using Internship2026.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //OrderItem
        modelBuilder.Entity<OrderItem>()
            .HasKey(oi => new { oi.OrderId, oi.ItemId });
        modelBuilder.Entity<Item>()
            .Property(i => i.Price)
            .HasPrecision(18, 2);

        //Item
        modelBuilder.Entity<Item>()
            .Property(i => i.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        //Customer
        modelBuilder.Entity<Customer>()
            .Property(c => c.RegisteredAt)
            .HasDefaultValueSql("GETDATE()");

        //CategorySeeding
        //modelBuilder.Entity<Category>()
        //    .HasData(
        //        new Category { Id = 1, Name = "Mobile Phones" },
        //        new Category { Id = 2, Name = "Laptops" },
        //        new Category { Id = 3, Name = "Tablet" }
        //    );
    }

    public DbSet<Item> Items { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

}