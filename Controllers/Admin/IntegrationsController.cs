using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/integrations")]
public class IntegrationsController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Integrations/Index.cshtml");
}