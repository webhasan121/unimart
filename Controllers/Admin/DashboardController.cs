using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin")]
public class DashboardController : Controller
{

    [HttpGet("dashboard")]
    public IActionResult Index() => View("~/Views/Admin/Dashboard/Index.cshtml");
}