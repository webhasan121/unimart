using System.ComponentModel.DataAnnotations;

namespace Unimart.ViewModels.Admin.Auth;

public class SignInViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "admin@unimart.local";

    [Required]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; } = true;

    public string? ReturnUrl { get; set; }
}
