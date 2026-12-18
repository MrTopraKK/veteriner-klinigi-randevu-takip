using System.ComponentModel.DataAnnotations;
using System.Globalization;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Models;

public sealed class PetInput : IValidatableObject
{
    [Display(Name = "Hayvanın adı")]
    [Required(ErrorMessage = "Hayvanın adını girin.")]
    [StringLength(60)]
    public string Name { get; set; } = "";

    [Display(Name = "Tür")]
    [Required(ErrorMessage = "Türü girin.")]
    [StringLength(40)]
    public string Species { get; set; } = "";

    [Display(Name = "Irk")]
    [Required(ErrorMessage = "Irkı girin.")]
    [StringLength(60)]
    public string Breed { get; set; } = "";

    [Display(Name = "Doğum tarihi")]
    [Required(ErrorMessage = "Doğum tarihini girin.")]
    [DataType(DataType.Date)]
    public DateOnly? BirthDate { get; set; }

    [Display(Name = "Ağırlık (kg)")]
    [Required(ErrorMessage = "Ağırlığı girin.")]
    [RegularExpression(@"[0-9]{1,4}([,.][0-9]{1,3})?", ErrorMessage = "Kiloyu örneğin 4,5 biçiminde girin.")]
    public string Weight { get; set; } = "";

    public decimal WeightKg() => decimal.Parse(Weight.Replace(',', '.'), CultureInfo.InvariantCulture);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var clock = (TimeProvider?)validationContext.GetService(typeof(TimeProvider)) ?? TimeProvider.System;
        if (BirthDate > ClinicTime.Today(clock))
            yield return new ValidationResult("Doğum tarihi gelecekte olamaz.", [nameof(BirthDate)]);

        if (decimal.TryParse(Weight?.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var weight) && weight <= 0)
        {
            yield return new ValidationResult("Ağırlık sıfırdan büyük olmalıdır.", [nameof(Weight)]);
        }
    }
}

public sealed class VaccinationInput : IValidatableObject
{
    [Display(Name = "Aşı adı")]
    [Required(ErrorMessage = "Aşı adını girin.")]
    [StringLength(Vaccination.MaxNameLength)]
    public string Name { get; set; } = "";

    [Display(Name = "Uygulama tarihi")]
    [Required(ErrorMessage = "Uygulama tarihini girin.")]
    [DataType(DataType.Date)]
    public DateOnly? GivenOn { get; set; }

    [Display(Name = "Sonraki doz tarihi")]
    [DataType(DataType.Date)]
    public DateOnly? NextDoseOn { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var clock = (TimeProvider?)validationContext.GetService(typeof(TimeProvider)) ?? TimeProvider.System;
        if (GivenOn > ClinicTime.Today(clock))
            yield return new ValidationResult("Uygulama tarihi gelecekte olamaz.", [nameof(GivenOn)]);

        if (NextDoseOn <= GivenOn)
            yield return new ValidationResult("Sonraki doz tarihi uygulama tarihinden sonra olmalıdır.", [nameof(NextDoseOn)]);
    }
}

public sealed record PetListPage(IReadOnlyList<Pet> Pets, bool Archived);

public sealed record PetForm(int? Id, PetInput Pet, DateOnly Today);

public sealed record VaccinationRow(int Id, string Name, DateOnly GivenOn, DateOnly? NextDoseOn);

public sealed record PetDetails(Pet Pet, IReadOnlyList<VaccinationRow> Vaccinations);

public sealed record VaccinationPet(int Id, string Name, string? OwnerEmail, bool IsArchived);

public sealed record VaccinationPage(VaccinationPet Pet, IReadOnlyList<VaccinationRow> Records);

public sealed record VaccinationForm(int? Id, VaccinationPet Pet, VaccinationInput Input, DateOnly Today);

public sealed record VaccinationDeletion(VaccinationPet Pet, VaccinationRow Record);
