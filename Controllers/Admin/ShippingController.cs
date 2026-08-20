using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/shipping")]
public class ShippingController : Controller
{
    [HttpGet("settings")]
    public IActionResult Settings() => View("~/Views/Admin/Shipping/Settings.cshtml");
}