using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Unimart.Data;
using Unimart.Models;

namespace Unimart.Controllers.Frontend;

public class CartController : Controller
{
    private readonly ApplicationDbContext _db;
    public CartController(ApplicationDbContext db) => _db = db;

    [HttpGet("cart")]
    public IActionResult Index() => View("~/Views/Frontend/Cart/Index.cshtml");

    [HttpPost("cart/items")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(int productId, int quantity = 1)
    {
        if (User.Identity?.IsAuthenticated != true)
            return Unauthorized(new { loginUrl = "/account/signin" });

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId && p.Status == "Published");
        if (userId is null || product is null) return NotFound();

        var cart = await _db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            _db.Carts.Add(cart);
        }

        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
        {
            item = new CartItem { ProductId = productId, Quantity = Math.Max(1, quantity), UnitPrice = product.Price };
            cart.Items.Add(item);
        }
        else
        {
            item.Quantity += Math.Max(1, quantity);
            item.UnitPrice = product.Price;
            item.UpdatedAtUtc = DateTime.UtcNow;
        }

        cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { success = true, count = cart.Items.Sum(i => i.Quantity) });
    }

    [HttpGet("cart/items")]
    public async Task<IActionResult> Items()
    {
        if (User.Identity?.IsAuthenticated != true)
            return Ok(new
            {
                items = Array.Empty<object>(),
                count = 0,
                subtotal = 0m,
                shipping = 0m
            });
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var items = await _db.CartItems.AsNoTracking().Where(i => i.Cart.UserId == userId)
            .Include(i => i.Product).Select(i => new { i.ProductId, i.Product.Name, i.Product.Sku, i.Product.ThumbnailUrl, i.Quantity, i.UnitPrice }).ToListAsync();
        return Ok(new { items, count = items.Sum(i => i.Quantity), subtotal = items.Sum(i => i.Quantity * i.UnitPrice), shipping = items.Count > 0 ? 10m : 0m });
    }

    [HttpPost("cart/items/quantity")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
    {
        if (User.Identity?.IsAuthenticated != true) return Unauthorized(new { loginUrl = "/account/signin" });
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var item = await _db.CartItems.Include(i => i.Cart).FirstOrDefaultAsync(i => i.ProductId == productId && i.Cart.UserId == userId);
        if (item is null) return NotFound();
        item.Quantity = Math.Max(1, quantity);
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.Cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { success = true, quantity = item.Quantity });
    }

    [HttpPost("cart/items/remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        if (User.Identity?.IsAuthenticated != true) return Unauthorized(new { loginUrl = "/account/signin" });
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var item = await _db.CartItems.Include(i => i.Cart)
            .FirstOrDefaultAsync(i => i.ProductId == productId && i.Cart.UserId == userId);
        if (item is null) return NotFound();
        item.Cart.UpdatedAtUtc = DateTime.UtcNow;
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

}
