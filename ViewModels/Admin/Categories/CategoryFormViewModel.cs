using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Unimart.ViewModels.Admin.Categories;

public class CategoryFormViewModel
{
    public int? Id { get; set; }
    public bool IsEdit => Id.HasValue;
    [Required, MaxLength(180)] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [MaxLength(500)] public string? ThumbnailUrl { get; set; }
    public IFormFile? ThumbnailFile { get; set; }
    public int ProductCount { get; set; }
    [Required, MaxLength(40)] public string Status { get; set; } = "published";
    [Required, MaxLength(80)] public string Template { get; set; } = "Default template";
    [MaxLength(180)] public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    [MaxLength(500)] public string? MetaKeywords { get; set; }
    [Required, MaxLength(40)] public string AssignmentMethod { get; set; } = "manual";
    [MaxLength(80)] public string? RuleField { get; set; } = "Product title";
    [MaxLength(40)] public string? RuleOperator { get; set; } = "is equal to";
    [MaxLength(500)] public string? RuleValue { get; set; }
    public IReadOnlyList<string> Statuses { get; set; } = [];
    public IReadOnlyList<string> Templates { get; set; } = [];
    public IReadOnlyList<string> RuleFields { get; set; } = [];
    public IReadOnlyList<string> RuleOperators { get; set; } = [];
}
