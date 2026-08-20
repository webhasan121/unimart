using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Frontend;

public class CompareController : Controller
{
    [HttpGet("compare")]
    public IActionResult Index() => View("~/Views/Frontend/Compare/Index.cshtml");
}
