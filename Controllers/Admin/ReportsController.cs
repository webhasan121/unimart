using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/reports")]
public class ReportsController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Reports/Index.cshtml");
}