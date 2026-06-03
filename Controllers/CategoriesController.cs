using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventorySystem.Data;
using InventorySystem.Models;

namespace InventorySystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext ctx) => _context = ctx;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
    var categories = await _context.Categories
        .Include(c => c.Products.Where(p => p.IsActive))
        .Select(c => new
        {
            c.Id,
            c.Name,
            c.Description,
            Products = c.Products
                .Where(p => p.IsActive)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.StockQuantity
    })
        })
        .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
{
    var cat = await _context.Categories
        .Where(c => c.Id == id)
        .Select(c => new
        {
            c.Id,
            c.Name,
            c.Description,
            Products = c.Products
                .Where(p => p.IsActive)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.StockQuantity
                })
        })
        .FirstOrDefaultAsync();
 
        if (cat == null)
            return NotFound();

        return Ok(cat);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Category cat)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _context.Categories.Add(cat);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = cat.Id }, cat);
    }
}