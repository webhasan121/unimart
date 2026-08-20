using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Unimart.Data;
using Unimart.Models;
using Unimart.Services.Admin.Uploads;
using Unimart.ViewModels.Admin.Categories;

namespace Unimart.Services.Admin.Categories;

public partial class AdminCategoryService : IAdminCategoryService
{
    private static readonly string[] Statuses = ["published", "draft", "archived"];
    private static readonly string[] Templates = ["Default template", "Featured template", "Compact template"];
    private static readonly string[] RuleFields = ["Product title", "Product tag", "Product price", "Product SKU"];
    private static readonly string[] RuleOperators = ["is equal to", "contains", "starts with", "ends with"];
    private readonly ApplicationDbContext _dbContext;
    private readonly IAdminFileUploadService _uploadService;

    public AdminCategoryService(ApplicationDbContext dbContext, IAdminFileUploadService uploadService)
    {
        _dbContext = dbContext;
        _uploadService = uploadService;
    }

    public async Task<CategoryIndexViewModel> GetIndexAsync()
    {
        var categories = await _dbContext.Categories.AsNoTracking().OrderByDescending(c => c.CreatedAtUtc)
            .Select(c => new CategoryListItemViewModel
            {
                Id = c.Id, Name = c.Name, Slug = c.Slug, Status = c.Status,
                ThumbnailUrl = c.ThumbnailUrl, ProductCount = c.Products.Count
            }).ToListAsync();
        return new CategoryIndexViewModel { Categories = categories };
    }

    public CategoryFormViewModel BuildFormModel(CategoryFormViewModel? model = null)
    {
        model ??= new CategoryFormViewModel();
        model.Status = Normalize(model.Status, Statuses, "published");
        model.Template = Normalize(model.Template, Templates, "Default template");
        model.AssignmentMethod = Normalize(model.AssignmentMethod, ["manual", "automatic"], "manual");
        model.RuleField = Normalize(model.RuleField, RuleFields, "Product title");
        model.RuleOperator = Normalize(model.RuleOperator, RuleOperators, "is equal to");
        model.Statuses = Statuses; model.Templates = Templates;
        model.RuleFields = RuleFields; model.RuleOperators = RuleOperators;
        return model;
    }

    public async Task<CategoryFormViewModel?> GetEditModelAsync(int id)
    {
        var c = await _dbContext.Categories.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (c is null) return null;

        var productCount = await _dbContext.Products.AsNoTracking().CountAsync(product => product.CategoryId == c.Id);
        return BuildFormModel(new CategoryFormViewModel
        {
            Id = c.Id, Name = c.Name, Description = c.Description, ThumbnailUrl = c.ThumbnailUrl,
            ProductCount = productCount,
            Status = c.Status, Template = c.Template, MetaTitle = c.MetaTitle,
            MetaDescription = c.MetaDescription, MetaKeywords = c.MetaKeywords,
            AssignmentMethod = c.AssignmentMethod, RuleField = c.RuleField,
            RuleOperator = c.RuleOperator, RuleValue = c.RuleValue
        });
    }

    public async Task<AdminServiceResult> CreateAsync(CategoryFormViewModel model)
    {
        var result = await ValidateAsync(model); if (!result.Succeeded) return result;
        result = await UploadThumbnailAsync(model); if (!result.Succeeded) return result;
        var category = new Category(); ApplyForm(category, model);
        _dbContext.Categories.Add(category); await _dbContext.SaveChangesAsync();
        return result;
    }

    public async Task<AdminServiceResult> UpdateAsync(CategoryFormViewModel model)
    {
        var result = new AdminServiceResult();
        var category = model.Id.HasValue
            ? await _dbContext.Categories.FirstOrDefaultAsync(item => item.Id == model.Id.Value) : null;
        if (category is null) { result.AddError("Category was not found."); return result; }
        result = await ValidateAsync(model); if (!result.Succeeded) return result;
        model.ThumbnailUrl ??= category.ThumbnailUrl;
        result = await UploadThumbnailAsync(model); if (!result.Succeeded) return result;
        ApplyForm(category, model); category.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(); return result;
    }

