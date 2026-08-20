using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Unimart.Data;
using Unimart.Models;
using Unimart.ViewModels.Frontend;
using System.Text.Json;

namespace Unimart.Controllers.Frontend;

[Route("checkout")]
public class CheckoutController : Controller
{
    private readonly ApplicationDbContext _db;
    public CheckoutController(ApplicationDbContext db) => _db = db;

    private async Task<bool> HasCartItemsAsync()
    {
        if (User.Identity?.IsAuthenticated != true) return false;
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return userId is not null && await _db.CartItems.AnyAsync(item => item.Cart.UserId == userId);
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        if (!await HasCartItemsAsync()) return Redirect("/cart");
        var model = TempData.Peek("CheckoutDelivery") is string json
            ? JsonSerializer.Deserialize<DeliveryDetailsViewModel>(json)
            : new DeliveryDetailsViewModel();
        return View("~/Views/Frontend/Checkout/Index.cshtml", model);
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DeliveryDetailsViewModel model)
    {
        if (!await HasCartItemsAsync()) return Redirect("/cart");
        model.FirstName = model.FirstName?.Trim() ?? string.Empty;
        model.LastName = model.LastName?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;
        model.Phone = model.Phone?.Trim() ?? string.Empty;
        model.City = model.City?.Trim() ?? string.Empty;
        model.Postcode = model.Postcode?.Trim() ?? string.Empty;
        model.Address = model.Address?.Trim() ?? string.Empty;
        if (string.Equals(model.City, "Select your City", StringComparison.OrdinalIgnoreCase))
            ModelState.AddModelError(nameof(model.City), "Please select a city.");
        if (!ModelState.IsValid) return View("~/Views/Frontend/Checkout/Index.cshtml", model);
        TempData["CheckoutDelivery"] = JsonSerializer.Serialize(model);
        return RedirectToAction(nameof(Payment));
    }

    [HttpGet("shipping")]
    public async Task<IActionResult> Shipping() => await HasCartItemsAsync()
        ? View("~/Views/Frontend/Checkout/Shipping.cshtml")
        : Redirect("/cart");

    [HttpGet("payment")]
    public async Task<IActionResult> Payment()
    {
        if (!await HasCartItemsAsync()) return Redirect("/cart");
        if (TempData.Peek("CheckoutDelivery") is not string json) return RedirectToAction(nameof(Index));
        return View("~/Views/Frontend/Checkout/Payment.cshtml", JsonSerializer.Deserialize<DeliveryDetailsViewModel>(json));
    }

    [HttpPost("place-order")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(string? paymentMethod, bool acceptedTerms)
    {
        if (User.Identity?.IsAuthenticated != true) return Redirect("/account/signin");
        if (!string.Equals(paymentMethod, "CashOnDelivery", StringComparison.Ordinal))
        {
            TempData["PaymentError"] = "Please select Cash on delivery.";
            return RedirectToAction(nameof(Payment));
        }
        if (!acceptedTerms)
        {
            TempData["PaymentError"] = "You must accept the Terms and Conditions before placing your order.";
            return RedirectToAction(nameof(Payment));
        }
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null || TempData["CheckoutDelivery"] is not string json) return RedirectToAction(nameof(Index));
        var delivery = JsonSerializer.Deserialize<DeliveryDetailsViewModel>(json);
        if (delivery is null) return RedirectToAction(nameof(Index));
        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null || cart.Items.Count == 0) return Redirect("/cart");

        var subtotal = cart.Items.Sum(item => item.Quantity * item.UnitPrice);
        var shipping = 10m;
        var order = new Order
        {
            OrderNumber = $"UM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            UserId = userId,
            FirstName = delivery.FirstName,
            LastName = delivery.LastName,
            Email = delivery.Email,
            Phone = delivery.Phone,
            City = delivery.City,
            Postcode = delivery.Postcode,
            Address = delivery.Address,
            Subtotal = subtotal,
            Shipping = shipping,
            Total = subtotal + shipping,
            Items = cart.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Sku = item.Product.Sku,
                ThumbnailUrl = item.Product.ThumbnailUrl,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };
        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(ThankYou), new { orderId = order.Id });
    }

    [HttpGet("thank-you")]
    public async Task<IActionResult> ThankYou(int orderId)
    {
        if (User.Identity?.IsAuthenticated != true) return Redirect("/account/signin");
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var order = await _db.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == userId);
        return order is null ? Redirect("/cart") : View("~/Views/Frontend/Checkout/ThankYou.cshtml", order);
    }
}
