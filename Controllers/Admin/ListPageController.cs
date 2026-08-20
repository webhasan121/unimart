using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/list-page")]
public class ListPageController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/ListPage/Index.cshtml");
}