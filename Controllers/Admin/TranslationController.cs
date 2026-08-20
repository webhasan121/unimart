using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/translation")]
public class TranslationController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Translation/Index.cshtml");
}