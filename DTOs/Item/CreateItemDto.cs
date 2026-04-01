using System.ComponentModel.DataAnnotations;

namespace Internship2026.DTOs.Item
{
    public class CreateItemDto
    {
        [Required]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Description { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
