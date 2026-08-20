using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Unimart.Models;

namespace Unimart.Controllers.Frontend;

[Route("account")]
public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    public AccountController(SignInManager<ApplicationUser> signInManager) => _signInManager = signInManager;

    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Frontend/Account/Index.cshtml");

    [HttpGet("signin")]
    public IActionResult SignIn() => View("~/Views/Frontend/Account/SignIn.cshtml");

    [HttpPost("signin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignIn(string email, string password, bool rememberMe = false, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError(string.Empty, "Email and password are required.");
            return View("~/Views/Frontend/Account/SignIn.cshtml");
        }

        var result = await _signInManager.PasswordSignInAsync(email.Trim(), password, rememberMe, lockoutOnFailure: true);
        if (result.Succeeded) return LocalRedirect(returnUrl ?? "/");
        ModelState.AddModelError(string.Empty, result.IsLockedOut ? "Your account is temporarily locked." : "Invalid email or password.");
        return View("~/Views/Frontend/Account/SignIn.cshtml");
    }

    [Authorize]
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet("signup")]
    public IActionResult SignUp() => View("~/Views/Frontend/Account/SignUp.cshtml");

    [HttpGet("orders")]
    public IActionResult Orders() => View("~/Views/Frontend/Account/Orders.cshtml");

    [HttpGet("wishlist")]
    public IActionResult Wishlist() => View("~/Views/Frontend/Account/Wishlist.cshtml");

    [HttpGet("payments")]
    public IActionResult Payments() => View("~/Views/Frontend/Account/Payments.cshtml");

    [HttpGet("reviews")]
    public IActionResult Reviews() => View("~/Views/Frontend/Account/Reviews.cshtml");

    [HttpGet("notifications")]
    public IActionResult Notifications() => View("~/Views/Frontend/Account/Notifications.cshtml");
}
