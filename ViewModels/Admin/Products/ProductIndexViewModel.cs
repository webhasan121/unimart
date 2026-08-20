namespace Unimart.ViewModels.Admin.Products;

public class ProductIndexViewModel
{
    public IReadOnlyList<ProductListItemViewModel> Products { get; set; } = [];
}

public class ProductListItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public string Status { get; set; } = "Draft";

    public string? ThumbnailUrl { get; set; }

    public bool IsLowStock => Stock <= 20 && Status.Equals("Published", StringComparison.OrdinalIgnoreCase);

    public string DisplayStatus => IsLowStock ? "Low stock" : Status;
}
