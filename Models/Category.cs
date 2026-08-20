using System.ComponentModel.DataAnnotations;

namespace Unimart.Models;

public class Category
{
    public int Id { get; set; }
    [MaxLength(180)] public string Name { get; set; } = string.Empty;
    [MaxLength(200)] public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    [MaxLength(500)] public string? ThumbnailUrl { get; set; }
    [MaxLength(40)] public string Status { get; set; } = "published";
    [MaxLength(80)] public string Template { get; set; } = "Default template";
    [MaxLength(180)] public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    [MaxLength(500)] public string? MetaKeywords { get; set; }
    [MaxLength(40)] public string AssignmentMethod { get; set; } = "manual";
    [MaxLength(80)] public string? RuleField { get; set; }
    [MaxLength(40)] public string? RuleOperator { get; set; }
    [MaxLength(500)] public string? RuleValue { get; set; }
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<Brand> Brands { get; set; } = [];
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
