using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Frontend;

public class HomeController : Controller
{
    [HttpGet("")]
    [HttpGet("home-electronics")]
    public IActionResult Index() => View("~/Views/Frontend/Home/Index.cshtml");
}