using System.ComponentModel.DataAnnotations;

namespace Unimart.ViewModels.Admin.Roles;

public class RoleFormViewModel
{
    public string? Id { get; set; }

    public bool IsEdit => !string.IsNullOrWhiteSpace(Id);

    [Required]
    [Display(Name = "Role Name")]
    public string Name { get; set; } = string.Empty;

    public string Status { get; set; } = "Active";

    public string? Description { get; set; }

    public List<string> SelectedPermissions { get; set; } = [];

    public IReadOnlyList<PermissionCheckboxViewModel> Permissions { get; set; } = [];
}
