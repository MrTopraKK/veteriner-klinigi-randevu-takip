using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public sealed class PetProfiles(ClinicDbContext db)
{
    public Task<List<Pet>> ListAsync(string ownerId, bool archived, CancellationToken cancellationToken) =>
        OwnedBy(ownerId).AsNoTracking().Where(item => item.IsArchived == archived)
            .OrderBy(item => item.Name).ToListAsync(cancellationToken);

    public Task<Pet?> FindAsync(int id, string ownerId, CancellationToken cancellationToken) =>
        OwnedBy(ownerId).AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task<Pet> CreateAsync(string ownerId, PetInput input, CancellationToken cancellationToken)
    {
        var pet = new Pet
        {
            OwnerId = ownerId,
            Name = input.Name.Trim(),
            Species = input.Species.Trim(),
            Breed = input.Breed.Trim(),
            BirthDate = input.BirthDate!.Value,
            WeightKg = input.WeightKg()
        };
        db.Pets.Add(pet);
        await db.SaveChangesAsync(cancellationToken);
        return pet;
    }

    public async Task<bool> UpdateAsync(int id, string ownerId, PetInput input, CancellationToken cancellationToken)
    {
        var weight = input.WeightKg();
        return await OwnedBy(ownerId).Where(item => item.Id == id && !item.IsArchived)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.Name, input.Name.Trim())
                .SetProperty(item => item.Species, input.Species.Trim())
                .SetProperty(item => item.Breed, input.Breed.Trim())
                .SetProperty(item => item.BirthDate, input.BirthDate!.Value)
                .SetProperty(item => item.WeightKg, weight), cancellationToken) == 1;
    }

    public async Task<bool> ArchiveAsync(int id, string ownerId, CancellationToken cancellationToken) =>
        await OwnedBy(ownerId).Where(item => item.Id == id && !item.IsArchived)
            .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.IsArchived, true), cancellationToken) == 1;

    private IQueryable<Pet> OwnedBy(string ownerId) => db.Pets.Where(item => item.OwnerId == ownerId);
}
