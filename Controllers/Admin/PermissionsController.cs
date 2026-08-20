using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/permissions")]
public class PermissionsController : Controller
{
    [HttpGet("settings")]
    public IActionResult Settings() => View("~/Views/Admin/Permissions/Settings.cshtml");
}