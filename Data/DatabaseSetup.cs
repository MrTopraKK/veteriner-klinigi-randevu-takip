using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public static class DatabaseSetup
{
    public static async Task InitializeAsync(
        IServiceProvider services, IWebHostEnvironment environment, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        await db.Database.MigrateAsync();

        await using var transaction = await db.Database.BeginTransactionAsync();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { Roles.Admin, Roles.Veterinarian, Roles.Member })
        {
            if (!await roles.RoleExistsAsync(role))
                Check(await roles.CreateAsync(new IdentityRole(role)));
        }

        var email = configuration["SeedAdmin:Email"]?.Trim();
        var password = configuration["SeedAdmin:Password"];
        if (environment.IsDevelopment() && (!string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(password)))
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                throw new InvalidOperationException("Yönetici oluşturmak için e-posta ve parola birlikte verilmelidir.");

            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var user = await users.FindByEmailAsync(email);
            if (user is null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                // Apply the course's evaluation password only to the local course administrator.
                if (password == "sau" && email.EndsWith("@sakarya.edu.tr", StringComparison.OrdinalIgnoreCase))
                {
                    user.PasswordHash = users.PasswordHasher.HashPassword(user, password);
                    Check(await users.CreateAsync(user));
                }
                else
                {
                    Check(await users.CreateAsync(user, password));
                }

                Check(await users.AddToRoleAsync(user, Roles.Admin));
            }
            else if (!await users.IsInRoleAsync(user, Roles.Admin))
            {
                throw new InvalidOperationException("Yönetici için daha önce üye olarak kaydedilmemiş bir e-posta kullanın.");
            }
        }

        await transaction.CommitAsync();
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
    }
}
