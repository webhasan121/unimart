using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unimart.Data;

namespace Unimart.Controllers.Frontend;

public class ShopController : Controller
{
    private readonly ApplicationDbContext _dbContext;

    public ShopController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("shop")]
    public async Task<IActionResult> Index(int page = 1)
    {
        page = Math.Max(1, page);
        var categories = await _dbContext.Categories
            .AsNoTracking()
            .Where(category => category.Status.ToLower() == "published")
            .OrderBy(category => category.Name)
            .Take(8)
            .ToListAsync();

        ViewBag.FeaturedCategories = categories;
        const int pageSize = 12;
        var productsQuery = _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Where(product => product.Status.ToLower() == "published")
            .OrderByDescending(product => product.CreatedAtUtc);
        var totalProducts = await productsQuery.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalProducts / (double)pageSize));
        page = Math.Min(page, totalPages);
        ViewBag.Products = await productsQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        return View("~/Views/Frontend/Shop/Index.cshtml");
    }

    [HttpGet("categories")]
    [HttpGet("categories/{slug}")]
    public IActionResult Categories(string? slug = null) => View("~/Views/Frontend/Shop/Categories.cshtml");

    [HttpGet("brands")]
    public IActionResult Brands() => View("~/Views/Frontend/Shop/Brands.cshtml");

    [HttpGet("deals")]
    public IActionResult Deals() => View("~/Views/Frontend/Shop/Deals.cshtml");
}
