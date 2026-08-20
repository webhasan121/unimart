using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/orders")]
public class OrdersController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Orders/Index.cshtml");

    [HttpGet("create")]
    public IActionResult Create() => View("~/Views/Admin/Orders/Create.cshtml");

    [HttpGet("edit/{id?}")]
    public IActionResult Edit(int? id = null) => View("~/Views/Admin/Orders/Edit.cshtml");

    [HttpGet("details/{id?}")]
    public IActionResult Details(int? id = null) => View("~/Views/Admin/Orders/Details.cshtml");
}