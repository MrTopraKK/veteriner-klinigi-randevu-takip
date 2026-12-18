using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("yonetim")]
public sealed class AdminServicesController(ClinicCatalog catalog) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await catalog.ListAsync(null, cancellationToken));

    [HttpGet("hizmetler/yeni")]
    public IActionResult Create() => View(new ClinicServiceInput());

    [HttpPost("hizmetler/yeni")]
    public async Task<IActionResult> Create(ClinicServiceInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(input);

        await catalog.CreateAsync(input, cancellationToken);
        TempData["Status"] = "Hizmet eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("hizmetler/{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var item = await catalog.FindAsync(id, cancellationToken);
        if (item is null)
            return NotFound();

        return View(new ClinicServiceInput
        {
            Name = item.Ad,
            Description = item.Aciklama,
            DurationMinutes = item.SureDakika,
            Fee = item.Ucret.ToString("0.00")
        });
    }

    [HttpPost("hizmetler/{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id, ClinicServiceInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(input);
        if (!await catalog.UpdateAsync(id, input, cancellationToken))
            return NotFound();

        TempData["Status"] = "Hizmet güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("hizmetler/{id:int}/sil")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var item = await catalog.FindAsync(id, cancellationToken);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost("hizmetler/{id:int}/sil")]
    [ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        if (!await catalog.DeleteAsync(id, cancellationToken))
            return NotFound();

        TempData["Status"] = "Hizmet silindi.";
        return RedirectToAction(nameof(Index));
    }
}
