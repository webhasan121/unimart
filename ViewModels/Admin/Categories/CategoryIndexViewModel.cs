namespace Unimart.ViewModels.Admin.Categories;

public class CategoryIndexViewModel
{
    public IReadOnlyList<CategoryListItemViewModel> Categories { get; set; } = [];
}

public class CategoryListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int ProductCount { get; set; }
}
