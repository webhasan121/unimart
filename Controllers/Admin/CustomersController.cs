using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/customers")]
public class CustomersController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Customers/Index.cshtml");
}