using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/settings")]
public class SettingsController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Settings/Index.cshtml");
}