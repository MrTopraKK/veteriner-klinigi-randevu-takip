using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("yonetim/randevular")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AdminAppointmentsController(ClinicDbContext db, AppointmentWorkflow workflow) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var pending = await db.Appointments.AsNoTracking()
            .Where(item => item.Status == AppointmentStatus.Pending)
            .OrderBy(item => item.Date).ThenBy(item => item.StartsAt).ThenBy(item => item.Id)
            .Select(item => new PendingAppointmentRow(item.Id, item.Pet.Name, item.Pet.Owner.Email,
                item.ServiceName, item.Veterinarian.Name, item.Date, item.StartsAt, item.EndsAt))
            .ToListAsync(cancellationToken);
        return View(pending);
    }

    [HttpPost("{id:int}/onayla")]
    public Task<IActionResult> Approve(int id, CancellationToken cancellationToken) =>
        ReviewAsync(id, true, "Randevu onaylandı.", cancellationToken);

    [HttpPost("{id:int}/reddet")]
    public Task<IActionResult> Reject(int id, CancellationToken cancellationToken) =>
        ReviewAsync(id, false, "Randevu reddedildi.", cancellationToken);

    private async Task<IActionResult> ReviewAsync(
        int id, bool approve, string message, CancellationToken cancellationToken)
    {
        var result = await workflow.ReviewAsAdminAsync(id, approve, cancellationToken);
        if (result == AppointmentTransition.NotFound)
            return NotFound();

        if (result == AppointmentTransition.Updated)
            TempData["Status"] = message;
        else
            TempData["ReviewNotice"] = "Bu randevu daha önce değerlendirildi. Güncel liste gösteriliyor.";

        return RedirectToAction(nameof(Index));
    }
}
