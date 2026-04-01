using Internship2026.Models;

namespace Internship2026.DTOs.Order
{
    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
        
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
    }
}
