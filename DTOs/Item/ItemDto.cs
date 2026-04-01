namespace Internship2026.DTOs.Item
{
    public class ItemDto
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Description { get; set; }
        public String CategoryName { get; set; }
    }
}
