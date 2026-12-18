using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("yonetim/hekimler")]
public sealed class AdminVeterinariansController(VeterinarianDirectory directory, ClinicCatalog catalog) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await directory.ListAsync(cancellationToken));

    [HttpGet("yeni")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken) =>
        await FormAsync(null, new VeterinarianInput(), cancellationToken);

    [HttpPost("yeni")]
    public Task<IActionResult> Create([Bind(Prefix = "Input")] VeterinarianInput input, CancellationToken cancellationToken) =>
        SaveAsync(null, input, cancellationToken);

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var input = await directory.FindAsync(id, cancellationToken);
        return input is null ? NotFound() : await FormAsync(id, input, cancellationToken);
    }

    [HttpPost("{id:int}/duzenle")]
    public Task<IActionResult> Edit(
        int id, [Bind(Prefix = "Input")] VeterinarianInput input, CancellationToken cancellationToken) =>
        SaveAsync(id, input, cancellationToken);

    [HttpGet("{id:int}/sil")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var veterinarian = await directory.FindForRemovalAsync(id, cancellationToken);
        return veterinarian is null ? NotFound() : View(veterinarian);
    }

    [HttpPost("{id:int}/sil")]
    [ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await directory.RemoveAsync(id, cancellationToken);
        if (result == VeterinarianRemovalResult.NotFound)
            return NotFound();

        if (result == VeterinarianRemovalResult.AccountUpdateFailed)
            TempData["Error"] = "Hekim hesabının yetkisi güncellenemedi. Lütfen tekrar deneyin.";
        else
            TempData["Status"] = result == VeterinarianRemovalResult.Archived
                ? "Hekim arşivlendi. Mevcut randevuları korundu."
                : "Hekim kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveAsync(int? id, VeterinarianInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return await FormAsync(id, input, cancellationToken);

        switch (await directory.SaveAsync(id, input, cancellationToken))
        {
            case VeterinarianSaveResult.NotFound:
                return NotFound();
            case VeterinarianSaveResult.ServiceUnavailable:
                ModelState.AddModelError("Input.ServiceIds", "Seçilen hizmetlerden biri katalogda bulunmuyor. Hizmetleri yeniden seçin.");
                return await FormAsync(id, input, cancellationToken);
            default:
                TempData["Status"] = id.HasValue ? "Hekim bilgileri ve müsaitlik güncellendi." : "Hekim kaydedildi.";
                return RedirectToAction(nameof(Index));
        }
    }

    private async Task<ViewResult> FormAsync(int? id, VeterinarianInput input, CancellationToken cancellationToken) =>
        View("Form", new VeterinarianForm(id, input, await catalog.ListAsync(null, cancellationToken)));
}
