using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace VeterinerKlinigi.Models;

public sealed class ClinicHoursInput
{
    public static IReadOnlyList<DayOfWeek> Week { get; } = Array.AsReadOnly(new[]
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    });

    public List<ClinicDayInput> Days { get; set; } = [];
}

public sealed class ClinicDayInput : IValidatableObject
{
    public bool Closed { get; set; }
    public string? OpensAt { get; set; }
    public string? ClosesAt { get; set; }

    public TimeOnly? OpeningTime => ReadTime(OpensAt);
    public TimeOnly? ClosingTime => ReadTime(ClosesAt);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Closed)
            yield break;

        var opening = OpeningTime;
        var closing = ClosingTime;
        if (opening is null)
            yield return new ValidationResult("Geçerli bir açılış saati girin.", [nameof(OpensAt)]);
        if (closing is null)
            yield return new ValidationResult("Geçerli bir kapanış saati girin.", [nameof(ClosesAt)]);
        if (opening is not null && closing is not null && closing <= opening)
            yield return new ValidationResult("Kapanış açılıştan sonra olmalıdır.", [nameof(ClosesAt)]);
    }

    private static TimeOnly? ReadTime(string? value) =>
        TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
            ? time
            : null;
}
