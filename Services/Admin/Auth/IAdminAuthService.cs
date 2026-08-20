using Unimart.ViewModels.Admin.Auth;

namespace Unimart.Services.Admin.Auth;

public interface IAdminAuthService
{
    Task<AdminSignInResult> SignInAsync(SignInViewModel model);

    Task SignOutAsync();
}
