using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/history")]
public class HistoryController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/History/Index.cshtml");
}