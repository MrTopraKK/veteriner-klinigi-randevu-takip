using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api/mcp/token")]
[AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class McpTokenController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : ControllerBase
{
    // This JSON endpoint checks credentials directly and issues a token only in the response body.
    [HttpPost]
    [Consumes("application/json")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Create(McpTokenInput input)
    {
        var user = await users.FindByEmailAsync(input.Email.Trim());
        if (user is null || !await users.IsInRoleAsync(user, Roles.Member) || await users.GetTwoFactorEnabledAsync(user))
            return Unauthorized();

        var result = await signIn.CheckPasswordSignInAsync(user, input.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
            return Unauthorized();

        return SignIn(await signIn.CreateUserPrincipalAsync(user), IdentityConstants.BearerScheme);
    }
}

public sealed class McpTokenInput
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}
