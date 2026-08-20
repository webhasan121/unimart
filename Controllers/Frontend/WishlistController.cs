using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Frontend;

public class WishlistController : Controller
{
    [HttpGet("wishlist")]
    public IActionResult Index() => View("~/Views/Frontend/Wishlist/Index.cshtml");
}
