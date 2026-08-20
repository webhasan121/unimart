using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Unimart.Models;
using Unimart.Security;

namespace Unimart.Data;

public static class IdentitySeedData
{
    private static readonly Dictionary<string, string[]> RolePermissions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Administrator"] =
        [
            PermissionConstants.ManageProducts,
            PermissionConstants.ManageOrders,
            PermissionConstants.ManageUsers,
            PermissionConstants.ManageCoupons,
            PermissionConstants.ViewReports,
            PermissionConstants.ManageSettings
        ],
        ["Store Manager"] =
        [
            PermissionConstants.ManageProducts,
            PermissionConstants.ManageOrders,
            PermissionConstants.ManageCoupons,
            PermissionConstants.ViewReports
        ],
        ["Support Agent"] =
        [
            PermissionConstants.ManageOrders
        ]
    };

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeedData");
        var dbContext = services.GetRequiredService<ApplicationDbContext>();

        try
        {
            if (!await dbContext.Database.CanConnectAsync())
            {
                logger.LogWarning("Identity seed skipped because MySQL database is not reachable.");
                return;
            }

            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                logger.LogWarning("Identity seed skipped because database migrations are pending. Run dotnet ef database update.");
                return;
            }

            var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var (roleName, permissions) in RolePermissions)
            {
                var role = await roleManager.FindByNameAsync(roleName);
                if (role is null)
                {
                    role = new ApplicationRole
                    {
                        Name = roleName,
                        Description = roleName == "Administrator"
                            ? "Full access to every admin feature."
                            : "Seeded admin workspace role.",
                        Status = "Active"
                    };

                    var createResult = await roleManager.CreateAsync(role);
                    if (!createResult.Succeeded)
                    {
                        logger.LogWarning("Could not create role {RoleName}: {Errors}", roleName, FormatErrors(createResult.Errors));
                        continue;
                    }
                }

                await ReplacePermissionClaimsAsync(roleManager, role, permissions);
            }

            var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@unimart.local";
            var adminPassword = configuration["SeedAdmin:Password"] ?? "Admin@12345";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser is null)
            {
                adminUser = new ApplicationUser
                {
                    FullName = "Unimart Admin",
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var createUserResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (!createUserResult.Succeeded)
                {
                    logger.LogWarning("Could not create seed admin user: {Errors}", FormatErrors(createUserResult.Errors));
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, "Administrator"))
            {
                await userManager.AddToRoleAsync(adminUser, "Administrator");
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Identity seed skipped. Check MySQL connection string and migrations.");
        }
    }

    private static async Task ReplacePermissionClaimsAsync(
        RoleManager<ApplicationRole> roleManager,
        ApplicationRole role,
        IEnumerable<string> permissions)
    {
        var currentClaims = await roleManager.GetClaimsAsync(role);
        foreach (var claim in currentClaims.Where(claim => claim.Type == PermissionConstants.ClaimType))
        {
            await roleManager.RemoveClaimAsync(role, claim);
        }

        foreach (var permission in permissions.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            await roleManager.AddClaimAsync(role, new Claim(PermissionConstants.ClaimType, permission));
        }
    }

    private static string FormatErrors(IEnumerable<IdentityError> errors)
    {
        return string.Join("; ", errors.Select(error => error.Description));
    }
}
