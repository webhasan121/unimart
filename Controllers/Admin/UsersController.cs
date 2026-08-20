using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Unimart.Security;
using Unimart.Services.Admin;
using Unimart.Services.Admin.Users;
using Unimart.ViewModels.Admin.Users;

namespace Unimart.Controllers.Admin;

[Route("admin/users")]
[Authorize(Policy = PermissionConstants.ManageUsers)]
public class UsersController : Controller
{
    private readonly IAdminUserService _userService;

    public UsersController(IAdminUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View("~/Views/Admin/Users/Index.cshtml", await _userService.GetIndexAsync());
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        return View("~/Views/Admin/Users/Create.cshtml", await _userService.BuildCreateModelAsync());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Users/Create.cshtml", await _userService.BuildCreateModelAsync(model));
        }

        var result = await _userService.CreateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return View("~/Views/Admin/Users/Create.cshtml", await _userService.BuildCreateModelAsync(model));
        }

        TempData["SuccessMessage"] = "User created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id}/edit")]
    public async Task<IActionResult> Edit(string id)
    {
        var model = await _userService.GetEditModelAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View("~/Views/Admin/Users/Create.cshtml", model);
    }

    [HttpPost("{id}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UserCreateViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Users/Create.cshtml", await _userService.BuildCreateModelAsync(model));
        }

        var result = await _userService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return View("~/Views/Admin/Users/Create.cshtml", await _userService.BuildCreateModelAsync(model));
        }

        TempData["SuccessMessage"] = "User updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id) => await DeleteUsersAsync([id]);

    [HttpPost("bulk-delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkDelete([FromForm] string[] selectedIds) => await DeleteUsersAsync(selectedIds);

    private async Task<IActionResult> DeleteUsersAsync(IEnumerable<string> ids)
    {
        var selectedIds = ids.Distinct().ToArray();
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrWhiteSpace(currentUserId) && selectedIds.Contains(currentUserId))
        {
            TempData["ErrorMessage"] = "You cannot delete your currently signed-in account.";
            return RedirectToAction(nameof(Index));
        }
        var result = await _userService.DeleteManyAsync(selectedIds);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
            ? $"{selectedIds.Length} user(s) deleted successfully."
            : result.Errors.FirstOrDefault()?.Message ?? "Users could not be deleted.";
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
