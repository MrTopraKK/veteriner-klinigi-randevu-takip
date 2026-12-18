using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("yonetim/calisma-saatleri")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AdminClinicHoursController(ClinicCatalog catalog) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await ReadScheduleAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Save(ClinicHoursInput input, CancellationToken cancellationToken)
    {
        if (input.Days.Count != ClinicHoursInput.Week.Count)
        {
            ModelState.Clear();
            ModelState.AddModelError(string.Empty, "Haftanın yedi günü için formu yeniden gönderin.");
            return View(nameof(Index), await ReadScheduleAsync(cancellationToken));
        }

        if (!ModelState.IsValid)
            return View(nameof(Index), input);

        await catalog.SaveWorkingHoursAsync(input, cancellationToken);
        TempData["Status"] = "Klinik çalışma saatleri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<ClinicHoursInput> ReadScheduleAsync(CancellationToken cancellationToken)
    {
        var hours = (await catalog.GetWorkingHoursAsync(cancellationToken)).ToDictionary(item => item.Day);
        return new ClinicHoursInput
        {
            Days = ClinicHoursInput.Week.Select(day => hours.TryGetValue(day, out var row)
                ? new ClinicDayInput
                {
                    OpensAt = row.OpensAt.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                    ClosesAt = row.ClosesAt.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture)
                }
                : new ClinicDayInput { Closed = true }).ToList()
        };
    }
}
