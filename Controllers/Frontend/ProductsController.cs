using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unimart.Data;

namespace Unimart.Controllers.Frontend;

[Route("products")]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    public ProductsController(ApplicationDbContext dbContext) => _dbContext = dbContext;

    [HttpGet("details")]
    [HttpGet("details/{slug}")]
    public async Task<IActionResult> Details(string? slug = null)
    {
        var product = int.TryParse(slug, out var id)
            ? await _dbContext.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Brand)
                .Include(p => p.AttributeSelections).ThenInclude(s => s.ProductAttribute)
                .Include(p => p.AttributeSelections).ThenInclude(s => s.ProductAttributeValue)
                .FirstOrDefaultAsync(p => p.Id == id)
            : await _dbContext.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Brand)
                .Include(p => p.AttributeSelections).ThenInclude(s => s.ProductAttribute)
                .Include(p => p.AttributeSelections).ThenInclude(s => s.ProductAttributeValue)
                .OrderByDescending(p => p.CreatedAtUtc).FirstOrDefaultAsync();
        if (product is null) return NotFound();
        ViewBag.Product = product;
        return View("~/Views/Frontend/Products/Details.cshtml");
    }
}
