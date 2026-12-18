using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

public sealed class HomeController(ClinicCatalog catalog, AppointmentScheduler scheduler) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index(
        [Bind(Prefix = "Search")] AvailabilityInput search, bool ara, CancellationToken cancellationToken)
    {
        if (!ara)
            ModelState.Clear();

        var today = scheduler.Today;
        AvailabilityDto? availability = null;
        if (ara && ModelState.IsValid)
        {
            if (search.Date!.Value < today)
            {
                ModelState.AddModelError("Search.Date", "Bugün veya sonraki bir gün seçin.");
            }
            else
            {
                availability = await scheduler.FindAsync(search.ServiceId!.Value, search.Date.Value,
                    search.VeterinarianId, cancellationToken);
                if (availability is null)
                    ModelState.AddModelError("Search.ServiceId", "Bu hizmet artık katalogda bulunmuyor.");
            }
        }

        return View(new ClinicHomeViewModel(
            await catalog.GetWorkingHoursAsync(cancellationToken),
            await catalog.ListAsync(null, cancellationToken),
            await scheduler.VeterinariansAsync(cancellationToken),
            search, today, availability, TempData["AvailabilityMessage"] as string));
    }

    [Route("/hata")]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View();
    }
}
