using Microsoft.AspNetCore.Mvc;
using Unimart.Services.Admin;
using Unimart.Services.Admin.Attributes;
using Unimart.ViewModels.Admin.Attributes;

namespace Unimart.Controllers.Admin;

[Route("admin/attributes")]
public class AttributesController : Controller
{
    private readonly IAdminAttributeService _service;
    public AttributesController(IAdminAttributeService service) => _service = service;

    [HttpGet("")]
    public async Task<IActionResult> Index() => View("~/Views/Admin/Attributes/Index.cshtml", await _service.GetIndexAsync());
    [HttpGet("create")]
    public IActionResult Create() => View("~/Views/Admin/Attributes/Create.cshtml", _service.BuildFormModel());
    [HttpPost("create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AttributeFormViewModel model)
    {
        if (!ModelState.IsValid) return FormView(model);
        var result = await _service.CreateAsync(model);
        if (!result.Succeeded) { AddErrors(result); return FormView(model); }
        TempData["SuccessMessage"] = "Attribute created successfully."; return RedirectToAction(nameof(Index));
    }
    [HttpGet("edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetEditModelAsync(id);
        return model is null ? NotFound() : View("~/Views/Admin/Attributes/Create.cshtml", model);
    }
    [HttpPost("edit/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AttributeFormViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return FormView(model);
        var result = await _service.UpdateAsync(model);
        if (!result.Succeeded) { AddErrors(result); return FormView(model); }
        TempData["SuccessMessage"] = "Attribute updated successfully."; return RedirectToAction(nameof(Index));
    }
    [HttpPost("{id:int}/delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) => await DeleteCore([id]);
    [HttpPost("bulk-delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkDelete([FromForm] int[] selectedIds) => await DeleteCore(selectedIds);
    private IActionResult FormView(AttributeFormViewModel model) => View("~/Views/Admin/Attributes/Create.cshtml", _service.BuildFormModel(model));
    private async Task<IActionResult> DeleteCore(IEnumerable<int> ids)
    {
        var result = await _service.DeleteManyAsync(ids);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded ? "Attribute deleted successfully." : result.Errors.FirstOrDefault()?.Message;
        return RedirectToAction(nameof(Index));
    }
    private void AddErrors(AdminServiceResult result) { foreach (var error in result.Errors) ModelState.AddModelError(error.Key ?? string.Empty, error.Message); }
}
