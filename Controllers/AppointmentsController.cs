using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Member)]
[Route("randevular")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AppointmentsController(
    AppointmentScheduler scheduler, ClinicDbContext db, UserManager<IdentityUser> users, PetProfiles petProfiles,
    ClinicCatalog catalog) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var appointments = await scheduler.OwnedBy(OwnerId).AsNoTracking()
            .OrderByDescending(item => item.Id)
            .Select(item => new MemberAppointmentRow(item.Id, item.Pet.Name, item.ServiceName,
                item.Veterinarian.Name, item.Date, item.StartsAt, item.Status))
            .ToListAsync(cancellationToken);
        return View(appointments);
    }

    [HttpGet("yeni")]
    public async Task<IActionResult> New([FromQuery] BookingSelection selection, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ReturnToSearch(selection, "Bir hizmet, tarih ve saat seçin.");

        return await BookingFormAsync(selection, new PetInput(), cancellationToken);
    }

    [HttpPost("yeni")]
    public async Task<IActionResult> Create(
        [Bind(Prefix = "Selection")] BookingSelection selection, int petId, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return ReturnToSearch(selection, "Randevu seçiminizi yeniden yapın.");

        var ownerId = users.GetUserId(User)!;
        if (!await db.Pets.AnyAsync(item => item.Id == petId && item.OwnerId == ownerId && !item.IsArchived, cancellationToken))
        {
            ModelState.AddModelError(string.Empty, "Kendi kayıtlı hayvanlarınızdan birini seçin.");
            return await BookingFormAsync(selection, new PetInput(), cancellationToken);
        }

        var appointment = await scheduler.BookAsync(selection, petId, ownerId, cancellationToken);
        return appointment is null
            ? ReturnToSearch(selection, "Bu saat artık uygun değil. Lütfen yeni bir saat seçin.")
            : RedirectToAction(nameof(Details), new { id = appointment.Id });
    }

    [HttpPost("hayvan-ekle")]
    public async Task<IActionResult> AddPet(
        [Bind(Prefix = "Selection")] BookingSelection selection, [Bind(Prefix = "Pet")] PetInput pet,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return await BookingFormAsync(selection, pet, cancellationToken);

        if (await scheduler.FindSlotAsync(selection, cancellationToken) is null)
            return ReturnToSearch(selection, "Bu saat artık uygun değil. Lütfen yeni bir saat seçin.");

        await petProfiles.CreateAsync(users.GetUserId(User)!, pet, cancellationToken);
        return RedirectToAction(nameof(New), new
        {
            selection.ServiceId,
            date = selection.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            selection.Slot
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var appointment = await FindOwnedAsync(id, cancellationToken);
        return appointment is null ? NotFound() : View(new MemberAppointmentDetails(appointment, scheduler.CanChange(appointment)));
    }

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit([FromRoute] int id, [Bind(Prefix = "Search")] AvailabilityInput search,
        bool ara, CancellationToken cancellationToken)
    {
        var appointment = await FindOwnedAsync(id, cancellationToken);
        if (appointment is null)
            return NotFound();
        if (!scheduler.CanChange(appointment))
            return ChangeUnavailable(id);

        if (!ara)
        {
            ModelState.Clear();
            search.ServiceId = appointment.ClinicServiceId;
            search.Date = appointment.Date;
        }

        var selection = new BookingSelection
        {
            ServiceId = search.ServiceId.GetValueOrDefault(),
            Date = search.Date.GetValueOrDefault(),
            Slot = !ara ? FormattableString.Invariant($"{appointment.VeterinarianId}-{appointment.StartsAt:HH:mm}") : ""
        };
        var input = new AppointmentEditInput { PetId = appointment.PetId, Status = appointment.Status, Selection = selection };
        return await EditFormAsync(appointment, search, input, cancellationToken);
    }

    [HttpPost("{id:int}/duzenle")]
    public async Task<IActionResult> SaveEdit([FromRoute] int id, [Bind(Prefix = "Input")] AppointmentEditInput input,
        CancellationToken cancellationToken)
    {
        var appointment = await FindOwnedAsync(id, cancellationToken);
        if (appointment is null)
            return NotFound();
        if (appointment.Status != input.Status || !scheduler.CanChange(appointment))
            return ChangeUnavailable(id);

        if (ModelState.IsValid)
        {
            var result = await scheduler.RescheduleAsync(id, OwnerId, input, cancellationToken);
            switch (result)
            {
                case MemberAppointmentChange.NotFound:
                    return NotFound();
                case MemberAppointmentChange.CannotChange:
                    return ChangeUnavailable(id);
                case MemberAppointmentChange.Updated:
                    TempData["Status"] = "Randevu bilgileri kaydedildi.";
                    return RedirectToAction(nameof(Details), new { id });
                case MemberAppointmentChange.PetUnavailable:
                    ModelState.AddModelError("Input.PetId", "Kendi aktif hayvanlarınızdan birini seçin.");
                    break;
                case MemberAppointmentChange.SlotUnavailable:
                    ModelState.AddModelError("Input.Selection.Slot", "Bu saat artık uygun değil. Yeni bir saat seçin.");
                    break;
            }
        }

        return await EditFormAsync(appointment,
            new AvailabilityInput { ServiceId = input.Selection.ServiceId, Date = input.Selection.Date }, input,
            cancellationToken);
    }

    [HttpGet("{id:int}/sil")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var appointment = await FindOwnedAsync(id, cancellationToken);
        if (appointment is null)
            return NotFound();
        return scheduler.CanChange(appointment) ? View(appointment) : ChangeUnavailable(id);
    }

    [HttpPost("{id:int}/sil")]
    [ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, AppointmentStatus? expectedStatus,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || expectedStatus is null)
            return BadRequest();

        var result = await scheduler.RemoveAsync(id, OwnerId, expectedStatus.Value, cancellationToken);
        switch (result)
        {
            case MemberAppointmentChange.NotFound:
                return NotFound();
            case MemberAppointmentChange.Deleted:
                TempData["Status"] = "Bekleyen randevu silindi.";
                return RedirectToAction(nameof(Index));
            case MemberAppointmentChange.Cancelled:
                TempData["Status"] = "Randevu iptal edildi.";
                return RedirectToAction(nameof(Details), new { id });
            default:
                return ChangeUnavailable(id);
        }
    }

    private string OwnerId => users.GetUserId(User)!;

    private Task<Appointment?> FindOwnedAsync(int id, CancellationToken cancellationToken) =>
        scheduler.OwnedBy(OwnerId).AsNoTracking().Include(item => item.Pet).Include(item => item.Veterinarian)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    private IActionResult ChangeUnavailable(int id)
    {
        TempData["Notice"] = "Randevu artık bu işlem için uygun değil. Güncel durumu kontrol edin.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<IActionResult> EditFormAsync(Appointment appointment, AvailabilityInput search,
        AppointmentEditInput input, CancellationToken cancellationToken)
    {
        var today = scheduler.Today;
        AvailabilityDto? availability = null;
        if (search.Date is DateOnly date && date < today)
            ModelState.AddModelError("Search.Date", "Bugün veya sonraki bir gün seçin.");
        else if (search.ServiceId is > 0 && search.Date is DateOnly requestedDate)
        {
            availability = await scheduler.FindForEditAsync(appointment, search.ServiceId.Value, requestedDate, cancellationToken);
            if (availability is null)
                ModelState.AddModelError("Search.ServiceId", "Mevcut hizmetlerden birini seçin.");
        }

        return View(nameof(Edit), new AppointmentEditPage(appointment, search, input, today,
            await catalog.ListAsync(null, cancellationToken),
            await petProfiles.ListAsync(OwnerId, archived: false, cancellationToken), availability));
    }

    private async Task<IActionResult> BookingFormAsync(
        BookingSelection selection, PetInput pet, CancellationToken cancellationToken)
    {
        var slot = await scheduler.FindSlotAsync(selection, cancellationToken);
        if (slot is null)
            return ReturnToSearch(selection, "Bu saat artık uygun değil. Lütfen yeni bir saat seçin.");

        var pets = await petProfiles.ListAsync(users.GetUserId(User)!, archived: false, cancellationToken);
        return View(nameof(New), new BookingPage(
            selection, slot.Service, slot.Veterinarian, slot.StartsAt, pets, pet, scheduler.Today));
    }

    private IActionResult ReturnToSearch(BookingSelection selection, string message)
    {
        TempData["AvailabilityMessage"] = message;
        var route = new RouteValueDictionary();
        if (selection.ServiceId > 0 && selection.Date >= scheduler.Today)
        {
            route["ara"] = true;
            route["Search.ServiceId"] = selection.ServiceId;
            route["Search.Date"] = selection.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
        return RedirectToAction("Index", "Home", route, "randevu");
    }
}
