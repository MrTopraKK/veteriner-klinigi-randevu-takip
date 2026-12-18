using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Veterinarian)]
[Route("hekim/randevular")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class VeterinarianAppointmentsController(
    ClinicDbContext db, UserManager<IdentityUser> users, AppointmentWorkflow workflow) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (users.GetUserId(User) is not { } userId)
            return Forbid();

        var name = await db.Veterinarians.Where(item => item.UserId == userId)
            .Select(item => item.Name).SingleOrDefaultAsync(cancellationToken);
        if (name is null)
            return Forbid();

        var appointments = await workflow.AssignedTo(userId).AsNoTracking().Include(item => item.Pet)
            .OrderBy(item => item.Date).ThenBy(item => item.StartsAt).ThenBy(item => item.Id)
            .ToListAsync(cancellationToken);
        return View(new VeterinarianAppointmentsPage(name, appointments));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken cancellationToken)
    {
        if (users.GetUserId(User) is not { } userId)
            return Forbid();

        var appointment = await FindAsync(id, userId, cancellationToken);
        if (appointment is null)
            return NotFound();

        return View(new VeterinarianAppointmentPage(appointment,
            new ExaminationNoteInput { Content = appointment.ExaminationNote?.Content ?? "" }));
    }

    [HttpPost("{id:int}/onayla")]
    public Task<IActionResult> Approve([FromRoute] int id, CancellationToken cancellationToken) =>
        ReviewAsync(id, true, cancellationToken);

    [HttpPost("{id:int}/reddet")]
    public Task<IActionResult> Reject([FromRoute] int id, CancellationToken cancellationToken) =>
        ReviewAsync(id, false, cancellationToken);

    [HttpPost("{id:int}/tamamla")]
    public async Task<IActionResult> Complete([FromRoute] int id, CancellationToken cancellationToken)
    {
        if (users.GetUserId(User) is not { } userId)
            return Forbid();

        var result = await workflow.CompleteAsVeterinarianAsync(id, userId, cancellationToken);
        return AfterChange(id, result, "Randevu tamamlandı.", "Yalnızca onaylanmış bir randevu tamamlanabilir.");
    }

    [HttpPost("{id:int}/muayene-notu")]
    public async Task<IActionResult> SaveNote([FromRoute] int id, [Bind(Prefix = "Note")] ExaminationNoteInput input,
        CancellationToken cancellationToken)
    {
        if (users.GetUserId(User) is not { } userId)
            return Forbid();

        if (!ModelState.IsValid)
        {
            var appointment = await FindAsync(id, userId, cancellationToken);
            if (appointment is null)
                return NotFound();

            if (appointment.Status != AppointmentStatus.Completed)
                return AfterChange(id, AppointmentTransition.InvalidStatus, "", NoteStatusNotice);

            return View(nameof(Details), new VeterinarianAppointmentPage(appointment, input));
        }

        var result = await workflow.SaveNoteAsync(id, userId, input.Content.Trim(), cancellationToken);
        return AfterChange(id, result, "Muayene notu kaydedildi.", NoteStatusNotice);
    }

    private const string NoteStatusNotice = "Muayene notu yalnızca tamamlanmış randevuya eklenebilir.";

    private Task<Appointment?> FindAsync(int id, string userId, CancellationToken cancellationToken) =>
        workflow.AssignedTo(userId).AsNoTracking().Include(item => item.Pet).ThenInclude(item => item.Owner)
            .Include(item => item.ExaminationNote).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    private async Task<IActionResult> ReviewAsync(int id, bool approve, CancellationToken cancellationToken)
    {
        if (users.GetUserId(User) is not { } userId)
            return Forbid();

        var result = await workflow.ReviewAsVeterinarianAsync(id, userId, approve, cancellationToken);
        return AfterChange(id, result, approve ? "Randevu onaylandı." : "Randevu reddedildi.",
            "Bu randevu daha önce değerlendirildi.");
    }

    private IActionResult AfterChange(int id, AppointmentTransition result, string success, string notice)
    {
        if (result == AppointmentTransition.NotFound)
            return NotFound();

        if (result == AppointmentTransition.Updated)
            TempData["Status"] = success;
        else
            TempData["Notice"] = notice;

        return RedirectToAction(nameof(Details), new { id });
    }
}
