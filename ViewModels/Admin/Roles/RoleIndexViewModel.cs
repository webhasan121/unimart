namespace Unimart.ViewModels.Admin.Roles;

public class RoleIndexViewModel
{
    public IReadOnlyList<RoleListItemViewModel> Roles { get; set; } = [];
}

public class RoleListItemViewModel
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Status { get; set; } = "Active";

    public int UserCount { get; set; }

    public IReadOnlyList<string> Permissions { get; set; } = [];

    public string PermissionSummary => Permissions.Count == 0
        ? "No permissions"
        : string.Join(", ", Permissions);
}
