using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/support")]
public class SupportController : Controller
{
    [HttpGet("tickets")]
    public IActionResult Tickets() => View("~/Views/Admin/Support/Tickets.cshtml");
}