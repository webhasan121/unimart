using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Unimart.Security;
using Unimart.Services.Admin;
using Unimart.Services.Admin.Roles;
using Unimart.ViewModels.Admin.Roles;

namespace Unimart.Controllers.Admin;

[Route("admin/roles")]
[Authorize(Policy = PermissionConstants.ManageUsers)]
public class RolesController : Controller
{
    private readonly IAdminRoleService _roleService;

    public RolesController(IAdminRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View("~/Views/Admin/Roles/Index.cshtml", await _roleService.GetIndexAsync());
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View("~/Views/Admin/Roles/Create.cshtml", _roleService.BuildCreateModel());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoleFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Roles/Create.cshtml", _roleService.BuildCreateModel(model));
        }

        var result = await _roleService.CreateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return View("~/Views/Admin/Roles/Create.cshtml", _roleService.BuildCreateModel(model));
        }

        TempData["SuccessMessage"] = "Role created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id}/edit")]
    public async Task<IActionResult> Edit(string id)
    {
        var model = await _roleService.GetEditModelAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View("~/Views/Admin/Roles/Create.cshtml", model);
    }

    [HttpPost("{id}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, RoleFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Roles/Create.cshtml", _roleService.BuildCreateModel(model));
        }

        var result = await _roleService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return View("~/Views/Admin/Roles/Create.cshtml", _roleService.BuildCreateModel(model));
        }

        TempData["SuccessMessage"] = "Role updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    private void AddServiceErrors(AdminServiceResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Key ?? string.Empty, error.Message);
        }
    }
}
