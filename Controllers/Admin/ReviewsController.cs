using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/reviews")]
public class ReviewsController : Controller
{
    [HttpGet("products")]
    public IActionResult Products() => View("~/Views/Admin/Reviews/ProductReviews.cshtml");
}