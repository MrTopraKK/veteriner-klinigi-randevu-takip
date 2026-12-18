using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public sealed record BookableSlot(ClinicServiceDto Service, VeterinarianSlotsDto Veterinarian, TimeOnly StartsAt);

public enum MemberAppointmentChange
{
    Updated,
    Deleted,
    Cancelled,
    NotFound,
    CannotChange,
    PetUnavailable,
    SlotUnavailable
}

public sealed class AppointmentScheduler(ClinicDbContext db, ClinicCatalog catalog, TimeProvider clock)
{
    private static readonly TimeSpan SlotInterval = TimeSpan.FromMinutes(30);

    private DateTime ClinicNow => ClinicTime.Now(clock);
    public DateOnly Today => ClinicTime.Today(clock);

    public async Task<IReadOnlyList<VeterinarianOption>> VeterinariansAsync(CancellationToken cancellationToken) =>
        await db.Veterinarians.AsNoTracking().Where(item => !item.IsArchived).OrderBy(item => item.Name)
            .Select(item => new VeterinarianOption(item.Id, item.Name)).ToListAsync(cancellationToken);

    public async Task<AvailabilityDto?> FindAsync(
        int serviceId, DateOnly date, int? veterinarianId, CancellationToken cancellationToken)
    {
        var service = await catalog.FindAsync(serviceId, cancellationToken);
        return service is null ? null : await FindSlotsAsync(service, date, veterinarianId, null, cancellationToken);
    }

    public async Task<AvailabilityDto?> FindForEditAsync(
        Appointment appointment, int serviceId, DateOnly date, CancellationToken cancellationToken)
    {
        var service = appointment.ClinicServiceId == serviceId
            ? new ClinicServiceDto(serviceId, appointment.ServiceName, "", appointment.DurationMinutes,
                appointment.FeeInKurus / 100m)
            : await catalog.FindAsync(serviceId, cancellationToken);
        return service is null ? null : await FindSlotsAsync(service, date, null, appointment.Id, cancellationToken);
    }

    private async Task<AvailabilityDto> FindSlotsAsync(ClinicServiceDto service, DateOnly date, int? veterinarianId,
        int? excludeAppointmentId, CancellationToken cancellationToken)
    {

        var now = ClinicNow;
        if (date < DateOnly.FromDateTime(now))
            return new AvailabilityDto(date, service, []);

        var clinicHours = await db.ClinicHours.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Day == date.DayOfWeek, cancellationToken);
        if (clinicHours is null)
            return new AvailabilityDto(date, service, []);

        var windows = db.VeterinarianHours.AsNoTracking().Where(item => item.Day == date.DayOfWeek && !item.Veterinarian.IsArchived &&
            item.Veterinarian.Services.Any(offered => offered.ClinicServiceId == service.Id));
        if (veterinarianId is int id)
            windows = windows.Where(item => item.VeterinarianId == id);

        var workingHours = await windows
            .Select(item => new { item.VeterinarianId, item.Veterinarian.Name, item.StartsAt, item.EndsAt })
            .ToListAsync(cancellationToken);
        if (workingHours.Count == 0)
            return new AvailabilityDto(date, service, []);

        var doctorIds = workingHours.Select(item => item.VeterinarianId).Distinct().ToArray();
        var appointments = await db.Appointments.AsNoTracking()
            .Where(item => item.Date == date && doctorIds.Contains(item.VeterinarianId) &&
                item.Id != excludeAppointmentId &&
                item.Status != AppointmentStatus.Rejected && item.Status != AppointmentStatus.Cancelled)
            .Select(item => new { item.VeterinarianId, item.StartsAt, item.EndsAt })
            .ToListAsync(cancellationToken);
        var occupied = appointments.ToLookup(item => item.VeterinarianId);

        var duration = TimeSpan.FromMinutes(service.SureDakika);
        var result = new List<VeterinarianSlotsDto>();
        foreach (var veterinarian in workingHours.GroupBy(item => new { item.VeterinarianId, item.Name })
            .OrderBy(group => group.Key.Name, StringComparer.CurrentCulture))
        {
            var slots = new SortedSet<TimeOnly>();
            var windowsWithinClinic = MergeWorkingHours(
                veterinarian.Select(window => (window.StartsAt, window.EndsAt)), clinicHours);
            foreach (var (opens, closes) in windowsWithinClinic)
            {
                for (var slot = opens.ToTimeSpan(); slot + duration <= closes.ToTimeSpan(); slot += SlotInterval)
                {
                    var start = TimeOnly.FromTimeSpan(slot);
                    var end = TimeOnly.FromTimeSpan(slot + duration);
                    if (date.ToDateTime(start) > now &&
                        !occupied[veterinarian.Key.VeterinarianId].Any(item => item.StartsAt < end && item.EndsAt > start))
                    {
                        slots.Add(start);
                    }
                }
            }

            if (slots.Count > 0)
                result.Add(new VeterinarianSlotsDto(veterinarian.Key.VeterinarianId, veterinarian.Key.Name, slots.ToArray()));
        }

