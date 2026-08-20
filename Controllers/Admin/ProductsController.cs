using Microsoft.AspNetCore.Mvc;
using Unimart.Services.Admin;
using Unimart.Services.Admin.Products;
using Unimart.ViewModels.Admin.Products;

namespace Unimart.Controllers.Admin;

[Route("admin/products")]
public class ProductsController : Controller
{
    private readonly IAdminProductService _productService;

    public ProductsController(IAdminProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View("~/Views/Admin/Products/Index.cshtml", await _productService.GetIndexAsync());
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        return View("~/Views/Admin/Products/Create.cshtml", await _productService.BuildFormModelAsync());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Products/Create.cshtml", await _productService.BuildFormModelAsync(model));
        }

        var result = await _productService.CreateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return View("~/Views/Admin/Products/Create.cshtml", await _productService.BuildFormModelAsync(model));
        }

        TempData["SuccessMessage"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _productService.GetEditModelAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View("~/Views/Admin/Products/Create.cshtml", model);
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Products/Create.cshtml", await _productService.BuildFormModelAsync(model));
        }

        var result = await _productService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return View("~/Views/Admin/Products/Create.cshtml", await _productService.BuildFormModelAsync(model));
        }

        TempData["SuccessMessage"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("edit/{id:int?}")]
    public IActionResult LegacyEdit(int? id = null)
    {
        return id.HasValue ? RedirectToAction(nameof(Edit), new { id = id.Value }) : RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteAsync(id);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
            ? "Product deleted successfully."
            : result.Errors.FirstOrDefault()?.Message ?? "Product could not be deleted.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("bulk-delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkDelete([FromForm] int[] selectedIds)
    {
        var result = await _productService.DeleteManyAsync(selectedIds);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
            ? $"{selectedIds.Distinct().Count()} product(s) deleted successfully."
            : result.Errors.FirstOrDefault()?.Message ?? "Products could not be deleted.";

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


