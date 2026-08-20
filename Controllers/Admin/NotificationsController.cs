using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/notifications")]
public class NotificationsController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Notifications/Index.cshtml");
}