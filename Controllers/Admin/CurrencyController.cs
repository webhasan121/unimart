using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/currency")]
public class CurrencyController : Controller
{
    [HttpGet("rates")]
    public IActionResult Rates() => View("~/Views/Admin/Currency/Rates.cshtml");
}