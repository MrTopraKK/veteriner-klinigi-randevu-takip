using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public sealed class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : IdentityDbContext(options)
{
    public DbSet<ClinicService> ClinicServices => Set<ClinicService>();
    public DbSet<ClinicHour> ClinicHours => Set<ClinicHour>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<VeterinarianService> VeterinarianServices => Set<VeterinarianService>();
    public DbSet<VeterinarianSpecialty> VeterinarianSpecialties => Set<VeterinarianSpecialty>();
    public DbSet<VeterinarianHour> VeterinarianHours => Set<VeterinarianHour>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Vaccination> Vaccinations => Set<Vaccination>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var service = modelBuilder.Entity<ClinicService>();
        service.Property(item => item.Name).HasMaxLength(100);
        service.Property(item => item.Description).HasMaxLength(500);
        service.ToTable(table =>
        {
            table.HasCheckConstraint("CK_ClinicServices_Duration", "DurationMinutes BETWEEN 5 AND 480");
            table.HasCheckConstraint("CK_ClinicServices_Fee", "FeeInKurus BETWEEN 0 AND 99999999");
        });
        service.HasData(
            new ClinicService
            {
                Id = 1, Name = "Genel muayene",
                Description = "Genel sağlık kontrolü ve fiziksel muayene.",
                DurationMinutes = 30, FeeInKurus = 90000
            },
            new ClinicService
            {
                Id = 2, Name = "Aşı uygulaması",
                Description = "Aşı takviminin değerlendirilmesi ve planlanan dozun uygulanması.",
                DurationMinutes = 20, FeeInKurus = 65000
            },
            new ClinicService
            {
                Id = 3, Name = "Diş temizliği",
                Description = "Ağız ve diş sağlığı kontrolü ile diş taşı temizliği.",
                DurationMinutes = 45, FeeInKurus = 175000
            });

        var hour = modelBuilder.Entity<ClinicHour>();
        hour.HasIndex(item => item.Day).IsUnique();
        hour.ToTable(table => table.HasCheckConstraint("CK_ClinicHours_Range", "OpensAt < ClosesAt"));
        hour.HasData(Enumerable.Range(1, 6).Select(day => new ClinicHour
        {
            Id = day,
            Day = (DayOfWeek)day,
            OpensAt = new TimeOnly(9, 0),
            ClosesAt = new TimeOnly(day == 6 ? 14 : 18, 0)
        }));

        ConfigureAppointments(modelBuilder);
    }

    private static void ConfigureAppointments(ModelBuilder modelBuilder)
    {
        var veterinarian = modelBuilder.Entity<Veterinarian>();
        veterinarian.Property(item => item.Name).HasMaxLength(100);
        veterinarian.Property(item => item.IsArchived).HasDefaultValue(false);
        veterinarian.HasOne(item => item.User).WithOne()
            .HasForeignKey<Veterinarian>(item => item.UserId).OnDelete(DeleteBehavior.SetNull);
        veterinarian.HasData(
            new Veterinarian { Id = 1, Name = "Toprak Karataş" },
            new Veterinarian { Id = 2, Name = "Adnan Karadağ" },
            new Veterinarian { Id = 1001, Name = "Rana Kaya" },
            new Veterinarian { Id = 1002, Name = "Celal Düzgün" });

        var specialty = modelBuilder.Entity<VeterinarianSpecialty>();
        specialty.HasKey(item => new { item.VeterinarianId, item.Name });
        specialty.Property(item => item.Name).HasMaxLength(VeterinarianSpecialty.MaxNameLength);

        var offeredService = modelBuilder.Entity<VeterinarianService>();
        offeredService.HasKey(item => new { item.VeterinarianId, item.ClinicServiceId });
        offeredService.HasOne<ClinicService>().WithMany().HasForeignKey(item => item.ClinicServiceId);
        offeredService.HasData(
            new VeterinarianService { VeterinarianId = 1, ClinicServiceId = 1 },
            new VeterinarianService { VeterinarianId = 1, ClinicServiceId = 2 },
            new VeterinarianService { VeterinarianId = 2, ClinicServiceId = 1 },
            new VeterinarianService { VeterinarianId = 2, ClinicServiceId = 2 },
            new VeterinarianService { VeterinarianId = 2, ClinicServiceId = 3 },
            new VeterinarianService { VeterinarianId = 1001, ClinicServiceId = 1 },
            new VeterinarianService { VeterinarianId = 1002, ClinicServiceId = 1 });

        var veterinarianHour = modelBuilder.Entity<VeterinarianHour>();
        veterinarianHour.HasIndex(item => new { item.VeterinarianId, item.Day, item.StartsAt }).IsUnique();
        veterinarianHour.ToTable(table =>
            table.HasCheckConstraint("CK_VeterinarianHours_Range", "StartsAt < EndsAt"));
        veterinarianHour.HasData(Enumerable.Range(1, 6).SelectMany(day => new[]
        {
            new VeterinarianHour
            {
                Id = day, VeterinarianId = 1, Day = (DayOfWeek)day,
                StartsAt = new TimeOnly(9, 30), EndsAt = new TimeOnly(day == 6 ? 13 : 15, 30)
            },
            new VeterinarianHour
            {
                Id = day + 6, VeterinarianId = 2, Day = (DayOfWeek)day,
                StartsAt = new TimeOnly(11, 0), EndsAt = new TimeOnly(day == 6 ? 14 : 18, 0)
            },
            new VeterinarianHour
            {
                Id = day + 10000, VeterinarianId = 1001, Day = (DayOfWeek)day,
                StartsAt = new TimeOnly(10, 0), EndsAt = new TimeOnly(day == 6 ? 13 : 16, 0)
            },
            new VeterinarianHour
            {
                Id = day + 10006, VeterinarianId = 1002, Day = (DayOfWeek)day,
                StartsAt = new TimeOnly(10, 0), EndsAt = new TimeOnly(day == 6 ? 13 : 16, 0)
            }
        }));

        var pet = modelBuilder.Entity<Pet>();
        pet.Property(item => item.Name).HasMaxLength(60);
        pet.Property(item => item.Species).HasMaxLength(40);
        pet.Property(item => item.Breed).HasMaxLength(60);

        var vaccination = modelBuilder.Entity<Vaccination>();
        vaccination.Property(item => item.Name).HasMaxLength(Vaccination.MaxNameLength);
        vaccination.HasIndex(item => new { item.PetId, item.GivenOn });
        vaccination.ToTable(table => table.HasCheckConstraint(
            "CK_Vaccinations_NextDose", "NextDoseOn IS NULL OR NextDoseOn > GivenOn"));

        var appointment = modelBuilder.Entity<Appointment>();
        appointment.HasIndex(item => new { item.VeterinarianId, item.Date, item.StartsAt });
        appointment.Property(item => item.ServiceName).HasMaxLength(100);
        appointment.HasOne<ClinicService>().WithMany()
            .HasForeignKey(item => item.ClinicServiceId).OnDelete(DeleteBehavior.SetNull);
        appointment.HasOne(item => item.Pet).WithMany().OnDelete(DeleteBehavior.Restrict);
        appointment.HasOne(item => item.Veterinarian).WithMany().OnDelete(DeleteBehavior.Restrict);
        appointment.ToTable(table =>
            table.HasCheckConstraint("CK_Appointments_Range", "StartsAt < EndsAt"));

        var note = modelBuilder.Entity<ExaminationNote>();
        note.HasKey(item => item.AppointmentId);
        note.Property(item => item.Content).HasMaxLength(ExaminationNote.MaxContentLength);
        appointment.HasOne(item => item.ExaminationNote).WithOne()
            .HasForeignKey<ExaminationNote>(item => item.AppointmentId);
    }
}
