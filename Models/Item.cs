using System.ComponentModel.DataAnnotations;

namespace Internship2026.Models
{
    public class Item
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Description { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
