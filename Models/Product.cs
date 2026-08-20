using System.ComponentModel.DataAnnotations;

namespace Unimart.Models;

public class Product
{
    public int Id { get; set; }

    [MaxLength(180)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Sku { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public int? BrandId { get; set; }
    public Brand? Brand { get; set; }
    public ICollection<ProductAttributeSelection> AttributeSelections { get; set; } = [];
    public ICollection<ProductVariant> Variants { get; set; } = [];

    [MaxLength(500)]
    public string? ProductBadges { get; set; }

    public decimal? AverageRating { get; set; }

    public int? ReviewCount { get; set; }

    public string? Description { get; set; }

    public string? ShortSummary { get; set; }

    public string? KeyHighlights { get; set; }

    public string? MediaUrls { get; set; }

    public decimal Price { get; set; }

    public decimal? CompareAtPrice { get; set; }

    [MaxLength(40)]
    public string DiscountType { get; set; } = "No Discount";

    public decimal? DiscountValue { get; set; }

    [MaxLength(80)]
    public string TaxClass { get; set; } = "Standard Rate";

    public decimal? VatAmount { get; set; }

    [MaxLength(500)]
    public string? ColorSwatches { get; set; }

    [MaxLength(500)]
    public string? StyleOptions { get; set; }

    [MaxLength(500)]
    public string? OfferBanner { get; set; }

    public int MinimumOrderQuantity { get; set; } = 1;

    [MaxLength(250)]
    public string? ShippingMessage { get; set; }

    [MaxLength(500)]
    public string? PaymentMethods { get; set; }

    [MaxLength(500)]
    public string? ServiceBadges { get; set; }

    [MaxLength(80)]
    public string Barcode { get; set; } = string.Empty;

    public int QuantityOnShelf { get; set; }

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

    public int Stock { get; set; }

    [MaxLength(40)]
    public string Status { get; set; } = "Draft";

    [MaxLength(500)]
    public string? ThumbnailUrl { get; set; }

    [MaxLength(500)]
    public string? Tags { get; set; }

    [MaxLength(180)]
    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    [MaxLength(500)]
    public string? MetaKeywords { get; set; }

    [MaxLength(80)]
    public string Template { get; set; } = "Default template";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
