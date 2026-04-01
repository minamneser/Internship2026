using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Internship2026.Models;
using Internship2026.DTOs.Item;

namespace Internship2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemDto>>> GetItems()
        {
            return await _context.Items
                .Select(i => new ItemDto
            {
                Id = i.Id,
                Name = i.Name,
                Price = i.Price,
                StockQuantity = i.StockQuantity,
                CreatedAt = i.CreatedAt,
                Description =  i.Description,
                CategoryName = i.Category.Name
            }).ToListAsync();
        }

        // GET: api/Items/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDto>> GetItem(int id)
        {
            var item = await _context.Items
                .Where(i => i.Id == id)
                .Select(i => new ItemDto
            {
                Id = i.Id,
                Name = i.Name,
                Price = i.Price,
                StockQuantity = i.StockQuantity,
                CreatedAt = i.CreatedAt,
                Description =  i.Description,
                CategoryName = i.Category.Name
            }).FirstOrDefaultAsync();
            

            if (item == null)
            {
                return NotFound();
            }

            return item;
        }

        // GET: api/Items/category/5
        [HttpGet("ItemsWithCategory/{categoryId}")]
        public async Task<ActionResult<IEnumerable<ItemDto>>> GetItemsByCategory(int categoryId)
        {
            var items = await _context.Items
                .Where(i => i.CategoryId == categoryId)
                .Select(i => new ItemDto
            {
                Id = i.Id,
                Name = i.Name,
                Price = i.Price,
                StockQuantity = i.StockQuantity,
                CreatedAt = i.CreatedAt,
                Description = i.Description,
                CategoryName = i.Category.Name
            }).ToListAsync();

            if (items == null || items.Count == 0)
            {
                return NotFound();
            }

            return items;
        }


        // PUT: api/Items/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutItem(int id, ItemDto item)
        {
            if (id != item.Id)
            {
                return BadRequest();
            }

            var itemToUpdate = await _context.Items.Include(i => i.Category).FirstOrDefaultAsync(i => i.Id == id);
            

            if (itemToUpdate == null)
            {
                return NotFound();
            }
            itemToUpdate.Name = item.Name;
            itemToUpdate.Price = item.Price;
            itemToUpdate.StockQuantity = item.StockQuantity;
            itemToUpdate.Description = item.Description;
            itemToUpdate.Category.Name = item.CategoryName;
            

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Items
        [HttpPost]
        public async Task<ActionResult<CreateItemDto>> PostItem(CreateItemDto dto)
        {
            var item = new Item
            {
                Name = dto.Name,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CreatedAt = DateTime.UtcNow,
                Description = dto.Description,
                CategoryId = dto.CategoryId
            };
            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            var result = new ItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price,
                StockQuantity = item.StockQuantity,
                CreatedAt = item.CreatedAt,
                Description = item.Description,
                CategoryName = (await _context.Categories.FindAsync(item.CategoryId)).Name
            };

            return CreatedAtAction("GetItem", new { id = item.Id }, result);
        }

        // DELETE: api/Items/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ItemExists(int id)
        {
            return _context.Items.Any(e => e.Id == id);
        }
    }
}
