using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/payments")]
public class PaymentsController : Controller
{
    [HttpGet("settings")]
    public IActionResult Settings() => View("~/Views/Admin/Payments/Settings.cshtml");
}