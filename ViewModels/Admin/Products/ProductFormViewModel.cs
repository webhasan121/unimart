using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Unimart.ViewModels.Admin.Products;

public class ProductFormViewModel
{
    public int? Id { get; set; }

    public bool IsEdit => Id.HasValue;

    [Required]
    [MaxLength(180)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    [MaxLength(500)]
    public string? ProductBadges { get; set; }

    [Range(0, 5)]
    public decimal? AverageRating { get; set; }

    [Range(0, 999999)]
    public int? ReviewCount { get; set; }

    public string? Description { get; set; }

    public string? ShortSummary { get; set; }

    public string? KeyHighlights { get; set; }

    public string? MediaUrls { get; set; }

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    [Range(0, 999999)]
    public decimal? CompareAtPrice { get; set; }

    public string DiscountType { get; set; } = "No Discount";

    [Range(0, 999999)]
    public decimal? DiscountValue { get; set; }

    [Required]
    [MaxLength(80)]
    public string TaxClass { get; set; } = "Standard Rate";

    [Range(0, 100)]
    public decimal? VatAmount { get; set; }

    [MaxLength(500)]
    public string? ColorSwatches { get; set; }

    [MaxLength(500)]
    public string? StyleOptions { get; set; }

    [MaxLength(500)]
    public string? OfferBanner { get; set; }

    [Range(1, 999999)]
    public int MinimumOrderQuantity { get; set; } = 1;

    [MaxLength(250)]
    public string? ShippingMessage { get; set; }

    [MaxLength(500)]
    public string? PaymentMethods { get; set; }

    [MaxLength(500)]
    public string? ServiceBadges { get; set; }

    [Required]
    [MaxLength(80)]
    public string Barcode { get; set; } = string.Empty;

    [Range(0, 999999)]
    public int QuantityOnShelf { get; set; }

    [Range(0, 999999)]
    public int QuantityInWarehouse { get; set; }

    public bool AllowBackorders { get; set; }

    public bool IsPhysicalProduct { get; set; } = true;

    public string? SpecificationRows { get; set; }

    public string? PackageIncludes { get; set; }

    public string? BundleProductSkus { get; set; }

    public string? FrequentlyBoughtSkus { get; set; }

    public string? SimilarProductSkus { get; set; }

    public string? ComparisonGroupSkus { get; set; }

    public string? ReviewVideoUrls { get; set; }

    [Range(0, 999999)]
    public int Stock { get; set; }

    public string Status { get; set; } = "Draft";

    [MaxLength(500)]
    public string? ThumbnailUrl { get; set; }

    public IFormFile? ThumbnailFile { get; set; }

    public List<IFormFile> MediaFiles { get; set; } = [];

    [MaxLength(500)]
    public string? Tags { get; set; }

    [MaxLength(180)]
    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    [MaxLength(500)]
    public string? MetaKeywords { get; set; }

    [MaxLength(80)]
    public string Template { get; set; } = "Default template";

    public IReadOnlyList<ProductCategoryOptionViewModel> Categories { get; set; } = [];
    public IReadOnlyList<ProductBrandOptionViewModel> Brands { get; set; } = [];
    public IReadOnlyList<ProductAttributeOptionViewModel> Attributes { get; set; } = [];
    public List<ProductAttributeSelectionFormViewModel> AttributeSelections { get; set; } = [];
    public List<ProductVariantFormViewModel> Variants { get; set; } = [];

    public IReadOnlyList<string> Statuses { get; set; } = [];

    public IReadOnlyList<string> DiscountTypes { get; set; } = [];

    public IReadOnlyList<string> TaxClasses { get; set; } = [];

    public IReadOnlyList<string> Templates { get; set; } = [];

}

public class ProductVariantFormViewModel
{
    public int? Id { get; set; }
    [Required, MaxLength(80)] public string Sku { get; set; } = string.Empty;
    [Range(0.01, 999999)] public decimal Price { get; set; }
    [Range(0, 999999)] public int Stock { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDefault { get; set; }
    public List<int> AttributeValueIds { get; set; } = [];
}

public class ProductAttributeSelectionFormViewModel
{
    public int ProductAttributeId { get; set; }
    public int ProductAttributeValueId { get; set; }
}

public class ProductBrandOptionViewModel { public int Id { get; set; } public string Name { get; set; } = string.Empty; }
public class ProductAttributeOptionViewModel { public int Id { get; set; } public string Name { get; set; } = string.Empty; public IReadOnlyList<ProductAttributeValueOptionViewModel> Values { get; set; } = []; }
public class ProductAttributeValueOptionViewModel { public int Id { get; set; } public string Name { get; set; } = string.Empty; }

public class ProductCategoryOptionViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}


