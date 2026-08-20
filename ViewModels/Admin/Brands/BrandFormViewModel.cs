using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Unimart.ViewModels.Admin.Brands;

public class BrandFormViewModel
{
    public int? Id { get; set; }
    public bool IsEdit => Id.HasValue;
    [Required, MaxLength(180)] public string Name { get; set; } = string.Empty;
    [MaxLength(200)] public string? Slug { get; set; }
    [MaxLength(500)] public string? LogoUrl { get; set; }
    public IFormFile? LogoFile { get; set; }
    [Required, MaxLength(40)] public string Status { get; set; } = "published";
    [Required, MaxLength(40)] public string Visibility { get; set; } = "standard";
    [MaxLength(500)] public string? Website { get; set; }
    [EmailAddress, MaxLength(180)] public string? SupportEmail { get; set; }
    public string? Description { get; set; }
    [MaxLength(80)] public string? VendorCode { get; set; }
    [MaxLength(120)] public string? Country { get; set; }
    public int? PrimaryCategoryId { get; set; }
    public int SortOrder { get; set; }
    [MaxLength(180)] public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    [MaxLength(500)] public string? MetaKeywords { get; set; }
    [Required, MaxLength(40)] public string AssignmentMethod { get; set; } = "manual";
    [MaxLength(80)] public string? RuleField { get; set; } = "Product title";
    [MaxLength(40)] public string? RuleOperator { get; set; } = "contains";
    [MaxLength(500)] public string? RuleValue { get; set; }
    public int ProductCount { get; set; }
    public IReadOnlyList<string> Statuses { get; set; } = ["published", "draft", "archived"];
    public IReadOnlyList<string> Visibilities { get; set; } = ["featured", "standard", "hidden"];
    public IReadOnlyList<BrandCategoryOptionViewModel> Categories { get; set; } = [];
    public IReadOnlyList<string> RuleFields { get; set; } = ["Product title", "Product tag", "Product SKU"];
    public IReadOnlyList<string> RuleOperators { get; set; } = ["contains", "is equal to", "starts with", "ends with"];
}

public class BrandCategoryOptionViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
