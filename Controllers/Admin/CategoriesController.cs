using Microsoft.AspNetCore.Mvc;
using Unimart.Services.Admin;
using Unimart.Services.Admin.Categories;
using Unimart.ViewModels.Admin.Categories;

namespace Unimart.Controllers.Admin;

[Route("admin/categories")]
public class CategoriesController : Controller
{
    private readonly IAdminCategoryService _categoryService;

    public CategoriesController(IAdminCategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index() =>
        View("~/Views/Admin/Categories/Index.cshtml", await _categoryService.GetIndexAsync());

    [HttpGet("create")]
    public IActionResult Create() =>
        View("~/Views/Admin/Categories/Create.cshtml", _categoryService.BuildFormModel());

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return CreateView(model);
        var result = await _categoryService.CreateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return CreateView(model);
        }

        TempData["SuccessMessage"] = "Category created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _categoryService.GetEditModelAsync(id);
        return model is null ? NotFound() : View("~/Views/Admin/Categories/Edit.cshtml", model);
    }

    [HttpPost("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return EditView(model);
        var result = await _categoryService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return EditView(model);
        }

        TempData["SuccessMessage"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
            ? "Category deleted successfully."
            : result.Errors.FirstOrDefault()?.Message ?? "Category could not be deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("bulk-delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkDelete([FromForm] int[] selectedIds)
    {
        var result = await _categoryService.DeleteManyAsync(selectedIds);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
            ? $"{selectedIds.Distinct().Count()} category(s) deleted successfully."
            : result.Errors.FirstOrDefault()?.Message ?? "Categories could not be deleted.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult CreateView(CategoryFormViewModel model) =>
        View("~/Views/Admin/Categories/Create.cshtml", _categoryService.BuildFormModel(model));

    private IActionResult EditView(CategoryFormViewModel model) =>
        View("~/Views/Admin/Categories/Edit.cshtml", _categoryService.BuildFormModel(model));

    private void AddServiceErrors(AdminServiceResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(error.Key ?? string.Empty, error.Message);
    }
}
