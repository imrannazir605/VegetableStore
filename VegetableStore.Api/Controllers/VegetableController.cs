
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VegetableStore.Api.Data;
using VegetableStore.Api.Models;
using VegetableStore.Api.DTOs.Vegetables;
using Microsoft.AspNetCore.Authorization;

namespace VegetableStore.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VegetablesController : ControllerBase
{
    private readonly VegetableStoreDbContext _context;

    public VegetablesController(VegetableStoreDbContext context)
    {
        _context = context;
    }

    // GET: api/Vegetables

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<VegetableResponseDto>>> GetVegetables()
    {
        var vegetables = await _context.Vegetables
            .AsNoTracking()
            .Select(v => new VegetableResponseDto
            {
                Id = v.Id,
                Name = v.Name,
                Price = v.Price,
                Quantity = v.Quantity,
                CategoryId = v.CategoryId,
                CategoryName = v.Category.Name,

                // Vegetable information
                ImageUrl = v.ImageUrl,
                Description = v.Description,
                Benefits = v.Benefits,
                Disadvantages = v.Disadvantages,
                NutritionalInfo = v.NutritionalInfo,
                StorageTips = v.StorageTips
            })
            .ToListAsync();

        return Ok(vegetables);
    }

    // GET: api/Vegetables/1
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<VegetableResponseDto>> GetVegetable(int id)
    {
        var vegetable = await _context.Vegetables
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new VegetableResponseDto
            {
                Id = v.Id,
                Name = v.Name,
                Price = v.Price,
                Quantity = v.Quantity,
                CategoryId = v.CategoryId,
                CategoryName = v.Category.Name,
                ImageUrl = v.ImageUrl,
                Description = v.Description,
                Benefits = v.Benefits,
                Disadvantages = v.Disadvantages,
                NutritionalInfo = v.NutritionalInfo,
                StorageTips = v.StorageTips
            })
            .FirstOrDefaultAsync();

        if (vegetable == null)
            return NotFound();

        return Ok(vegetable);
    }

    // POST: api/Vegetables
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VegetableResponseDto>> CreateVegetable(
        CreateVegetableDto dto)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!categoryExists)
            return BadRequest("The selected category does not exist.");

        var vegetable = new Vegetable
        {
            Name = dto.Name.Trim(),
            Price = dto.Price,
            Quantity = dto.Quantity,
            CategoryId = dto.CategoryId,
            ImageUrl = dto.ImageUrl,
            Description = dto.Description,
            Benefits = dto.Benefits,
            Disadvantages = dto.Disadvantages,
            NutritionalInfo = dto.NutritionalInfo,
            StorageTips = dto.StorageTips
        };

        _context.Vegetables.Add(vegetable);
        await _context.SaveChangesAsync();

        var response = new VegetableResponseDto
        {
            Id = vegetable.Id,
            Name = vegetable.Name,
            Price = vegetable.Price,
            Quantity = vegetable.Quantity,
            CategoryId = vegetable.CategoryId,
            CategoryName = (await _context.Categories.FindAsync(vegetable.CategoryId))!.Name,
            ImageUrl = vegetable.ImageUrl,
            Description = vegetable.Description,
            Benefits = vegetable.Benefits,
            Disadvantages = vegetable.Disadvantages,
            NutritionalInfo = vegetable.NutritionalInfo,
            StorageTips = vegetable.StorageTips
        };

        return CreatedAtAction(
            nameof(GetVegetable),
            new { id = vegetable.Id },
            response);
    }

    // PUT: api/Vegetables/1
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateVegetable(
        int id, UpdateVegetableDto dto)
    {
        var vegetable = await _context.Vegetables.FindAsync(id);

        if (vegetable == null)
            return NotFound();

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!categoryExists)
            return BadRequest("The selected category does not exist.");

        vegetable.Name = dto.Name.Trim();
        vegetable.Price = dto.Price;
        vegetable.Quantity = dto.Quantity;
        vegetable.CategoryId = dto.CategoryId;
        vegetable.ImageUrl = dto.ImageUrl;
        vegetable.Description = dto.Description;
        vegetable.Benefits = dto.Benefits;
        vegetable.Disadvantages = dto.Disadvantages;
        vegetable.NutritionalInfo = dto.NutritionalInfo;
        vegetable.StorageTips = dto.StorageTips;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Vegetables/1
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteVegetable(int id)
    {
        var vegetable = await _context.Vegetables.FindAsync(id);

        if (vegetable == null)
            return NotFound();

        _context.Vegetables.Remove(vegetable);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
