using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("yonetim/hekimler/{id:int}/hesap")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AdminVeterinarianAccountsController(ClinicDbContext db, UserManager<IdentityUser> users) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
    {
        var veterinarian = await FindAsync(id, cancellationToken);
        if (veterinarian is null)
            return NotFound();

        return View(Page(veterinarian, new VeterinarianAccountInput { Email = veterinarian.User?.Email ?? "" }));
    }

    [HttpPost]
    public async Task<IActionResult> Link(
        [FromRoute] int id, [Bind(Prefix = "Input")] VeterinarianAccountInput input, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var veterinarian = await FindAsync(id, cancellationToken);
        if (veterinarian is null)
            return NotFound();

        if (!ModelState.IsValid)
            return View(nameof(Edit), Page(veterinarian, input));

        var user = await users.FindByEmailAsync(input.Email.Trim());
        if (user is null)
        {
            ModelState.AddModelError("Input.Email", "Bu e-posta adresiyle kayıtlı bir hesap bulunamadı.");
            return View(nameof(Edit), Page(veterinarian, input));
        }

        if (await db.Veterinarians.AnyAsync(item => item.Id != id && item.UserId == user.Id, cancellationToken))
        {
            ModelState.AddModelError("Input.Email", "Bu hesap başka bir hekim profiline bağlı.");
            return View(nameof(Edit), Page(veterinarian, input));
        }

        if (!await users.IsInRoleAsync(user, Roles.Veterinarian))
        {
            var result = await users.AddToRoleAsync(user, Roles.Veterinarian);
            if (!result.Succeeded)
                return AccountChangeFailed(veterinarian, input);
        }

        if (veterinarian.UserId != user.Id && !await RemoveRoleAsync(veterinarian.User))
            return AccountChangeFailed(veterinarian, input);

        veterinarian.User = user;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        TempData["Status"] = "Hekim hesabı bağlandı. Hekim, panele erişmek için yeniden giriş yapabilir.";
        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost("kaldir")]
    public async Task<IActionResult> Unlink([FromRoute] int id, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var veterinarian = await FindAsync(id, cancellationToken);
        if (veterinarian is null)
            return NotFound();

        if (!await RemoveRoleAsync(veterinarian.User))
            return AccountChangeFailed(veterinarian, new VeterinarianAccountInput { Email = veterinarian.User?.Email ?? "" });

        veterinarian.User = null;
        veterinarian.UserId = null;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        TempData["Status"] = "Hekim hesabının bağlantısı kaldırıldı.";
        return RedirectToAction(nameof(Edit), new { id });
    }

    private Task<Veterinarian?> FindAsync(int id, CancellationToken cancellationToken) =>
        db.Veterinarians.Include(item => item.User).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    private async Task<bool> RemoveRoleAsync(IdentityUser? user)
    {
        if (user is null || !await users.IsInRoleAsync(user, Roles.Veterinarian))
            return true;

        return (await users.RemoveFromRoleAsync(user, Roles.Veterinarian)).Succeeded;
    }

    private static VeterinarianAccountPage Page(Veterinarian veterinarian, VeterinarianAccountInput input) =>
        new(veterinarian.Id, veterinarian.Name, veterinarian.User?.Email, input);

    private IActionResult AccountChangeFailed(Veterinarian veterinarian, VeterinarianAccountInput input)
    {
        ModelState.AddModelError(string.Empty, "Hekim hesabı güncellenemedi. Lütfen tekrar deneyin.");
        return View(nameof(Edit), Page(veterinarian, input));
    }
}
