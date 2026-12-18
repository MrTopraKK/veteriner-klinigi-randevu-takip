using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public enum VeterinarianSaveResult
{
    Saved,
    NotFound,
    ServiceUnavailable
}

public enum VeterinarianRemovalResult
{
    Deleted,
    Archived,
    NotFound,
    AccountUpdateFailed
}

public sealed class VeterinarianDirectory(ClinicDbContext db, UserManager<IdentityUser> users)
{
    public Task<List<VeterinarianSummary>> ListAsync(CancellationToken cancellationToken) =>
        db.Veterinarians.AsNoTracking().OrderBy(item => item.IsArchived).ThenBy(item => item.Name)
            .Select(item => new VeterinarianSummary(item.Id, item.Name,
                item.Specialties.OrderBy(specialty => specialty.Name).Select(specialty => specialty.Name).ToList(),
                item.Services.Count, item.Hours.Count, item.IsArchived))
            .ToListAsync(cancellationToken);

    public Task<VeterinarianRemoval?> FindForRemovalAsync(int id, CancellationToken cancellationToken) =>
        db.Veterinarians.AsNoTracking().Where(item => item.Id == id && !item.IsArchived)
            .Select(item => new VeterinarianRemoval(item.Id, item.Name,
                db.Appointments.Any(appointment => appointment.VeterinarianId == item.Id)))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<VeterinarianRemovalResult> RemoveAsync(int id, CancellationToken cancellationToken)
    {
        // Booking uses the same SQLite write lock before checking availability.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var veterinarian = await db.Veterinarians.Include(item => item.User)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (veterinarian is null)
            return VeterinarianRemovalResult.NotFound;

        if (veterinarian.IsArchived)
            return VeterinarianRemovalResult.Archived;

        var hasAppointments = await db.Appointments.AnyAsync(item => item.VeterinarianId == id, cancellationToken);
        if (hasAppointments)
        {
            veterinarian.IsArchived = true;
        }
        else
        {
            if (veterinarian.User is { } user && await users.IsInRoleAsync(user, Roles.Veterinarian))
            {
                var result = await users.RemoveFromRoleAsync(user, Roles.Veterinarian);
                if (!result.Succeeded)
                    return VeterinarianRemovalResult.AccountUpdateFailed;
            }
            db.Veterinarians.Remove(veterinarian);
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return hasAppointments ? VeterinarianRemovalResult.Archived : VeterinarianRemovalResult.Deleted;
    }

    public async Task<VeterinarianInput?> FindAsync(int id, CancellationToken cancellationToken)
    {
        var veterinarian = await db.Veterinarians.AsNoTracking()
            .Include(item => item.Services).Include(item => item.Specialties).Include(item => item.Hours)
            .AsSingleQuery().SingleOrDefaultAsync(item => item.Id == id && !item.IsArchived, cancellationToken);
        if (veterinarian is null)
            return null;

        return new VeterinarianInput
        {
            Name = veterinarian.Name,
            SpecialtyNames = string.Join('\n', veterinarian.Specialties.Select(item => item.Name).Order()),
            ServiceIds = veterinarian.Services.Select(item => item.ClinicServiceId).ToList(),
            Hours = veterinarian.Hours.OrderBy(item => ((int)item.Day + 6) % 7).ThenBy(item => item.StartsAt)
                .Select(item => new VeterinarianHourInput
                {
                    Day = item.Day,
                    StartsAt = item.StartsAt.ToString("HH:mm", CultureInfo.InvariantCulture),
                    EndsAt = item.EndsAt.ToString("HH:mm", CultureInfo.InvariantCulture)
                }).ToList()
        };
    }

    public async Task<VeterinarianSaveResult> SaveAsync(
        int? id, VeterinarianInput input, CancellationToken cancellationToken)
    {
        var serviceIds = input.ServiceIds.Distinct().ToArray();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var veterinarian = id is int existingId
            ? await db.Veterinarians.SingleOrDefaultAsync(item => item.Id == existingId && !item.IsArchived, cancellationToken)
            : new Veterinarian { Name = input.Name.Trim() };
        if (veterinarian is null)
            return VeterinarianSaveResult.NotFound;

        var matchingServices = await db.ClinicServices.CountAsync(item => serviceIds.Contains(item.Id), cancellationToken);
        if (matchingServices != serviceIds.Length)
            return VeterinarianSaveResult.ServiceUnavailable;

        if (id is int updatedId)
        {
            veterinarian.Name = input.Name.Trim();
            await db.VeterinarianServices.Where(item => item.VeterinarianId == updatedId).ExecuteDeleteAsync(cancellationToken);
            await db.VeterinarianSpecialties.Where(item => item.VeterinarianId == updatedId).ExecuteDeleteAsync(cancellationToken);
            await db.VeterinarianHours.Where(item => item.VeterinarianId == updatedId).ExecuteDeleteAsync(cancellationToken);
        }
        else
        {
            db.Veterinarians.Add(veterinarian);
        }

        db.VeterinarianServices.AddRange(serviceIds.Select(serviceId =>
            new VeterinarianService { Veterinarian = veterinarian, ClinicServiceId = serviceId }));
        db.VeterinarianSpecialties.AddRange(input.ReadSpecialties().Select(name =>
            new VeterinarianSpecialty { Veterinarian = veterinarian, Name = name }));
        db.VeterinarianHours.AddRange(input.Hours.Select(hour => new VeterinarianHour
        {
            Veterinarian = veterinarian,
            Day = hour.Day!.Value,
            StartsAt = TimeOnly.ParseExact(hour.StartsAt, "HH:mm", CultureInfo.InvariantCulture),
            EndsAt = TimeOnly.ParseExact(hour.EndsAt, "HH:mm", CultureInfo.InvariantCulture)
        }));

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return VeterinarianSaveResult.Saved;
    }
}
