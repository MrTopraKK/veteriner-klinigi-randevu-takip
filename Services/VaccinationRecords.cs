using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public sealed class VaccinationRecords(ClinicDbContext db)
{
    public Task<List<VaccinationPet>> ListPetsAsync(CancellationToken cancellationToken) =>
        db.Pets.AsNoTracking().OrderBy(item => item.IsArchived).ThenBy(item => item.Name)
            .Select(item => new VaccinationPet(item.Id, item.Name, item.Owner.Email, item.IsArchived))
            .ToListAsync(cancellationToken);

    public Task<VaccinationPet?> FindPetAsync(int petId, CancellationToken cancellationToken) =>
        db.Pets.AsNoTracking().Where(item => item.Id == petId)
            .Select(item => new VaccinationPet(item.Id, item.Name, item.Owner.Email, item.IsArchived))
            .SingleOrDefaultAsync(cancellationToken);

    public Task<List<VaccinationRow>> ListForPetAsync(int petId, CancellationToken cancellationToken) =>
        ToRows(ForPet(petId)).ToListAsync(cancellationToken);

    public Task<List<VaccinationRow>> ListForOwnerAsync(int petId, string ownerId, CancellationToken cancellationToken) =>
        ToRows(ForPet(petId).Where(item => item.Pet.OwnerId == ownerId)).ToListAsync(cancellationToken);

    public Task<VaccinationRow?> FindAsync(int petId, int id, CancellationToken cancellationToken) =>
        ToRows(ForPet(petId).Where(item => item.Id == id)).SingleOrDefaultAsync(cancellationToken);

    public async Task CreateAsync(int petId, VaccinationInput input, CancellationToken cancellationToken)
    {
        db.Vaccinations.Add(new Vaccination
        {
            PetId = petId,
            Name = input.Name.Trim(),
            GivenOn = input.GivenOn!.Value,
            NextDoseOn = input.NextDoseOn
        });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        int petId, int id, VaccinationInput input, CancellationToken cancellationToken) =>
        await ForPet(petId).Where(item => item.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.Name, input.Name.Trim())
                .SetProperty(item => item.GivenOn, input.GivenOn!.Value)
                .SetProperty(item => item.NextDoseOn, input.NextDoseOn), cancellationToken) == 1;

    public async Task<bool> DeleteAsync(int petId, int id, CancellationToken cancellationToken) =>
        await ForPet(petId).Where(item => item.Id == id).ExecuteDeleteAsync(cancellationToken) == 1;

    private IQueryable<Vaccination> ForPet(int petId) =>
        db.Vaccinations.AsNoTracking().Where(item => item.PetId == petId);

    private static IQueryable<VaccinationRow> ToRows(IQueryable<Vaccination> query) =>
        query.OrderByDescending(item => item.GivenOn).ThenByDescending(item => item.Id)
            .Select(item => new VaccinationRow(item.Id, item.Name, item.GivenOn, item.NextDoseOn));
}
