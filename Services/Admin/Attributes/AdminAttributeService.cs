using Microsoft.EntityFrameworkCore;
using Unimart.Data;
using Unimart.Models;
using Unimart.ViewModels.Admin.Attributes;

namespace Unimart.Services.Admin.Attributes;

public class AdminAttributeService : IAdminAttributeService
{
    private readonly ApplicationDbContext _dbContext;
    public AdminAttributeService(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<AttributeIndexViewModel> GetIndexAsync()
    {
        var items = await _dbContext.ProductAttributes.AsNoTracking().OrderBy(item => item.Name)
            .Select(item => new AttributeListItemViewModel
            {
                Id = item.Id, Name = item.Name, DisplayType = item.DisplayType, Status = item.Status,
                Values = item.Values.OrderBy(value => value.SortOrder).Select(value => value.Name).ToList(), ProductCount = 0
            }).ToListAsync();
        return new AttributeIndexViewModel { Attributes = items };
    }

    public AttributeFormViewModel BuildFormModel(AttributeFormViewModel? model = null)
    {
        model ??= new AttributeFormViewModel();
        model.DisplayTypes = ["Dropdown", "Color swatch", "Button group", "Text field"];
        model.Statuses = ["Active", "Draft"];
        model.DisplayType = Normalize(model.DisplayType, model.DisplayTypes, "Dropdown");
        model.Status = Normalize(model.Status, model.Statuses, "Active");
        if (model.Values.Count == 0) model.Values.Add(new AttributeValueFormViewModel());
        return model;
    }

    public async Task<AttributeFormViewModel?> GetEditModelAsync(int id)
    {
        var item = await _dbContext.ProductAttributes.AsNoTracking().Include(attribute => attribute.Values)
            .FirstOrDefaultAsync(attribute => attribute.Id == id);
        if (item is null) return null;
        return BuildFormModel(new AttributeFormViewModel
        {
            Id = item.Id, Name = item.Name, DisplayType = item.DisplayType, Description = item.Description,
            Status = item.Status, ShowInStorefrontFilters = item.ShowInStorefrontFilters,
            Values = item.Values.OrderBy(value => value.SortOrder)
                .Select(value => new AttributeValueFormViewModel { Name = value.Name, SortOrder = value.SortOrder }).ToList()
        });
    }

    public async Task<AdminServiceResult> CreateAsync(AttributeFormViewModel model)
    {
        var result = await ValidateAsync(model); if (!result.Succeeded) return result;
        var item = new ProductAttribute(); Apply(item, model); _dbContext.ProductAttributes.Add(item);
        await _dbContext.SaveChangesAsync(); return result;
    }

    public async Task<AdminServiceResult> UpdateAsync(AttributeFormViewModel model)
    {
        var result = await ValidateAsync(model); if (!result.Succeeded) return result;
        var item = model.Id.HasValue ? await _dbContext.ProductAttributes.Include(attribute => attribute.Values).FirstOrDefaultAsync(attribute => attribute.Id == model.Id) : null;
        if (item is null) { result.AddError("Attribute was not found."); return result; }
        if (await _dbContext.ProductAttributeSelections.AsNoTracking().AnyAsync(selection => selection.ProductAttributeId == item.Id)
            || await _dbContext.ProductVariantValues.AsNoTracking().AnyAsync(value => value.ProductAttributeValue.ProductAttributeId == item.Id))
        {
            result.AddError("This attribute is used by products. Remove the product variations before changing its values.", nameof(model.Values));
            return result;
        }
        Apply(item, model); item.UpdatedAtUtc = DateTime.UtcNow; await _dbContext.SaveChangesAsync(); return result;
    }

    public async Task<AdminServiceResult> DeleteManyAsync(IEnumerable<int> ids)
    {
        var result = new AdminServiceResult(); var selectedIds = ids.Distinct().ToArray();
        if (selectedIds.Length == 0) { result.AddError("Select at least one attribute to delete."); return result; }
        var items = await _dbContext.ProductAttributes.Where(item => selectedIds.Contains(item.Id)).ToListAsync();
        if (items.Count == 0) { result.AddError("Selected attributes were not found."); return result; }
        var used = await _dbContext.ProductAttributeSelections.AsNoTracking().AnyAsync(selection => selectedIds.Contains(selection.ProductAttributeId))
            || await _dbContext.ProductVariantValues.AsNoTracking().AnyAsync(value => selectedIds.Contains(value.ProductAttributeValue.ProductAttributeId));
        if (used) { result.AddError("Cannot delete selected attributes because products are using them. Remove those product variations first."); return result; }
        _dbContext.ProductAttributes.RemoveRange(items); await _dbContext.SaveChangesAsync(); return result;
    }

    private async Task<AdminServiceResult> ValidateAsync(AttributeFormViewModel model)
    {
        var result = new AdminServiceResult(); model.Name = model.Name.Trim();
        if (await _dbContext.ProductAttributes.AnyAsync(item => item.Name == model.Name && (!model.Id.HasValue || item.Id != model.Id)))
            result.AddError("This attribute name already exists.", nameof(model.Name));
        if (!model.Values.Any(value => !string.IsNullOrWhiteSpace(value.Name))) result.AddError("Add at least one attribute value.", nameof(model.Values));
        return result;
    }

    private static void Apply(ProductAttribute item, AttributeFormViewModel model)
    {
        item.Name = model.Name.Trim(); item.DisplayType = Normalize(model.DisplayType, ["Dropdown", "Color swatch", "Button group", "Text field"], "Dropdown");
        item.Description = model.Description?.Trim(); item.Status = Normalize(model.Status, ["Active", "Draft"], "Active"); item.ShowInStorefrontFilters = model.ShowInStorefrontFilters;
        item.Values.Clear(); foreach (var value in model.Values.Where(value => !string.IsNullOrWhiteSpace(value.Name))) item.Values.Add(new ProductAttributeValue { Name = value.Name!.Trim(), SortOrder = value.SortOrder });
    }

    private static string Normalize(string? value, IReadOnlyList<string> options, string fallback) => options.FirstOrDefault(option => string.Equals(option, value, StringComparison.OrdinalIgnoreCase)) ?? fallback;
}
