using Internship2026.DTOs.Category;
using Internship2026.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internship2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }


        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                ItemCount = c.Items.Count
            }).ToListAsync();
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategoryById(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                ItemCount = c.Items.Count
            }).FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        // POST: api/Categories
        [HttpPost]
        public async Task<ActionResult<CreateCategoryDto>> CreateCategory(CreateCategoryDto dto)
        {
            if (await _context.Categories.AnyAsync(c => c.Name == dto.Name))
            {
                return BadRequest("Category with the same name already exists.");
            }

            var category = new Category
            {
                Name = dto.Name,
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                ItemCount = 0
            };

            return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, result);
        }

        // PUT: api/Categories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, CreateCategoryDto dto)
        {
            if (await _context.Categories.AnyAsync(c => c.Name == dto.Name && c.Id != id))
            {
                return BadRequest("Category with the same name already exists.");
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound(); 

            category.Name = dto.Name;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();

            if (await _context.Items.AnyAsync(i => i.CategoryId == id))
            {
                return BadRequest("Cannot delete category with associated items.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
