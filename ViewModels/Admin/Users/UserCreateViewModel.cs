using System.ComponentModel.DataAnnotations;

namespace Unimart.ViewModels.Admin.Users;

public class UserCreateViewModel
{
    public string? Id { get; set; }

    public bool IsEdit => !string.IsNullOrWhiteSpace(Id);

    [Required]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    [Required]
    public string Role { get; set; } = string.Empty;

    [MinLength(8)]
    public string? Password { get; set; }

    [Compare(nameof(Password))]
    public string? ConfirmPassword { get; set; }

    public string? Address { get; set; }

    public string Status { get; set; } = "Active";

    public bool SendWelcomeEmail { get; set; } = true;

    public IReadOnlyList<string> Roles { get; set; } = [];
}
