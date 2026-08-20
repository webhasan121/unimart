using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Unimart.Models;
using Unimart.ViewModels.Admin.Users;

namespace Unimart.Services.Admin.Users;

public class AdminUserService : IAdminUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public AdminUserService(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<UserIndexViewModel> GetIndexAsync()
    {
        var users = await _userManager.Users.OrderBy(user => user.FullName).ToListAsync();
        var items = new List<UserListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            items.Add(new UserListItemViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Phone = user.PhoneNumber,
                RoleSummary = roles.Count == 0 ? "No role" : string.Join(", ", roles),
                IsActive = user.IsActive,
                CreatedAtUtc = user.CreatedAtUtc
            });
        }

        return new UserIndexViewModel { Users = items };
    }

    public async Task<UserCreateViewModel> BuildCreateModelAsync(UserCreateViewModel? model = null)
    {
        model ??= new UserCreateViewModel();
        model.Roles = await _roleManager.Roles
            .Where(role => role.Status == "Active")
            .OrderBy(role => role.Name)
            .Select(role => role.Name!)
            .ToListAsync();

        return model;
    }

    public async Task<UserCreateViewModel?> GetEditModelAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return await BuildCreateModelAsync(new UserCreateViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Phone = user.PhoneNumber,
            Role = roles.FirstOrDefault() ?? string.Empty,
            Address = user.Address,
            Status = user.IsActive ? "Active" : "Suspended",
            SendWelcomeEmail = false
        });
    }

    public async Task<AdminServiceResult> CreateAsync(UserCreateViewModel model)
    {
        var result = new AdminServiceResult();
        model.Status = NormalizeStatus(model.Status);

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            result.AddError("Password is required.", nameof(model.Password));
            return result;
        }

        if (!string.IsNullOrWhiteSpace(model.Role) && !await _roleManager.RoleExistsAsync(model.Role))
        {
            result.AddError("Selected role does not exist.", nameof(model.Role));
            return result;
        }

        var user = new ApplicationUser
        {
            FullName = model.FullName.Trim(),
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            PhoneNumber = model.Phone,
            Address = model.Address,
            EmailConfirmed = true,
            IsActive = model.Status == "Active"
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                result.AddError(error.Description);
            }

            return result;
        }

        if (!string.IsNullOrWhiteSpace(model.Role))
        {
            await _userManager.AddToRoleAsync(user, model.Role);
        }

        return AdminServiceResult.Success();
    }

    public async Task<AdminServiceResult> UpdateAsync(UserCreateViewModel model)
    {
        var result = new AdminServiceResult();
        var user = string.IsNullOrWhiteSpace(model.Id) ? null : await _userManager.FindByIdAsync(model.Id);
        if (user is null)
        {
            result.AddError("User was not found.");
            return result;
        }

        model.Status = NormalizeStatus(model.Status);

        if (!string.IsNullOrWhiteSpace(model.Role) && !await _roleManager.RoleExistsAsync(model.Role))
        {
            result.AddError("Selected role does not exist.", nameof(model.Role));
            return result;
        }

        user.FullName = model.FullName.Trim();
        user.UserName = model.Email.Trim();
        user.Email = model.Email.Trim();
        user.PhoneNumber = model.Phone;
        user.Address = model.Address;
        user.IsActive = model.Status == "Active";

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            AddIdentityErrors(result, updateResult);
            return result;
        }

        var roleResult = await ReplaceUserRoleAsync(user, model.Role);
        if (!roleResult.Succeeded)
        {
            AddIdentityErrors(result, roleResult);
            return result;
        }

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            var passwordResult = await ChangePasswordAsync(user, model.Password);
            if (!passwordResult.Succeeded)
            {
                AddIdentityErrors(result, passwordResult);
                return result;
            }
        }

        return AdminServiceResult.Success();
    }

    public async Task<AdminServiceResult> DeleteManyAsync(IEnumerable<string> ids)
    {
        var result = new AdminServiceResult();
        var selectedIds = ids.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToArray();
        if (selectedIds.Length == 0) { result.AddError("Select at least one user to delete."); return result; }
        var users = await _userManager.Users.Where(user => selectedIds.Contains(user.Id)).ToListAsync();
        if (users.Count == 0) { result.AddError("Selected users were not found."); return result; }
        foreach (var user in users)
        {
            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded) AddIdentityErrors(result, deleteResult);
        }
        return result;
    }

    private async Task<IdentityResult> ReplaceUserRoleAsync(ApplicationUser user, string? role)
    {
        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                return removeResult;
            }
        }

        return string.IsNullOrWhiteSpace(role)
            ? IdentityResult.Success
            : await _userManager.AddToRoleAsync(user, role);
    }

    private async Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string password)
    {
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return await _userManager.ResetPasswordAsync(user, token, password);
    }

    private static void AddIdentityErrors(AdminServiceResult result, IdentityResult identityResult)
    {
        foreach (var error in identityResult.Errors)
        {
            result.AddError(error.Description);
        }
    }

    private static string NormalizeStatus(string? status)
    {
        return string.Equals(status, "Suspended", StringComparison.OrdinalIgnoreCase) ? "Suspended" : "Active";
    }
}
