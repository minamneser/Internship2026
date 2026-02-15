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
                new Category { Name = "Tablet" }
            );

                await context.SaveChangesAsync();
            }
        }
    }
}
