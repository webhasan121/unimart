using Microsoft.AspNetCore.Mvc;

namespace Unimart.Controllers.Admin;

[Route("admin/coupons")]
public class CouponsController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Coupons/Index.cshtml");

    [HttpGet("create")]
    public IActionResult Create() => View("~/Views/Admin/Coupons/Create.cshtml");

    [HttpGet("edit/{id?}")]
    public IActionResult Edit(int? id = null) => View("~/Views/Admin/Coupons/Edit.cshtml");
}