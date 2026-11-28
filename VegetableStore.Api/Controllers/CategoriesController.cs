
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VegetableStore.Api.Data;
using VegetableStore.Api.Models;
using VegetableStore.Api.DTOs.Categories;

namespace VegetableStore.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly VegetableStoreDbContext _context;

    public CategoriesController(VegetableStoreDbContext context)
    {
        _context = context;
    }

    // GET: api/Categories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponseDto>>> GetCategories()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();

        return Ok(categories);
    }

    // GET: api/Categories/1
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryResponseDto>> GetCategory(int id)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .FirstOrDefaultAsync();

        if (category == null)
            return NotFound();

        return Ok(category);
    }

    // POST: api/Categories
    [HttpPost]
    public async Task<ActionResult<CategoryResponseDto>> CreateCategory(
        CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name.Trim()
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var response = new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name
        };

        return CreatedAtAction(
            nameof(GetCategory),
            new { id = category.Id },
            response);
    }

    // PUT: api/Categories/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(
        int id, UpdateCategoryDto dto)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
            return NotFound();

        category.Name = dto.Name.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Categories/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound();

        var hasVegetables = await _context.Vegetables
            .AnyAsync(v => v.CategoryId == id);

        if (hasVegetables)
        {
            return Conflict(
                "Cannot delete this category because vegetables are assigned to it.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
