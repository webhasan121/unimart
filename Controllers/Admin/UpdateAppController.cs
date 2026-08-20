using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/update-app")]
public class UpdateAppController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/UpdateApp/Index.cshtml");
}