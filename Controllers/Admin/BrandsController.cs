using Microsoft.AspNetCore.Mvc;
using Unimart.Services.Admin;
using Unimart.Services.Admin.Brands;
using Unimart.ViewModels.Admin.Brands;

namespace Unimart.Controllers.Admin;

[Route("admin/brands")]
public class BrandsController : Controller
{
    private readonly IAdminBrandService _brandService;
    public BrandsController(IAdminBrandService brandService) => _brandService = brandService;

    [HttpGet("")]
    public async Task<IActionResult> Index() => View("~/Views/Admin/Brands/Index.cshtml", await _brandService.GetIndexAsync());
    [HttpGet("create")]
    public async Task<IActionResult> Create() => View("~/Views/Admin/Brands/Create.cshtml", await _brandService.BuildFormModelAsync());
    [HttpPost("create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BrandFormViewModel model)
    {
        if (!ModelState.IsValid) return await CreateViewAsync(model);
        var result = await _brandService.CreateAsync(model);
        if (!result.Succeeded) { AddErrors(result); return await CreateViewAsync(model); }
        TempData["SuccessMessage"] = "Brand created successfully."; return RedirectToAction(nameof(Index));
    }
    [HttpGet("edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _brandService.GetEditModelAsync(id);
        return model is null ? NotFound() : View("~/Views/Admin/Brands/Edit.cshtml", model);
    }
    [HttpPost("edit/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BrandFormViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return await EditViewAsync(model);
        var result = await _brandService.UpdateAsync(model);
        if (!result.Succeeded) { AddErrors(result); return await EditViewAsync(model); }
        TempData["SuccessMessage"] = "Brand updated successfully."; return RedirectToAction(nameof(Index));
    }
    [HttpPost("{id:int}/delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _brandService.DeleteAsync(id);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded ? "Brand deleted successfully." : result.Errors.FirstOrDefault()?.Message ?? "Brand could not be deleted.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost("bulk-delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkDelete([FromForm] int[] selectedIds)
    {
        var result = await _brandService.DeleteManyAsync(selectedIds);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded ? "Selected brands deleted successfully." : result.Errors.FirstOrDefault()?.Message ?? "Brands could not be deleted.";
        return RedirectToAction(nameof(Index));
    }
    private async Task<IActionResult> CreateViewAsync(BrandFormViewModel model) => View("~/Views/Admin/Brands/Create.cshtml", await _brandService.BuildFormModelAsync(model));
    private async Task<IActionResult> EditViewAsync(BrandFormViewModel model) => View("~/Views/Admin/Brands/Edit.cshtml", await _brandService.BuildFormModelAsync(model));
    private void AddErrors(AdminServiceResult result) { foreach (var error in result.Errors) ModelState.AddModelError(error.Key ?? string.Empty, error.Message); }
}
