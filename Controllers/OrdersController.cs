using Internship2026.DTOs.Order;
using Internship2026.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internship2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    TotalPrice = o.TotalPrice,
                    Status = o.Status,
                    CustomerId = o.CustomerId,
                    CustomerName = $"{o.Customer.FirstName} {o.Customer.LastName}"

                }).ToListAsync();
            return Ok(orders);
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrderById(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(c => c.Customer)
                .Where(o => o.Id == id)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    TotalPrice = o.TotalPrice,
                    Status = o.Status,
                    CustomerId = o.CustomerId,
                    CustomerName = $"{o.Customer.FirstName} {o.Customer.LastName}"

                }).FirstOrDefaultAsync();

            if (order == null)
                return NotFound();
            return Ok(order);
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<CreateOrderDto>> CreateOrder(CreateOrderDto dto)
        {
            var customer = await _context.Customers.FindAsync(dto.CustomerId);
            if (customer == null)
            {
                return BadRequest("Invalid CustomerId.");
            }

            var order = new Order
            {
                CustomerId = customer.Id,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                TotalPrice = 0
            };
            order.OrderItems = new List<OrderItem>();

            foreach (var itemDto in dto.Items)
            {
                var product = await _context.Items.FindAsync(itemDto.ProductId);
                if (product == null)
                {
                    return BadRequest($"Invalid ProductId: {itemDto.ProductId}");
                }
                var orderItem = new OrderItem
                {
                    ItemId = product.Id,
                    Quantity = itemDto.Quantity,
                    Price = product.Price
                };

                order.TotalPrice += product.Price * itemDto.Quantity;
                order.OrderItems.Add(orderItem);

            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            var result = new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalPrice = order.TotalPrice,
                Status = order.Status,
                CustomerId = order.CustomerId,
                CustomerName = $"{customer.FirstName} {customer.LastName}"
            };
            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, result);
        }

        // PUT: api/Orders/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderStatus(int id, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        
    }
}
    

