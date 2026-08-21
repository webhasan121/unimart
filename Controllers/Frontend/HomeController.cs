using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Unimart.Data;
namespace Unimart.Controllers.Frontend;

public class HomeController : Controller
{


    private readonly ApplicationDbContext _dbContext;

    public HomeController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("")]
    [HttpGet("home-electronics")]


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
        const int pageSize = 10;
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
        return View("~/Views/Frontend/Home/Index.cshtml");
    }
}