    public Task<AdminServiceResult> DeleteAsync(int id) => DeleteManyAsync([id]);

    public async Task<AdminServiceResult> DeleteManyAsync(IEnumerable<int> ids)
    {
        var result = new AdminServiceResult(); var selectedIds = ids.Distinct().ToArray();
        if (selectedIds.Length == 0) { result.AddError("Select at least one category to delete."); return result; }
        var categories = await _dbContext.Categories.Where(c => selectedIds.Contains(c.Id)).ToListAsync();
        if (categories.Count == 0) { result.AddError("Selected categories were not found."); return result; }

        var categoryIds = categories.Select(category => category.Id).ToArray();
        var categoriesInUse = await _dbContext.Products
            .AsNoTracking()
            .Where(product => categoryIds.Contains(product.CategoryId))
            .Select(product => product.Category.Name)
            .Distinct()
            .ToListAsync();

        var categoriesUsedByBrands = await _dbContext.Brands
            .AsNoTracking()
            .Where(brand => categoryIds.Contains(brand.PrimaryCategoryId ?? 0))
            .Select(brand => brand.PrimaryCategory!.Name)
            .Distinct()
            .ToListAsync();

        categoriesInUse.AddRange(categoriesUsedByBrands.Where(name => !categoriesInUse.Contains(name)));

        if (categoriesInUse.Count > 0)
        {
            var names = string.Join(", ", categoriesInUse.OrderBy(name => name));
            result.AddError(
                $"Cannot delete {names} because products are assigned to this category. Move or delete those products first.");
            return result;
        }

        _dbContext.Categories.RemoveRange(categories); await _dbContext.SaveChangesAsync(); return result;
    }

    private async Task<AdminServiceResult> ValidateAsync(CategoryFormViewModel model)
    {
        var result = new AdminServiceResult(); model.Name = model.Name.Trim();
        if (await _dbContext.Categories.AnyAsync(c => c.Name == model.Name && (!model.Id.HasValue || c.Id != model.Id)))
            result.AddError("This category name already exists.", nameof(model.Name));
        return result;
    }

    private async Task<AdminServiceResult> UploadThumbnailAsync(CategoryFormViewModel model)
    {
        var upload = await _uploadService.UploadAsync(new AdminFileUploadRequest
        { File = model.ThumbnailFile, Folder = "categories", ErrorKey = nameof(model.ThumbnailFile) });
        var result = new AdminServiceResult();
        foreach (var error in upload.Errors) result.AddError(error.Message, error.Key);
        if (result.Succeeded && !string.IsNullOrWhiteSpace(upload.Url)) model.ThumbnailUrl = upload.Url;
        return result;
    }

    private static void ApplyForm(Category c, CategoryFormViewModel m)
    {
        c.Name = m.Name.Trim(); c.Slug = CreateSlug(m.Name); c.Description = m.Description?.Trim();
        c.ThumbnailUrl = m.ThumbnailUrl; c.Status = Normalize(m.Status, Statuses, "published");
        c.Template = Normalize(m.Template, Templates, "Default template"); c.MetaTitle = m.MetaTitle?.Trim();
        c.MetaDescription = m.MetaDescription?.Trim(); c.MetaKeywords = m.MetaKeywords?.Trim();
        c.AssignmentMethod = Normalize(m.AssignmentMethod, ["manual", "automatic"], "manual");
        c.RuleField = m.RuleField; c.RuleOperator = m.RuleOperator; c.RuleValue = m.RuleValue?.Trim();
    }

    private static string Normalize(string? value, IReadOnlyList<string> options, string fallback) =>
        options.FirstOrDefault(option => string.Equals(option, value, StringComparison.OrdinalIgnoreCase)) ?? fallback;
    private static string CreateSlug(string value)
    {
        var slug = SlugCharacters().Replace(value.Trim().ToLowerInvariant(), "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? $"category-{Guid.NewGuid():N}" : slug;
    }
    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex SlugCharacters();
}
