using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Unimart.Data;
using Unimart.Models;
using Unimart.Services.Admin.Uploads;
using Unimart.ViewModels.Admin.Brands;

namespace Unimart.Services.Admin.Brands;

public partial class AdminBrandService : IAdminBrandService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IAdminFileUploadService _uploadService;
    public AdminBrandService(ApplicationDbContext dbContext, IAdminFileUploadService uploadService)
    { _dbContext = dbContext; _uploadService = uploadService; }

    public async Task<BrandIndexViewModel> GetIndexAsync()
    {
        var brands = await _dbContext.Brands.AsNoTracking().OrderBy(brand => brand.SortOrder).ThenBy(brand => brand.Name)
            .Select(brand => new BrandListItemViewModel
            { Id = brand.Id, Name = brand.Name, Slug = brand.Slug, LogoUrl = brand.LogoUrl, Status = brand.Status, Visibility = brand.Visibility, ProductCount = brand.Products.Count })
            .ToListAsync();
        return new BrandIndexViewModel { Brands = brands };
    }

    public async Task<BrandFormViewModel> BuildFormModelAsync(BrandFormViewModel? model = null)
    {
        model ??= new BrandFormViewModel();
        model.Statuses = ["published", "draft", "archived"];
        model.Visibilities = ["featured", "standard", "hidden"];
        model.Categories = await _dbContext.Categories.AsNoTracking()
            .OrderBy(category => category.Name)
            .Select(category => new BrandCategoryOptionViewModel { Id = category.Id, Name = category.Name })
            .ToListAsync();
        model.RuleFields = ["Product title", "Product tag", "Product SKU"];
        model.RuleOperators = ["contains", "is equal to", "starts with", "ends with"];
        model.Status = Normalize(model.Status, model.Statuses, "published");
        model.Visibility = Normalize(model.Visibility, model.Visibilities, "standard");
        model.AssignmentMethod = Normalize(model.AssignmentMethod, ["manual", "automatic"], "manual");
        model.RuleField = Normalize(model.RuleField, model.RuleFields, "Product title");
        model.RuleOperator = Normalize(model.RuleOperator, model.RuleOperators, "contains");
        return model;
    }

    public async Task<BrandFormViewModel?> GetEditModelAsync(int id)
    {
        var brand = await _dbContext.Brands.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (brand is null) return null;
        var productCount = await _dbContext.Products.AsNoTracking().CountAsync(product => product.BrandId == brand.Id);
        return await BuildFormModelAsync(new BrandFormViewModel
        {
            Id = brand.Id,
            Name = brand.Name,
            Slug = brand.Slug,
            LogoUrl = brand.LogoUrl,
            ProductCount = productCount,
            Status = brand.Status,
            Visibility = brand.Visibility,
            Website = brand.Website,
            SupportEmail = brand.SupportEmail,
            Description = brand.Description,
            VendorCode = brand.VendorCode,
            Country = brand.Country,
            PrimaryCategoryId = brand.PrimaryCategoryId,
            SortOrder = brand.SortOrder,
            MetaTitle = brand.MetaTitle,
            MetaDescription = brand.MetaDescription,
            MetaKeywords = brand.MetaKeywords,
            AssignmentMethod = brand.AssignmentMethod,
            RuleField = brand.RuleField,
            RuleOperator = brand.RuleOperator,
            RuleValue = brand.RuleValue
        });
    }

    public async Task<AdminServiceResult> CreateAsync(BrandFormViewModel model)
    {
        var result = await ValidateAsync(model); if (!result.Succeeded) return result;
        result = await UploadLogoAsync(model); if (!result.Succeeded) return result;
        var brand = new Brand(); ApplyForm(brand, model); _dbContext.Brands.Add(brand);
        await _dbContext.SaveChangesAsync(); return result;
    }

    public async Task<AdminServiceResult> UpdateAsync(BrandFormViewModel model)
    {
        var result = new AdminServiceResult();
        var brand = model.Id.HasValue ? await _dbContext.Brands.FirstOrDefaultAsync(item => item.Id == model.Id.Value) : null;
        if (brand is null) { result.AddError("Brand was not found."); return result; }
        result = await ValidateAsync(model); if (!result.Succeeded) return result;
        model.LogoUrl ??= brand.LogoUrl;
        result = await UploadLogoAsync(model); if (!result.Succeeded) return result;
        ApplyForm(brand, model); brand.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(); return result;
    }

    public Task<AdminServiceResult> DeleteAsync(int id) => DeleteManyAsync([id]);

    public async Task<AdminServiceResult> DeleteManyAsync(IEnumerable<int> ids)
    {
        var result = new AdminServiceResult(); var selectedIds = ids.Distinct().ToArray();
        if (selectedIds.Length == 0) { result.AddError("Select at least one brand to delete."); return result; }
        var brands = await _dbContext.Brands.Where(brand => selectedIds.Contains(brand.Id)).ToListAsync();
        if (brands.Count == 0) { result.AddError("Selected brands were not found."); return result; }
        var usedIds = await _dbContext.Products.AsNoTracking().Where(product => product.BrandId.HasValue && selectedIds.Contains(product.BrandId.Value)).Select(product => product.BrandId!.Value).Distinct().ToListAsync();
        if (usedIds.Count > 0) { var used = brands.Where(brand => usedIds.Contains(brand.Id)).Select(brand => brand.Name); result.AddError($"Cannot delete {string.Join(", ", used)} because products are assigned to this brand. Move or delete those products first."); return result; }
        _dbContext.Brands.RemoveRange(brands); await _dbContext.SaveChangesAsync(); return result;
    }

    private async Task<AdminServiceResult> ValidateAsync(BrandFormViewModel model)
    {
        var result = new AdminServiceResult(); model.Name = model.Name.Trim();
        if (await _dbContext.Brands.AnyAsync(brand => brand.Name == model.Name && (!model.Id.HasValue || brand.Id != model.Id.Value)))
            result.AddError("This brand name already exists.", nameof(model.Name));
        if (model.PrimaryCategoryId.HasValue
            && !await _dbContext.Categories.AnyAsync(category => category.Id == model.PrimaryCategoryId.Value))
            result.AddError("Select a valid primary category.", nameof(model.PrimaryCategoryId));
        return result;
    }

    private async Task<AdminServiceResult> UploadLogoAsync(BrandFormViewModel model)
    {
        var upload = await _uploadService.UploadAsync(new AdminFileUploadRequest { File = model.LogoFile, Folder = "brands", ErrorKey = nameof(model.LogoFile) });
        var result = new AdminServiceResult(); foreach (var error in upload.Errors) result.AddError(error.Message, error.Key);
        if (result.Succeeded && !string.IsNullOrWhiteSpace(upload.Url)) model.LogoUrl = upload.Url;
        return result;
    }

    private static void ApplyForm(Brand brand, BrandFormViewModel model)
    {
        brand.Name = model.Name.Trim(); brand.Slug = CreateSlug(model.Slug, model.Name); brand.LogoUrl = model.LogoUrl;
        brand.Status = Normalize(model.Status, ["published", "draft", "archived"], "published");
        brand.Visibility = Normalize(model.Visibility, ["featured", "standard", "hidden"], "standard");
        brand.Website = model.Website?.Trim(); brand.SupportEmail = model.SupportEmail?.Trim(); brand.Description = model.Description?.Trim();
        brand.VendorCode = model.VendorCode?.Trim(); brand.Country = model.Country?.Trim(); brand.PrimaryCategoryId = model.PrimaryCategoryId; brand.SortOrder = model.SortOrder;
        brand.MetaTitle = model.MetaTitle?.Trim(); brand.MetaDescription = model.MetaDescription?.Trim(); brand.MetaKeywords = model.MetaKeywords?.Trim();
        brand.AssignmentMethod = Normalize(model.AssignmentMethod, ["manual", "automatic"], "manual"); brand.RuleField = model.RuleField; brand.RuleOperator = model.RuleOperator; brand.RuleValue = model.RuleValue?.Trim();
    }

    private static string Normalize(string? value, IReadOnlyList<string> options, string fallback) => options.FirstOrDefault(option => string.Equals(option, value, StringComparison.OrdinalIgnoreCase)) ?? fallback;
    private static string CreateSlug(string? slug, string name)
    {
        var value = string.IsNullOrWhiteSpace(slug) ? name : slug;
        return SlugCharacters().Replace(value.Trim().ToLowerInvariant(), "-").Trim('-');
    }
    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex SlugCharacters();
}