        return new AvailabilityDto(date, service, result);
    }

    private static List<(TimeOnly Opens, TimeOnly Closes)> MergeWorkingHours(
        IEnumerable<(TimeOnly StartsAt, TimeOnly EndsAt)> windows, ClinicHour clinicHours)
    {
        var merged = new List<(TimeOnly Opens, TimeOnly Closes)>();
        foreach (var window in windows.OrderBy(window => window.StartsAt))
        {
            var open = window.StartsAt > clinicHours.OpensAt ? window.StartsAt : clinicHours.OpensAt;
            var close = window.EndsAt < clinicHours.ClosesAt ? window.EndsAt : clinicHours.ClosesAt;
            if (open >= close)
                continue;

            if (merged.Count == 0 || open > merged[^1].Closes)
                merged.Add((open, close));
            else if (close > merged[^1].Closes)
                merged[^1] = (merged[^1].Opens, close);
        }
        return merged;
    }

    public async Task<BookableSlot?> FindSlotAsync(BookingSelection selection, CancellationToken cancellationToken)
    {
        if (!selection.TryReadSlot(out var veterinarianId, out var time))
            return null;

        var availability = await FindAsync(selection.ServiceId, selection.Date, veterinarianId, cancellationToken);
        var veterinarian = availability?.Hekimler.SingleOrDefault(item => item.Saatler.Contains(time));
        return veterinarian is null ? null : new BookableSlot(availability!.Hizmet, veterinarian, time);
    }

    public async Task<Appointment?> BookAsync(
        BookingSelection selection, int petId, string ownerId, CancellationToken cancellationToken)
    {
        // SQLite takes the write lock before the availability read to serialize competing bookings.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        if (!await HasActivePetAsync(petId, ownerId, cancellationToken))
            return null;

        var slot = await FindSlotAsync(selection, cancellationToken);
        if (slot is null)
            return null;

        var appointment = new Appointment
        {
            PetId = petId,
            VeterinarianId = slot.Veterinarian.HekimId,
            ClinicServiceId = slot.Service.Id,
            ServiceName = slot.Service.Ad,
            DurationMinutes = slot.Service.SureDakika,
            FeeInKurus = (int)(slot.Service.Ucret * 100),
            Date = selection.Date,
            StartsAt = slot.StartsAt,
            EndsAt = slot.StartsAt.AddMinutes(slot.Service.SureDakika),
            Status = AppointmentStatus.Pending
        };
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return appointment;
    }

    public IQueryable<Appointment> OwnedBy(string ownerId) =>
        db.Appointments.Where(item => item.Pet.OwnerId == ownerId);

    public bool CanChange(Appointment appointment) =>
        appointment.Status is AppointmentStatus.Pending or AppointmentStatus.Approved &&
        appointment.Date.ToDateTime(appointment.StartsAt) > ClinicNow;

    public async Task<MemberAppointmentChange> RescheduleAsync(
        int id, string ownerId, AppointmentEditInput input, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var appointment = await OwnedBy(ownerId).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (appointment is null)
            return MemberAppointmentChange.NotFound;
        if (appointment.Status != input.Status || !CanChange(appointment))
            return MemberAppointmentChange.CannotChange;
        if (!await HasActivePetAsync(input.PetId, ownerId, cancellationToken))
            return MemberAppointmentChange.PetUnavailable;

        var selection = input.Selection;
        if (!selection.TryReadSlot(out var veterinarianId, out var time))
            return MemberAppointmentChange.SlotUnavailable;

        if (appointment.ClinicServiceId == selection.ServiceId && appointment.PetId == input.PetId &&
            appointment.VeterinarianId == veterinarianId && appointment.Date == selection.Date &&
            appointment.StartsAt == time)
            return MemberAppointmentChange.Updated;

        var availability = await FindForEditAsync(appointment, selection.ServiceId, selection.Date, cancellationToken);
        if (availability is null || !availability.Hekimler.Any(item =>
            item.HekimId == veterinarianId && item.Saatler.Contains(time)))
            return MemberAppointmentChange.SlotUnavailable;

        appointment.PetId = input.PetId;
        appointment.VeterinarianId = veterinarianId;
        appointment.ClinicServiceId = availability.Hizmet.Id;
        appointment.ServiceName = availability.Hizmet.Ad;
        appointment.DurationMinutes = availability.Hizmet.SureDakika;
        appointment.FeeInKurus = (int)(availability.Hizmet.Ucret * 100m);
        appointment.Date = selection.Date;
        appointment.StartsAt = time;
        appointment.EndsAt = time.AddMinutes(appointment.DurationMinutes);
        appointment.Status = AppointmentStatus.Pending;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return MemberAppointmentChange.Updated;
    }

    public async Task<MemberAppointmentChange> RemoveAsync(
        int id, string ownerId, AppointmentStatus expectedStatus, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var appointment = await OwnedBy(ownerId).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (appointment is null)
            return MemberAppointmentChange.NotFound;
        if (appointment.Status != expectedStatus || !CanChange(appointment))
            return MemberAppointmentChange.CannotChange;

        var delete = appointment.Status == AppointmentStatus.Pending;
        if (delete)
            db.Appointments.Remove(appointment);
        else
            appointment.Status = AppointmentStatus.Cancelled;

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return delete ? MemberAppointmentChange.Deleted : MemberAppointmentChange.Cancelled;
    }

    private Task<bool> HasActivePetAsync(int petId, string ownerId, CancellationToken cancellationToken) =>
        db.Pets.AnyAsync(item => item.Id == petId && item.OwnerId == ownerId && !item.IsArchived, cancellationToken);
}
