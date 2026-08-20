using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/tax")]
public class TaxController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Tax/Index.cshtml");
}