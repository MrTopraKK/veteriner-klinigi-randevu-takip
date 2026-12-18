using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roles.Member)]
[Route("hayvanlar")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PetsController(
    PetProfiles profiles, VaccinationRecords vaccinations, UserManager<IdentityUser> users, TimeProvider clock) : Controller
{
    private string OwnerId => users.GetUserId(User)!;

    [HttpGet("")]
    public async Task<IActionResult> Index(bool arsiv, CancellationToken cancellationToken) =>
        View(new PetListPage(await profiles.ListAsync(OwnerId, arsiv, cancellationToken), arsiv));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var pet = await profiles.FindAsync(id, OwnerId, cancellationToken);
        return pet is null ? NotFound()
            : View(new PetDetails(pet, await vaccinations.ListForOwnerAsync(id, OwnerId, cancellationToken)));
    }

    [HttpGet("yeni")]
    public IActionResult Create() => Form(null, new PetInput());

    [HttpPost("yeni")]
    public async Task<IActionResult> Create([Bind(Prefix = "Pet")] PetInput pet, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return Form(null, pet);

        var created = await profiles.CreateAsync(OwnerId, pet, cancellationToken);
        TempData["Status"] = "Hayvan kaydedildi.";
        return RedirectToAction(nameof(Details), new { id = created.Id });
    }

    [HttpGet("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var pet = await profiles.FindAsync(id, OwnerId, cancellationToken);
        if (pet is null || pet.IsArchived)
            return NotFound();

        return Form(id, new PetInput
        {
            Name = pet.Name, Species = pet.Species, Breed = pet.Breed, BirthDate = pet.BirthDate,
            Weight = pet.WeightKg.ToString("0.###")
        });
    }

    [HttpPost("{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Pet")] PetInput pet, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var current = await profiles.FindAsync(id, OwnerId, cancellationToken);
            return current is null || current.IsArchived ? NotFound() : Form(id, pet);
        }

        if (!await profiles.UpdateAsync(id, OwnerId, pet, cancellationToken))
            return NotFound();

        TempData["Status"] = "Hayvan bilgileri güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet("{id:int}/arsivle")]
    public async Task<IActionResult> Archive(int id, CancellationToken cancellationToken)
    {
        var pet = await profiles.FindAsync(id, OwnerId, cancellationToken);
        return pet is null || pet.IsArchived ? NotFound() : View(pet);
    }

    [HttpPost("{id:int}/arsivle")]
    [ActionName(nameof(Archive))]
    public async Task<IActionResult> ArchiveConfirmed(int id, CancellationToken cancellationToken)
    {
        if (!await profiles.ArchiveAsync(id, OwnerId, cancellationToken))
            return NotFound();

        TempData["Status"] = "Hayvan arşivlendi.";
        return RedirectToAction(nameof(Index));
    }

    private ViewResult Form(int? id, PetInput pet) => View("Form", new PetForm(id, pet, ClinicTime.Today(clock)));
}
