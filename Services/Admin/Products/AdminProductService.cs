using Microsoft.EntityFrameworkCore;
using Unimart.Data;
using Unimart.Models;
using Unimart.Services.Admin.Uploads;
using Unimart.ViewModels.Admin.Products;

namespace Unimart.Services.Admin.Products;

public class AdminProductService : IAdminProductService
{
    private static readonly string[] DefaultStatuses =
    [
        "Published",
        "Draft",
        "Archived"
    ];

    private static readonly string[] DefaultDiscountTypes =
    [
        "No Discount",
        "Percentage %",
        "Fixed Price"
    ];

    private static readonly string[] DefaultTaxClasses =
    [
        "Standard Rate",
        "Reduced Rate",
        "Zero Rate",
        "Exempt"
    ];

    private static readonly string[] DefaultTemplates =
    [
        "Default template",
        "Electronics product",
        "Fashion product",
        "Grocery product",
        "Bundle product"
    ];


    private readonly ApplicationDbContext _dbContext;
    private readonly IAdminFileUploadService _uploadService;

    public AdminProductService(ApplicationDbContext dbContext, IAdminFileUploadService uploadService)
    {
        _dbContext = dbContext;
        _uploadService = uploadService;
    }

    public async Task<ProductIndexViewModel> GetIndexAsync()
    {
        var products = await _dbContext.Products
            .AsNoTracking()
            .OrderByDescending(product => product.CreatedAtUtc)
            .Select(product => new ProductListItemViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Sku = product.Sku,
                Category = product.Category.Name,
                Price = product.Price,
                Stock = product.Stock,
                Status = product.Status,
                ThumbnailUrl = product.ThumbnailUrl
            })
            .ToListAsync();

