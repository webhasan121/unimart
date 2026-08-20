using System.ComponentModel.DataAnnotations;

namespace Unimart.ViewModels.Admin.Attributes;

public class AttributeIndexViewModel
{
    public IReadOnlyList<AttributeListItemViewModel> Attributes { get; set; } = [];
}

public class AttributeListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public IReadOnlyList<string> Values { get; set; } = [];
}

public class AttributeFormViewModel
{
    public int? Id { get; set; }
    public bool IsEdit => Id.HasValue;
    [Required, MaxLength(180)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(40)] public string DisplayType { get; set; } = "Dropdown";
    public string? Description { get; set; }
    [Required, MaxLength(40)] public string Status { get; set; } = "Active";
    public bool ShowInStorefrontFilters { get; set; } = true;
    public List<AttributeValueFormViewModel> Values { get; set; } = [new(), new()];
    public IReadOnlyList<string> DisplayTypes { get; set; } = ["Dropdown", "Color swatch", "Button group", "Text field"];
    public IReadOnlyList<string> Statuses { get; set; } = ["Active", "Draft"];
}

public class AttributeValueFormViewModel
{
    [MaxLength(180)] public string? Name { get; set; }
    public int SortOrder { get; set; }
}
