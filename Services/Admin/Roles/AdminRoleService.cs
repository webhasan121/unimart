using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Unimart.Models;
using Unimart.Security;
using Unimart.ViewModels.Admin.Roles;

namespace Unimart.Services.Admin.Roles;

public class AdminRoleService : IAdminRoleService
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminRoleService(RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<RoleIndexViewModel> GetIndexAsync()
    {
        var roles = await _roleManager.Roles.OrderBy(role => role.Name).ToListAsync();
        var items = new List<RoleListItemViewModel>();

        foreach (var role in roles)
        {
            var claims = await _roleManager.GetClaimsAsync(role);
            IList<ApplicationUser> users = role.Name is null
                ? new List<ApplicationUser>()
                : await _userManager.GetUsersInRoleAsync(role.Name);

            items.Add(new RoleListItemViewModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                Status = role.Status,
                UserCount = users.Count,
                Permissions = claims
                    .Where(claim => claim.Type == PermissionConstants.ClaimType)
                    .Select(claim => PermissionConstants.All.FirstOrDefault(permission => permission.Value == claim.Value)?.Label ?? claim.Value)
                    .ToList()
            });
        }

        return new RoleIndexViewModel { Roles = items };
    }

    public RoleFormViewModel BuildCreateModel(RoleFormViewModel? model = null)
    {
        model ??= new RoleFormViewModel();
        model.SelectedPermissions ??= [];
        model.Permissions = PermissionConstants.All
            .Select(permission => new PermissionCheckboxViewModel
            {
                Value = permission.Value,
                Label = permission.Label,
                IsSelected = model.SelectedPermissions.Contains(permission.Value, StringComparer.OrdinalIgnoreCase)
            })
            .ToList();

        return model;
    }

    public async Task<RoleFormViewModel?> GetEditModelAsync(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
        {
            return null;
        }

        var claims = await _roleManager.GetClaimsAsync(role);
        var model = new RoleFormViewModel
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
            Status = role.Status,
            Description = role.Description,
            SelectedPermissions = claims
                .Where(claim => claim.Type == PermissionConstants.ClaimType)
                .Select(claim => claim.Value)
                .ToList()
        };

        return BuildCreateModel(model);
    }

    public async Task<AdminServiceResult> CreateAsync(RoleFormViewModel model)
    {
        var result = new AdminServiceResult();
        var roleName = model.Name.Trim();
        model.Status = NormalizeStatus(model.Status);

        if (await _roleManager.RoleExistsAsync(roleName))
        {
            result.AddError("This role already exists.", nameof(model.Name));
            return result;
        }

        var role = new ApplicationRole
        {
            Name = roleName,
            Description = model.Description,
            Status = model.Status
        };

        var createResult = await _roleManager.CreateAsync(role);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                result.AddError(error.Description);
            }

            return result;
        }

        var allowedPermissions = PermissionConstants.All
            .Select(permission => permission.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var permission in model.SelectedPermissions
            .Where(allowedPermissions.Contains)
            .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            await _roleManager.AddClaimAsync(role, new Claim(PermissionConstants.ClaimType, permission));
        }

        return AdminServiceResult.Success();
    }

    public async Task<AdminServiceResult> UpdateAsync(RoleFormViewModel model)
    {
        var result = new AdminServiceResult();
        var role = string.IsNullOrWhiteSpace(model.Id) ? null : await _roleManager.FindByIdAsync(model.Id);
        if (role is null)
        {
            result.AddError("Role was not found.");
            return result;
        }

        var roleName = model.Name.Trim();
        model.Status = NormalizeStatus(model.Status);

        var roleWithSameName = await _roleManager.FindByNameAsync(roleName);
        if (roleWithSameName is not null && roleWithSameName.Id != role.Id)
        {
            result.AddError("This role already exists.", nameof(model.Name));
            return result;
        }

        role.Name = roleName;
        role.Description = model.Description;
        role.Status = model.Status;

        var updateResult = await _roleManager.UpdateAsync(role);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                result.AddError(error.Description);
            }

            return result;
        }

        await ReplacePermissionClaimsAsync(role, model.SelectedPermissions);
        return AdminServiceResult.Success();
    }

    private async Task ReplacePermissionClaimsAsync(ApplicationRole role, IEnumerable<string> selectedPermissions)
    {
        var currentClaims = await _roleManager.GetClaimsAsync(role);
        foreach (var claim in currentClaims.Where(claim => claim.Type == PermissionConstants.ClaimType))
        {
            await _roleManager.RemoveClaimAsync(role, claim);
        }

        var allowedPermissions = PermissionConstants.All
            .Select(permission => permission.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var permission in selectedPermissions
            .Where(allowedPermissions.Contains)
            .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            await _roleManager.AddClaimAsync(role, new Claim(PermissionConstants.ClaimType, permission));
        }
    }

    private static string NormalizeStatus(string? status)
    {
        return string.Equals(status, "Draft", StringComparison.OrdinalIgnoreCase) ? "Draft" : "Active";
    }
}
