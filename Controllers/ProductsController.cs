using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventorySystem.Data;
using InventorySystem.Models;
using InventorySystem.DTOs;

namespace InventorySystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext ctx) => _context = ctx;

    // GET all
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProducts()
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryName = p.Category != null ? p.Category.Name : "",
                IsActive = p.IsActive
            })
            .ToListAsync();

        return Ok(products);
    }

    // GET by id
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductResponseDto>> GetProduct(int id)
    {
        var p = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (p == null) return NotFound("Бараа олдсонгүй");

        return Ok(new ProductResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            CategoryName = p.Category != null ? p.Category.Name : "",
            IsActive = p.IsActive
        });
    }

    // POST
    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>> CreateProduct(CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var catExists = await _context.Categories
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!catExists)
            return BadRequest("Ийм ангилал байхгүй");

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            IsActive = true
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct),
            new { id = product.Id },
            new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryName = "",
                IsActive = product.IsActive
            });
    }

    // DELETE (soft delete)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var p = await _context.Products.FindAsync(id);

        if (p == null) return NotFound();

        p.IsActive = false;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}