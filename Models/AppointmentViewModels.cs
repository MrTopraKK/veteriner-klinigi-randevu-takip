using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace VeterinerKlinigi.Models;

public sealed record VeterinarianOption(int Id, string Name);

public sealed record VeterinarianSlotsDto(int HekimId, string Hekim, IReadOnlyList<TimeOnly> Saatler);

public sealed record AvailabilityDto(
    DateOnly Tarih, ClinicServiceDto Hizmet, IReadOnlyList<VeterinarianSlotsDto> Hekimler);

public sealed class AvailabilityInput
{
    [Display(Name = "Hizmet")]
    [Required(ErrorMessage = "Bir hizmet seçin.")]
    [Range(1, int.MaxValue)]
    public int? ServiceId { get; set; }

    [Display(Name = "Tarih")]
    [Required(ErrorMessage = "Bir tarih seçin.")]
    [DataType(DataType.Date)]
    public DateOnly? Date { get; set; }

    [Display(Name = "Hekim")]
    [Range(1, int.MaxValue)]
    public int? VeterinarianId { get; set; }
}

public sealed class BookingSelection
{
    [Range(1, int.MaxValue)]
    public int ServiceId { get; set; }

    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "Bir hekim ve saat seçin.")]
    [StringLength(16)]
    public string Slot { get; set; } = "";

    public bool TryReadSlot(out int id, out TimeOnly time)
    {
        var parts = Slot?.Split('-', 2);
        id = 0;
        time = default;
        return parts is { Length: 2 } &&
            int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out id) && id > 0 &&
            TimeOnly.TryParseExact(parts[1], "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time);
    }
}

public sealed record BookingPage(
    BookingSelection Selection, ClinicServiceDto Service, VeterinarianSlotsDto Veterinarian,
    TimeOnly StartsAt, IReadOnlyList<Pet> Pets, PetInput Pet, DateOnly Today);

public sealed class AppointmentEditInput
{
    [Range(1, int.MaxValue, ErrorMessage = "Bir evcil hayvan seçin.")]
    public int PetId { get; set; }

    [EnumDataType(typeof(AppointmentStatus))]
    public AppointmentStatus Status { get; set; }

    public BookingSelection Selection { get; set; } = new();
}

public sealed record AppointmentEditPage(Appointment Appointment, AvailabilityInput Search,
    AppointmentEditInput Input, DateOnly Today, IReadOnlyList<ClinicServiceDto> Services,
    IReadOnlyList<Pet> Pets, AvailabilityDto? Availability);

public sealed record MemberAppointmentDetails(Appointment Appointment, bool CanChange);

public sealed record MemberAppointmentRow(
    int Id, string PetName, string ServiceName, string VeterinarianName,
    DateOnly Date, TimeOnly StartsAt, AppointmentStatus Status);

public sealed record PendingAppointmentRow(
    int Id, string PetName, string? OwnerEmail, string ServiceName, string VeterinarianName,
    DateOnly Date, TimeOnly StartsAt, TimeOnly EndsAt);
