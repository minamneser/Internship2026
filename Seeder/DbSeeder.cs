using Internship2026.Models;

namespace Internship2026.Seeder
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Mobile Phones" },
                    new Category { Name = "Laptops" },
                    new Category { Name = "Tablets" }
                );
                await context.SaveChangesAsync();
            }

            // Seed Items/Products
            if (!context.Items.Any())
            {
                var mobileCategory = context.Categories.First(c => c.Name == "Mobile Phones");
                var laptopCategory = context.Categories.First(c => c.Name == "Laptops");
                var tabletCategory = context.Categories.First(c => c.Name == "Tablets");

                context.Items.AddRange(
                    new Item { Name = "iPhone 15", Price = 999.99m, CategoryId = mobileCategory.Id, Description = "Latest Apple iPhone model" },
                    new Item { Name = "Samsung Galaxy S23", Price = 899.99m, CategoryId = mobileCategory.Id, Description = "Flagship Samsung smartphone" },
                    new Item { Name = "MacBook Pro 16", Price = 2499.99m, CategoryId = laptopCategory.Id, Description = "Apple laptop with M2 chip" },
                    new Item { Name = "Dell XPS 13", Price = 1299.99m, CategoryId = laptopCategory.Id, Description = "High-performance Dell ultrabook" },
                    new Item { Name = "iPad Pro", Price = 1099.99m, CategoryId = tabletCategory.Id, Description = "Apple tablet with M2 chip" },
                    new Item { Name = "Samsung Galaxy Tab S9", Price = 799.99m, CategoryId = tabletCategory.Id, Description = "Samsung Android tablet" }
                );

                await context.SaveChangesAsync();
            }

            // Seed Customers
            if (!context.Customers.Any())
            {
                context.Customers.AddRange(
                    new Customer { FirstName = "John", LastName = "Doe", Email = "john.doe@example.com" },
                    new Customer { FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com" },
                    new Customer { FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@example.com" }
                );
                await context.SaveChangesAsync();

            }
        }
    }
}
