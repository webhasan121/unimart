using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Unimart.Services.Admin.Auth;
using Unimart.ViewModels.Admin.Auth;

namespace Unimart.Controllers.Admin;

[Route("admin")]
public class AuthController : Controller
{
    private readonly IAdminAuthService _authService;

    public AuthController(IAdminAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("signin")]
    [AllowAnonymous]
    public IActionResult SignIn(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectAfterSignIn(returnUrl);
        }

        return View("~/Views/Admin/Auth/SignIn.cshtml", new SignInViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("signin")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignIn(SignInViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Auth/SignIn.cshtml", model);
        }

        var result = await _authService.SignInAsync(model);

        if (result.Succeeded)
        {
            return RedirectAfterSignIn(model.ReturnUrl);
        }

        ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Invalid email or password.");
        return View("~/Views/Admin/Auth/SignIn.cshtml", model);
    }

    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        await _authService.SignOutAsync();
        return RedirectToAction(nameof(SignIn));
    }

    [HttpGet("access-denied")]
    public IActionResult AccessDenied() => View("~/Views/Admin/Auth/AccessDenied.cshtml");

    private IActionResult RedirectAfterSignIn(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return Redirect("/admin/dashboard");
    }
}
