using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public enum AppointmentTransition
{
    Updated,
    NotFound,
    InvalidStatus
}

public sealed class AppointmentWorkflow(ClinicDbContext db)
{
    public IQueryable<Appointment> AssignedTo(string userId) =>
        db.Appointments.Where(item => item.Veterinarian.UserId == userId);

    public Task<AppointmentTransition> ReviewAsAdminAsync(
        int id, bool approve, CancellationToken cancellationToken) =>
        ReviewAsync(db.Appointments, id, approve, cancellationToken);

    public Task<AppointmentTransition> ReviewAsVeterinarianAsync(
        int id, string userId, bool approve, CancellationToken cancellationToken) =>
        ReviewAsync(AssignedTo(userId), id, approve, cancellationToken);

    public Task<AppointmentTransition> CompleteAsVeterinarianAsync(
        int id, string userId, CancellationToken cancellationToken) =>
        TransitionAsync(AssignedTo(userId), id, AppointmentStatus.Approved, AppointmentStatus.Completed,
            cancellationToken);

    public async Task<AppointmentTransition> SaveNoteAsync(
        int id, string userId, string content, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var appointment = await AssignedTo(userId).Include(item => item.ExaminationNote)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (appointment is null)
            return AppointmentTransition.NotFound;

        if (appointment.Status != AppointmentStatus.Completed)
            return AppointmentTransition.InvalidStatus;

        if (appointment.ExaminationNote is null)
            appointment.ExaminationNote = new ExaminationNote { AppointmentId = id, Content = content };
        else
            appointment.ExaminationNote.Content = content;

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return AppointmentTransition.Updated;
    }

    private static Task<AppointmentTransition> ReviewAsync(
        IQueryable<Appointment> appointments, int id, bool approve, CancellationToken cancellationToken) =>
        TransitionAsync(appointments, id, AppointmentStatus.Pending,
            approve ? AppointmentStatus.Approved : AppointmentStatus.Rejected, cancellationToken);

    private static async Task<AppointmentTransition> TransitionAsync(
        IQueryable<Appointment> appointments, int id, AppointmentStatus expected, AppointmentStatus next,
        CancellationToken cancellationToken)
    {
        var target = appointments.Where(item => item.Id == id);
        var affected = await target.Where(item => item.Status == expected)
            .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.Status, next), cancellationToken);
        if (affected == 1)
            return AppointmentTransition.Updated;

        return await target.AnyAsync(cancellationToken)
            ? AppointmentTransition.InvalidStatus
            : AppointmentTransition.NotFound;
    }
}
