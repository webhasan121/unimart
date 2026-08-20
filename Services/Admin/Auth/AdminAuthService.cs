using Microsoft.AspNetCore.Identity;
using Unimart.Models;
using Unimart.ViewModels.Admin.Auth;

namespace Unimart.Services.Admin.Auth;

public class AdminAuthService : IAdminAuthService
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminAuthService(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public async Task<AdminSignInResult> SignInAsync(SignInViewModel model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null)
        {
            return Failed("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            return Failed("This account is currently suspended.");
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        return result.Succeeded
            ? new AdminSignInResult { Succeeded = true }
            : Failed("Invalid email or password.");
    }

    public Task SignOutAsync()
    {
        return _signInManager.SignOutAsync();
    }

    private static AdminSignInResult Failed(string message)
    {
        return new AdminSignInResult
        {
            ErrorMessage = message
        };
    }
}
