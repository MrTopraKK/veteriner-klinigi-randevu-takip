using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("yonetim/asilar")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AdminVaccinationsController(VaccinationRecords records, TimeProvider clock) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await records.ListPetsAsync(cancellationToken));

    [HttpGet("{petId:int}")]
    public async Task<IActionResult> Details(int petId, CancellationToken cancellationToken)
    {
        var pet = await records.FindPetAsync(petId, cancellationToken);
        return pet is null ? NotFound()
            : View(new VaccinationPage(pet, await records.ListForPetAsync(petId, cancellationToken)));
    }

    [HttpGet("{petId:int}/yeni")]
    public async Task<IActionResult> Create(int petId, CancellationToken cancellationToken)
    {
        var pet = await records.FindPetAsync(petId, cancellationToken);
        return pet is null ? NotFound() : Form(null, pet, new VaccinationInput());
    }

    [HttpPost("{petId:int}/yeni")]
    public async Task<IActionResult> Create(
        int petId, [Bind(Prefix = "Input")] VaccinationInput input, CancellationToken cancellationToken)
    {
        var pet = await records.FindPetAsync(petId, cancellationToken);
        if (pet is null)
            return NotFound();
        if (!ModelState.IsValid)
            return Form(null, pet, input);

        await records.CreateAsync(petId, input, cancellationToken);
        return AfterSave(petId, "Aşı kaydı eklendi.");
    }

    [HttpGet("{petId:int}/{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int petId, int id, CancellationToken cancellationToken)
    {
        var record = await records.FindAsync(petId, id, cancellationToken);
        if (record is null)
            return NotFound();

        return await EditFormAsync(petId, id, new VaccinationInput
        {
            Name = record.Name, GivenOn = record.GivenOn, NextDoseOn = record.NextDoseOn
        }, cancellationToken);
    }

    [HttpPost("{petId:int}/{id:int}/duzenle")]
    public async Task<IActionResult> Edit(
        int petId, int id, [Bind(Prefix = "Input")] VaccinationInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            if (await records.FindAsync(petId, id, cancellationToken) is null)
                return NotFound();
            return await EditFormAsync(petId, id, input, cancellationToken);
        }

        return await records.UpdateAsync(petId, id, input, cancellationToken)
            ? AfterSave(petId, "Aşı kaydı güncellendi.") : NotFound();
    }

    [HttpGet("{petId:int}/{id:int}/sil")]
    public async Task<IActionResult> Delete(int petId, int id, CancellationToken cancellationToken)
    {
        var pet = await records.FindPetAsync(petId, cancellationToken);
        var record = await records.FindAsync(petId, id, cancellationToken);
        return pet is null || record is null ? NotFound() : View(new VaccinationDeletion(pet, record));
    }

    [HttpPost("{petId:int}/{id:int}/sil")]
    [ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int petId, int id, CancellationToken cancellationToken) =>
        await records.DeleteAsync(petId, id, cancellationToken)
            ? AfterSave(petId, "Aşı kaydı silindi.") : NotFound();

    private ViewResult Form(int? id, VaccinationPet pet, VaccinationInput input) =>
        View("Form", new VaccinationForm(id, pet, input, ClinicTime.Today(clock)));

    private async Task<IActionResult> EditFormAsync(
        int petId, int id, VaccinationInput input, CancellationToken cancellationToken)
    {
        var pet = await records.FindPetAsync(petId, cancellationToken);
        return pet is null ? NotFound() : Form(id, pet, input);
    }

    private IActionResult AfterSave(int petId, string message)
    {
        TempData["Status"] = message;
        return RedirectToAction(nameof(Details), new { petId });
    }
}
