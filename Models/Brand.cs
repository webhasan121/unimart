using System.ComponentModel.DataAnnotations;

namespace Unimart.Models;

public class Brand
{
    public int Id { get; set; }
    [MaxLength(180)] public string Name { get; set; } = string.Empty;
    [MaxLength(200)] public string Slug { get; set; } = string.Empty;
    [MaxLength(500)] public string? LogoUrl { get; set; }
    [MaxLength(40)] public string Status { get; set; } = "published";
    [MaxLength(40)] public string Visibility { get; set; } = "standard";
    [MaxLength(500)] public string? Website { get; set; }
    [MaxLength(180)] public string? SupportEmail { get; set; }
    public string? Description { get; set; }
    [MaxLength(80)] public string? VendorCode { get; set; }
    [MaxLength(120)] public string? Country { get; set; }
    public int? PrimaryCategoryId { get; set; }
    public Category? PrimaryCategory { get; set; }
    public ICollection<Product> Products { get; set; } = [];
    public int SortOrder { get; set; }
    [MaxLength(180)] public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    [MaxLength(500)] public string? MetaKeywords { get; set; }
    [MaxLength(40)] public string AssignmentMethod { get; set; } = "manual";
    [MaxLength(80)] public string? RuleField { get; set; }
    [MaxLength(40)] public string? RuleOperator { get; set; }
    [MaxLength(500)] public string? RuleValue { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