        return new ProductIndexViewModel { Products = products };
    }

    public async Task<ProductFormViewModel> BuildFormModelAsync(ProductFormViewModel? model = null)
    {
        model ??= new ProductFormViewModel();
        model.Status = NormalizeStatus(model.Status);
        model.DiscountType = NormalizeDiscountType(model.DiscountType);
        model.TaxClass = NormalizeOption(model.TaxClass, DefaultTaxClasses, "Standard Rate");
        model.Template = NormalizeOption(model.Template, DefaultTemplates, "Default template");
        model.MinimumOrderQuantity = Math.Max(1, model.MinimumOrderQuantity);
        model.Categories = await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .Select(category => new ProductCategoryOptionViewModel
            {
                Id = category.Id,
                Name = category.Name
            })
            .ToListAsync();
        model.Brands = await _dbContext.Brands.AsNoTracking().Where(brand => brand.Status == "published").OrderBy(brand => brand.Name).Select(brand => new ProductBrandOptionViewModel { Id = brand.Id, Name = brand.Name }).ToListAsync();
        model.Attributes = await _dbContext.ProductAttributes.AsNoTracking().Where(attribute => attribute.Status == "Active").OrderBy(attribute => attribute.Name).Select(attribute => new ProductAttributeOptionViewModel { Id = attribute.Id, Name = attribute.Name, Values = attribute.Values.OrderBy(value => value.SortOrder).Select(value => new ProductAttributeValueOptionViewModel { Id = value.Id, Name = value.Name }).ToList() }).ToListAsync();
        model.Statuses = DefaultStatuses;
        model.DiscountTypes = DefaultDiscountTypes;
        model.TaxClasses = DefaultTaxClasses;
        model.Templates = DefaultTemplates;

        return model;
    }

    public async Task<ProductFormViewModel?> GetEditModelAsync(int id)
    {
        var product = await _dbContext.Products.AsNoTracking()
            .Include(item => item.AttributeSelections)
            .Include(item => item.Variants).ThenInclude(variant => variant.Values)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (product is null)
        {
            return null;
        }

        var quantityOnShelf = product.QuantityOnShelf;
        var quantityInWarehouse = product.QuantityInWarehouse;
        if (quantityOnShelf == 0 && quantityInWarehouse == 0 && product.Stock > 0)
        {
            quantityOnShelf = product.Stock;
        }

        return await BuildFormModelAsync(new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            AttributeSelections = product.AttributeSelections.Select(selection => new ProductAttributeSelectionFormViewModel { ProductAttributeId = selection.ProductAttributeId, ProductAttributeValueId = selection.ProductAttributeValueId }).ToList(),
            Variants = product.Variants.OrderByDescending(variant => variant.IsDefault).ThenBy(variant => variant.Id).Select(variant => new ProductVariantFormViewModel
            {
                Id = variant.Id, Sku = variant.Sku, Price = variant.Price, Stock = variant.Stock,
                IsActive = variant.IsActive, IsDefault = variant.IsDefault,
                AttributeValueIds = variant.Values.Select(value => value.ProductAttributeValueId).ToList()
            }).ToList(),
            ProductBadges = product.ProductBadges,
            AverageRating = product.AverageRating,
            ReviewCount = product.ReviewCount,
            Description = product.Description,
            ShortSummary = product.ShortSummary,
            KeyHighlights = product.KeyHighlights,
            MediaUrls = product.MediaUrls,
            Price = product.Price,
            CompareAtPrice = product.CompareAtPrice,
            DiscountType = product.DiscountType,
            DiscountValue = product.DiscountValue,
            TaxClass = product.TaxClass,
            VatAmount = product.VatAmount,
            ColorSwatches = product.ColorSwatches,
            StyleOptions = product.StyleOptions,
            OfferBanner = product.OfferBanner,
            MinimumOrderQuantity = product.MinimumOrderQuantity,
            ShippingMessage = product.ShippingMessage,
            PaymentMethods = product.PaymentMethods,
            ServiceBadges = product.ServiceBadges,
            Barcode = product.Barcode,
            QuantityOnShelf = quantityOnShelf,
            QuantityInWarehouse = quantityInWarehouse,
            AllowBackorders = product.AllowBackorders,
            IsPhysicalProduct = product.IsPhysicalProduct,
            SpecificationRows = product.SpecificationRows,
            PackageIncludes = product.PackageIncludes,
            BundleProductSkus = product.BundleProductSkus,
            FrequentlyBoughtSkus = product.FrequentlyBoughtSkus,
            SimilarProductSkus = product.SimilarProductSkus,
            ComparisonGroupSkus = product.ComparisonGroupSkus,
            ReviewVideoUrls = product.ReviewVideoUrls,
            Stock = product.Stock,
            Status = product.Status,
            ThumbnailUrl = product.ThumbnailUrl,
            Tags = product.Tags,
            MetaTitle = product.MetaTitle,
            MetaDescription = product.MetaDescription,
            MetaKeywords = product.MetaKeywords,
            Template = product.Template
        });
    }

    public async Task<AdminServiceResult> CreateAsync(ProductFormViewModel model)
    {
        var result = await ValidateForSaveAsync(model);
        if (!result.Succeeded)
        {
            return result;
        }

        var uploadResult = await UploadFilesAsync(model);
        if (!uploadResult.Succeeded)
        {
            return uploadResult;
        }

        var product = new Product();
        ApplyForm(product, model);
        await ReplaceAttributeSelectionsAsync(product, model);
        ReplaceVariants(product, model);

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();

        return AdminServiceResult.Success();
    }

    public async Task<AdminServiceResult> UpdateAsync(ProductFormViewModel model)
    {
        var result = new AdminServiceResult();
        var product = model.Id.HasValue
            ? await _dbContext.Products.Include(item => item.AttributeSelections).Include(item => item.Variants).ThenInclude(variant => variant.Values).FirstOrDefaultAsync(item => item.Id == model.Id.Value)
            : null;

        if (product is null)
        {
            result.AddError("Product was not found.");
            return result;
        }

        result = await ValidateForSaveAsync(model, product.Id);
        if (!result.Succeeded)
        {
            return result;
        }

        var uploadResult = await UploadFilesAsync(model);
        if (!uploadResult.Succeeded)
        {
            return uploadResult;
        }

        ApplyForm(product, model);
        await ReplaceAttributeSelectionsAsync(product, model);
        ReplaceVariants(product, model);
        product.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        return AdminServiceResult.Success();
    }

    public async Task<AdminServiceResult> DeleteAsync(int id)
    {
        var result = new AdminServiceResult();
        var product = await _dbContext.Products.FirstOrDefaultAsync(item => item.Id == id);
        if (product is null)
        {
            result.AddError("Product was not found.");
            return result;
        }

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync();

        return AdminServiceResult.Success();
    }

    public async Task<AdminServiceResult> DeleteManyAsync(IEnumerable<int> ids)
    {
        var result = new AdminServiceResult();
        var productIds = ids.Distinct().ToList();
        if (productIds.Count == 0)
        {
            result.AddError("Select at least one product to delete.");
            return result;
        }

        var products = await _dbContext.Products
            .Where(product => productIds.Contains(product.Id))
            .ToListAsync();

        if (products.Count == 0)
        {
            result.AddError("Selected products were not found.");
            return result;
        }

        _dbContext.Products.RemoveRange(products);
        await _dbContext.SaveChangesAsync();

        return AdminServiceResult.Success();
    }
    private async Task<AdminServiceResult> UploadFilesAsync(ProductFormViewModel model)
    {
        var thumbnailResult = await _uploadService.UploadAsync(new AdminFileUploadRequest
        {
            File = model.ThumbnailFile,
            Folder = "products/thumbnails",
            ErrorKey = nameof(ProductFormViewModel.ThumbnailFile)
        });
        if (!thumbnailResult.Succeeded)
        {
            return ToAdminResult(thumbnailResult);
        }

        if (!string.IsNullOrWhiteSpace(thumbnailResult.Url))
        {
            model.ThumbnailUrl = thumbnailResult.Url;
        }

        var mediaResult = await _uploadService.UploadManyAsync(new AdminMultipleFileUploadRequest
        {
            Files = model.MediaFiles,
            Folder = "products/gallery",
            ErrorKey = nameof(ProductFormViewModel.MediaFiles),
            MaxFiles = 10
        });
        if (!mediaResult.Succeeded)
        {
            return ToAdminResult(mediaResult);
        }

        if (mediaResult.Urls.Count > 0)
        {
            var urls = SplitUrls(model.MediaUrls).ToList();
            urls.AddRange(mediaResult.Urls);
            model.MediaUrls = string.Join(Environment.NewLine, urls.Distinct(StringComparer.OrdinalIgnoreCase));
        }

        return AdminServiceResult.Success();
    }

    private static AdminServiceResult ToAdminResult(AdminFileUploadResult uploadResult)
    {
        var result = new AdminServiceResult();
        foreach (var error in uploadResult.Errors)
        {
            result.AddError(error.Message, error.Key);
        }

        return result;
    }

    private static IEnumerable<string> SplitUrls(string? urls)
    {
        return (urls ?? string.Empty)
            .Split(["\r\n", "\n", ";", ","], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
    private async Task<AdminServiceResult> ValidateForSaveAsync(ProductFormViewModel model, int? currentProductId = null)
    {
        var result = new AdminServiceResult();
        var normalizedSku = Clean(model.Sku) ?? string.Empty;
        var skuExists = await _dbContext.Products.AnyAsync(product =>
            product.Sku == normalizedSku && (!currentProductId.HasValue || product.Id != currentProductId.Value));

        if (skuExists)
        {
            result.AddError("This SKU already exists.", nameof(ProductFormViewModel.Sku));
        }
        if (await _dbContext.ProductVariants.AnyAsync(variant => variant.Sku == normalizedSku && (!currentProductId.HasValue || variant.ProductId != currentProductId.Value)))
            result.AddError("This SKU is already used by a product variant.", nameof(ProductFormViewModel.Sku));

        var categoryExists = model.CategoryId.HasValue && await _dbContext.Categories
            .AnyAsync(category => category.Id == model.CategoryId.Value);
        if (!categoryExists)
        {
            result.AddError("Select a valid category.", nameof(ProductFormViewModel.CategoryId));
        }

        if (model.BrandId.HasValue && !await _dbContext.Brands.AnyAsync(brand => brand.Id == model.BrandId.Value && brand.Status == "published"))
            result.AddError("Select a valid brand.", nameof(ProductFormViewModel.BrandId));

        if (model.AttributeSelections.Any(selection => (selection.ProductAttributeId > 0) != (selection.ProductAttributeValueId > 0)))
            result.AddError("Select both an attribute and its value.", nameof(ProductFormViewModel.AttributeSelections));

        var selections = model.AttributeSelections.Where(selection => selection.ProductAttributeId > 0 && selection.ProductAttributeValueId > 0).ToList();
        var validValueRows = new List<(int Id, int ProductAttributeId)>();
        if (selections.Count > 0)
        {
            var valueIds = selections.Select(selection => selection.ProductAttributeValueId).Distinct().ToList();
            var databaseValues = await _dbContext.ProductAttributeValues.Where(value => valueIds.Contains(value.Id) && value.ProductAttribute.Status == "Active")
                .Select(value => new { value.Id, value.ProductAttributeId }).ToListAsync();
            validValueRows = databaseValues.Select(value => (value.Id, value.ProductAttributeId)).ToList();
            if (selections.Any(selection => !validValueRows.Any(value => value.Id == selection.ProductAttributeValueId && value.ProductAttributeId == selection.ProductAttributeId)))
                result.AddError("Select valid attribute values.", nameof(ProductFormViewModel.AttributeSelections));
        }

        var variants = model.Variants.Where(variant => !string.IsNullOrWhiteSpace(variant.Sku)).ToList();
        if (selections.Count > 0 && variants.Count == 0)
            result.AddError("Generate at least one product variant.", nameof(ProductFormViewModel.Variants));
        if (variants.GroupBy(variant => variant.Sku.Trim(), StringComparer.OrdinalIgnoreCase).Any(group => group.Count() > 1))
            result.AddError("Each variant SKU must be unique.", nameof(ProductFormViewModel.Variants));
        if (variants.Count(variant => variant.IsDefault) > 1)
            result.AddError("Only one variant can be the default.", nameof(ProductFormViewModel.Variants));

        var variantSkus = variants.Select(variant => variant.Sku.Trim()).ToList();
        if (variantSkus.Count > 0 && (await _dbContext.ProductVariants.AnyAsync(variant => variantSkus.Contains(variant.Sku) && (!currentProductId.HasValue || variant.ProductId != currentProductId.Value))
            || await _dbContext.Products.AnyAsync(product => variantSkus.Contains(product.Sku) && (!currentProductId.HasValue || product.Id != currentProductId.Value))))
            result.AddError("One or more variant SKUs already exist.", nameof(ProductFormViewModel.Variants));

        var selectedValueIds = selections.Select(selection => selection.ProductAttributeValueId).ToHashSet();
        foreach (var variant in variants)
        {
            if (variant.AttributeValueIds.Count == 0 || variant.AttributeValueIds.Any(id => !selectedValueIds.Contains(id)))
                result.AddError($"Variant {variant.Sku} contains invalid attribute values.", nameof(ProductFormViewModel.Variants));
            var attributeIds = validValueRows.Where(value => variant.AttributeValueIds.Contains(value.Id)).Select(value => value.ProductAttributeId).ToList();
            if (attributeIds.Count != attributeIds.Distinct().Count())
                result.AddError($"Variant {variant.Sku} cannot contain two values from the same attribute.", nameof(ProductFormViewModel.Variants));
        }

        return result;
    }

    private static void ApplyForm(Product product, ProductFormViewModel model)
    {
        product.Name = model.Name.Trim();
        product.Sku = model.Sku.Trim();
        product.CategoryId = model.CategoryId!.Value;
        product.BrandId = model.BrandId;
        product.ProductBadges = Clean(model.ProductBadges);
        product.AverageRating = model.AverageRating;
        product.ReviewCount = model.ReviewCount;
        product.Description = Clean(model.Description);
        product.ShortSummary = Clean(model.ShortSummary);
        product.KeyHighlights = Clean(model.KeyHighlights);
        product.MediaUrls = Clean(model.MediaUrls);
        product.Price = model.Price;
        product.CompareAtPrice = model.CompareAtPrice;
        product.DiscountType = NormalizeDiscountType(model.DiscountType);
        product.DiscountValue = model.DiscountValue;
        product.TaxClass = NormalizeOption(model.TaxClass, DefaultTaxClasses, "Standard Rate");
        product.VatAmount = model.VatAmount;
        product.ColorSwatches = Clean(model.ColorSwatches);
        product.StyleOptions = Clean(model.StyleOptions);
        product.OfferBanner = Clean(model.OfferBanner);
        product.MinimumOrderQuantity = Math.Max(1, model.MinimumOrderQuantity);
        product.ShippingMessage = Clean(model.ShippingMessage);
        product.PaymentMethods = Clean(model.PaymentMethods);
        product.ServiceBadges = Clean(model.ServiceBadges);
        product.Barcode = model.Barcode.Trim();
        product.QuantityOnShelf = Math.Max(0, model.QuantityOnShelf);
        product.QuantityInWarehouse = Math.Max(0, model.QuantityInWarehouse);
        product.AllowBackorders = model.AllowBackorders;
        product.IsPhysicalProduct = model.IsPhysicalProduct;
        product.SpecificationRows = Clean(model.SpecificationRows);
        product.PackageIncludes = Clean(model.PackageIncludes);
        product.BundleProductSkus = Clean(model.BundleProductSkus);
        product.FrequentlyBoughtSkus = Clean(model.FrequentlyBoughtSkus);
        product.SimilarProductSkus = Clean(model.SimilarProductSkus);
        product.ComparisonGroupSkus = Clean(model.ComparisonGroupSkus);
        product.ReviewVideoUrls = Clean(model.ReviewVideoUrls);
        product.Stock = model.Variants.Count > 0 ? model.Variants.Sum(variant => Math.Max(0, variant.Stock)) : product.QuantityOnShelf + product.QuantityInWarehouse;
        product.Status = NormalizeStatus(model.Status);
        product.ThumbnailUrl = Clean(model.ThumbnailUrl);
        product.Tags = Clean(model.Tags);
        product.MetaTitle = Clean(model.MetaTitle);
        product.MetaDescription = Clean(model.MetaDescription);
        product.MetaKeywords = Clean(model.MetaKeywords);
        product.Template = NormalizeOption(model.Template, DefaultTemplates, "Default template");
    }

    private async Task ReplaceAttributeSelectionsAsync(Product product, ProductFormViewModel model)
    {
        var requested = model.AttributeSelections.Where(selection => selection.ProductAttributeId > 0 && selection.ProductAttributeValueId > 0)
            .Select(selection => (selection.ProductAttributeId, selection.ProductAttributeValueId)).Distinct().ToList();
        var removed = product.AttributeSelections.Where(selection => !requested.Contains((selection.ProductAttributeId, selection.ProductAttributeValueId))).ToList();
        _dbContext.ProductAttributeSelections.RemoveRange(removed);
        foreach (var selection in requested.Where(item => !product.AttributeSelections.Any(existing => existing.ProductAttributeId == item.ProductAttributeId && existing.ProductAttributeValueId == item.ProductAttributeValueId)))
            product.AttributeSelections.Add(new ProductAttributeSelection { ProductAttributeId = selection.ProductAttributeId, ProductAttributeValueId = selection.ProductAttributeValueId });
        await Task.CompletedTask;
    }

    private void ReplaceVariants(Product product, ProductFormViewModel model)
    {
        _dbContext.ProductVariants.RemoveRange(product.Variants);
        product.Variants = model.Variants.Where(variant => !string.IsNullOrWhiteSpace(variant.Sku)).Select(variant => new ProductVariant
        {
            Sku = variant.Sku.Trim(), Price = variant.Price, Stock = Math.Max(0, variant.Stock),
            IsActive = variant.IsActive, IsDefault = variant.IsDefault,
            Values = variant.AttributeValueIds.Distinct().Select(valueId => new ProductVariantValue { ProductAttributeValueId = valueId }).ToList()
        }).ToList();
        if (product.Variants.Count > 0 && !product.Variants.Any(variant => variant.IsDefault))
            product.Variants.First().IsDefault = true;
    }

    private static string NormalizeStatus(string? status)
    {
        return NormalizeOption(status, DefaultStatuses, "Draft");
    }

    private static string NormalizeDiscountType(string? discountType)
    {
        var normalized = Clean(discountType);
        if (normalized is null || normalized.Equals("none", StringComparison.OrdinalIgnoreCase))
        {
            return "No Discount";
        }

        if (normalized.Equals("percentage", StringComparison.OrdinalIgnoreCase))
        {
            return "Percentage %";
        }

        if (normalized.Equals("fixed", StringComparison.OrdinalIgnoreCase))
        {
            return "Fixed Price";
        }

        return NormalizeOption(normalized, DefaultDiscountTypes, "No Discount");
    }

    private static string NormalizeOption(string? value, IReadOnlyCollection<string> options, string fallback)
    {
        var normalized = Clean(value);
        if (normalized is null)
        {
            return fallback;
        }

        return options.FirstOrDefault(item => item.Equals(normalized, StringComparison.OrdinalIgnoreCase)) ?? fallback;
    }

    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}




