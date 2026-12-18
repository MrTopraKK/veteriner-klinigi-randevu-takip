using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace VeterinerKlinigi.Models;

public sealed record VeterinarianSummary(
    int Id, string Name, IReadOnlyList<string> Specialties, int ServiceCount, int HourCount, bool IsArchived);

public sealed record VeterinarianRemoval(int Id, string Name, bool HasAppointments);

public sealed record VeterinarianForm(
    int? Id, VeterinarianInput Input, IReadOnlyList<ClinicServiceDto> Services);

public sealed class VeterinarianInput : IValidatableObject
{
    [Display(Name = "Hekimin adı soyadı")]
    [Required(ErrorMessage = "Hekimin adını ve soyadını girin.")]
    [StringLength(100, ErrorMessage = "Hekim adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = "";

    [Display(Name = "Uzmanlık alanları")]
    [StringLength(600, ErrorMessage = "Uzmanlık alanları toplamda en fazla 600 karakter olabilir.")]
    public string? SpecialtyNames { get; set; }

    public List<int> ServiceIds { get; set; } = [];
    public List<VeterinarianHourInput> Hours { get; set; } = [];

    public IEnumerable<string> ReadSpecialties() =>
        (SpecialtyNames ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.CurrentCultureIgnoreCase);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReadSpecialties().Any(name => name.Length > VeterinarianSpecialty.MaxNameLength))
        {
            yield return new ValidationResult(
                $"Her uzmanlık alanı en fazla {VeterinarianSpecialty.MaxNameLength} karakter olabilir.", [nameof(SpecialtyNames)]);
        }

        var dayEnds = new Dictionary<DayOfWeek, TimeOnly>();
        foreach (var (hour, index) in Hours.Select((hour, index) => (hour, index))
            .OrderBy(pair => pair.hour.StartsAt, StringComparer.Ordinal))
        {
            if (hour.Day is not DayOfWeek day || !hour.TryGetRange(out var start, out var end))
                continue;

            if (end <= start)
            {
                yield return new ValidationResult(
                    "Bitiş saati başlangıç saatinden sonra olmalıdır.", [$"{nameof(Hours)}[{index}].EndsAt"]);
                continue;
            }
            if (dayEnds.TryGetValue(day, out var previousEnd) && start < previousEnd)
            {
                yield return new ValidationResult(
                    "Aynı günün müsaitlik aralıkları çakışamaz.", [$"{nameof(Hours)}[{index}].StartsAt"]);
            }
            if (end > previousEnd)
                dayEnds[day] = end;
        }
    }
}

public sealed class VeterinarianHourInput
{
    private const string TimePattern = "([01][0-9]|2[0-3]):[0-5][0-9]";

    [Required(ErrorMessage = "Bir gün seçin.")]
    [EnumDataType(typeof(DayOfWeek), ErrorMessage = "Geçerli bir gün seçin.")]
    public DayOfWeek? Day { get; set; }

    [Required(ErrorMessage = "Başlangıç saatini girin.")]
    [RegularExpression(TimePattern, ErrorMessage = "Başlangıcı 09:00 gibi bir saat olarak girin.")]
    public string StartsAt { get; set; } = "";

    [Required(ErrorMessage = "Bitiş saatini girin.")]
    [RegularExpression(TimePattern, ErrorMessage = "Bitişi 17:00 gibi bir saat olarak girin.")]
    public string EndsAt { get; set; } = "";

    public bool TryGetRange(out TimeOnly start, out TimeOnly end)
    {
        var validStart = TimeOnly.TryParseExact(StartsAt, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out start);
        var validEnd = TimeOnly.TryParseExact(EndsAt, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out end);
        return validStart && validEnd;
    }
}
