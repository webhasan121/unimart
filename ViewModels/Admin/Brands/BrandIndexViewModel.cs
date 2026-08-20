namespace Unimart.ViewModels.Admin.Brands;

public class BrandIndexViewModel
{
    public IReadOnlyList<BrandListItemViewModel> Brands { get; set; } = [];
}

public class BrandListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Visibility { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public string Initials => string.Concat(Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(word => word[0])).ToUpperInvariant();
}
