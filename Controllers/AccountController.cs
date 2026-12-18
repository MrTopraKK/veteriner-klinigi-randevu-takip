using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Route("hesap")]
public sealed class AccountController(
    UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn, ClinicDbContext db) : Controller
{
    [HttpGet("kayit")]
    public IActionResult Register(string? returnUrl) => User.Identity?.IsAuthenticated == true
        ? AfterSignIn(returnUrl)
        : View(new RegisterInput { ReturnUrl = returnUrl });

    [HttpPost("kayit")]
    public async Task<IActionResult> Register(RegisterInput input, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated == true)
            return AfterSignIn(input.ReturnUrl);
        if (!ModelState.IsValid)
            return View(input);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var email = input.Email.Trim();
        var user = new IdentityUser { UserName = email, Email = email };
        var result = await users.CreateAsync(user, input.Password);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Hesap oluşturulamadı. E-postayı ve parola koşullarını kontrol edin.");
            return View(input);
        }

        var roleResult = await users.AddToRoleAsync(user, Roles.Member);
        if (!roleResult.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Üyelik oluşturulamadı. Lütfen tekrar deneyin.");
            return View(input);
        }

        await transaction.CommitAsync(cancellationToken);
        await signIn.SignInAsync(user, isPersistent: false);
        return AfterSignIn(input.ReturnUrl);
    }

    [HttpGet("giris")]
    public IActionResult Login(string? returnUrl) => User.Identity?.IsAuthenticated == true
        ? AfterSignIn(returnUrl)
        : View(new LoginInput { ReturnUrl = returnUrl });

    [HttpPost("giris")]
    public async Task<IActionResult> Login(LoginInput input)
    {
        if (User.Identity?.IsAuthenticated == true)
            return AfterSignIn(input.ReturnUrl);
        if (!ModelState.IsValid)
            return View(input);

        var result = await signIn.PasswordSignInAsync(
            input.Email.Trim(), input.Password, isPersistent: false, lockoutOnFailure: true);
        if (result.Succeeded)
            return AfterSignIn(input.ReturnUrl);

        ModelState.AddModelError(string.Empty, "Giriş yapılamadı. Bilgilerinizi kontrol edin veya daha sonra tekrar deneyin.");
        return View(input);
    }

    [Authorize]
    [HttpPost("cikis")]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet("erisim-engellendi")]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private IActionResult AfterSignIn(string? returnUrl) => Url.IsLocalUrl(returnUrl)
        ? LocalRedirect(returnUrl!)
        : RedirectToAction("Index", "Home");
}
