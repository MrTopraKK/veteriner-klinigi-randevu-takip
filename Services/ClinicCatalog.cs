using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public sealed class ClinicCatalog(ClinicDbContext db)
{
    public Task<List<ClinicServiceDto>> ListAsync(int? maxMinutes, CancellationToken cancellationToken)
    {
        var query = db.ClinicServices.AsNoTracking();
        if (maxMinutes.HasValue)
            query = query.Where(item => item.DurationMinutes <= maxMinutes.Value);

        return ToDtos(query.OrderBy(item => item.Name)).ToListAsync(cancellationToken);
    }

    public Task<ClinicServiceDto?> FindAsync(int id, CancellationToken cancellationToken) =>
        ToDtos(db.ClinicServices.AsNoTracking().Where(item => item.Id == id))
            .SingleOrDefaultAsync(cancellationToken);

    public Task<List<ClinicHour>> GetWorkingHoursAsync(CancellationToken cancellationToken) =>
        db.ClinicHours.AsNoTracking().OrderBy(item => item.Day).ToListAsync(cancellationToken);

    public async Task SaveWorkingHoursAsync(ClinicHoursInput input, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var existing = await db.ClinicHours.ToDictionaryAsync(item => item.Day, cancellationToken);

        foreach (var (day, hours) in ClinicHoursInput.Week.Zip(input.Days))
        {
            var found = existing.TryGetValue(day, out var row);
            if (hours.Closed)
            {
                if (found)
                    db.ClinicHours.Remove(row!);
                continue;
            }

            row ??= new ClinicHour { Day = day };
            row.OpensAt = hours.OpeningTime!.Value;
            row.ClosesAt = hours.ClosingTime!.Value;
            if (!found)
                db.ClinicHours.Add(row);
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task CreateAsync(ClinicServiceInput input, CancellationToken cancellationToken)
    {
        db.ClinicServices.Add(new ClinicService
        {
            Name = input.Name.Trim(),
            Description = input.Description.Trim(),
            DurationMinutes = input.DurationMinutes,
            FeeInKurus = input.FeeInKurus()
        });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(int id, ClinicServiceInput input, CancellationToken cancellationToken)
    {
        var name = input.Name.Trim();
        var description = input.Description.Trim();
        var fee = input.FeeInKurus();
        return await db.ClinicServices.Where(item => item.Id == id).ExecuteUpdateAsync(setters => setters
            .SetProperty(item => item.Name, name)
            .SetProperty(item => item.Description, description)
            .SetProperty(item => item.DurationMinutes, input.DurationMinutes)
            .SetProperty(item => item.FeeInKurus, fee), cancellationToken) == 1;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        await db.ClinicServices.Where(item => item.Id == id).ExecuteDeleteAsync(cancellationToken) == 1;

    private static IQueryable<ClinicServiceDto> ToDtos(IQueryable<ClinicService> query) =>
        query.Select(item => new ClinicServiceDto(
            item.Id, item.Name, item.Description, item.DurationMinutes, item.FeeInKurus / 100m));
}
