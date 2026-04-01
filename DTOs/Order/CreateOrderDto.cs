using System.ComponentModel.DataAnnotations;

namespace Internship2026.DTOs.Order
{
    public class CreateOrderDto
    {
        [Required]
        public int CustomerId { get; set; }
        public List<CreateOrderItemDto> Items { get; set; }

    }
}
