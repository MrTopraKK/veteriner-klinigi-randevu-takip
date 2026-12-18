namespace VeterinerKlinigi.Models;

public sealed class ClinicService
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public int DurationMinutes { get; set; }
    public int FeeInKurus { get; set; }
}

public sealed class ClinicHour
{
    public int Id { get; set; }
    public DayOfWeek Day { get; set; }
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Veterinarian = "Veteriner";
    public const string Member = "Üye";
}
