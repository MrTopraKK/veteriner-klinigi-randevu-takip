using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models;

public sealed class Veterinarian
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public bool IsArchived { get; set; }
    public string? UserId { get; set; }
    public IdentityUser? User { get; set; }
    public ICollection<VeterinarianService> Services { get; } = new List<VeterinarianService>();
    public ICollection<VeterinarianSpecialty> Specialties { get; } = new List<VeterinarianSpecialty>();
    public ICollection<VeterinarianHour> Hours { get; } = new List<VeterinarianHour>();
}

public sealed class VeterinarianSpecialty
{
    public const int MaxNameLength = 80;

    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;
    public required string Name { get; set; }
}

public sealed class VeterinarianService
{
    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;
    public int ClinicServiceId { get; set; }
}

public sealed class VeterinarianHour
{
    public int Id { get; set; }
    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;
    public DayOfWeek Day { get; set; }
    public TimeOnly StartsAt { get; set; }
    public TimeOnly EndsAt { get; set; }
}

public sealed class Pet
{
    public int Id { get; set; }
    public required string OwnerId { get; set; }
    public IdentityUser Owner { get; set; } = null!;
    public required string Name { get; set; }
    public required string Species { get; set; }
    public required string Breed { get; set; }
    public DateOnly BirthDate { get; set; }
    public decimal WeightKg { get; set; }
    public bool IsArchived { get; set; }
    public ICollection<Vaccination> Vaccinations { get; } = new List<Vaccination>();
}

public sealed class Vaccination
{
    public const int MaxNameLength = 100;

    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
    public required string Name { get; set; }
    public DateOnly GivenOn { get; set; }
    public DateOnly? NextDoseOn { get; set; }
}

public enum AppointmentStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled,
    Completed
}

public sealed class Appointment
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;
    public int? ClinicServiceId { get; set; }
    public required string ServiceName { get; set; }
    public int DurationMinutes { get; set; }
    public int FeeInKurus { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartsAt { get; set; }
    public TimeOnly EndsAt { get; set; }
    public AppointmentStatus Status { get; set; }
    public ExaminationNote? ExaminationNote { get; set; }
}

public sealed class ExaminationNote
{
    public const int MaxContentLength = 3000;

    public int AppointmentId { get; set; }
    public required string Content { get; set; }
}
