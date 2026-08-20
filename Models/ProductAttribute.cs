using System.ComponentModel.DataAnnotations;

namespace Unimart.Models;

public class ProductAttribute
{
    public int Id { get; set; }
    [MaxLength(180)] public string Name { get; set; } = string.Empty;
    [MaxLength(40)] public string DisplayType { get; set; } = "Dropdown";
    public string? Description { get; set; }
    [MaxLength(40)] public string Status { get; set; } = "Active";
    public bool ShowInStorefrontFilters { get; set; } = true;
    public ICollection<ProductAttributeValue> Values { get; set; } = [];
    public ICollection<ProductAttributeSelection> ProductSelections { get; set; } = [];
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}

public class ProductAttributeValue
{
    public int Id { get; set; }
    public int ProductAttributeId { get; set; }
    public ProductAttribute ProductAttribute { get; set; } = null!;
    [MaxLength(180)] public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public ICollection<ProductAttributeSelection> ProductSelections { get; set; } = [];
    public ICollection<ProductVariantValue> VariantValues { get; set; } = [];
}
