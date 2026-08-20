using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/media")]
public class MediaController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Media/Index.cshtml");
}