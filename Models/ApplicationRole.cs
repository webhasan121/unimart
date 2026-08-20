using Microsoft.AspNetCore.Identity;

namespace Unimart.Models;

public class ApplicationRole : IdentityRole
{
    public string? Description { get; set; }

    public string Status { get; set; } = "Active";
}
