using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public sealed class ClinicTools(AppointmentScheduler scheduler, PetProfiles pets,
    VaccinationRecords vaccinations, UserManager<IdentityUser> users)
{
    [McpServerTool(Name = "uygun_saatler", ReadOnly = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Seçilen hizmet ve tarih için boş saatleri hekimlere göre listeler.")]
    public async Task<McpAvailability> FindSlotsAsync(
        [Description("Hizmet kimliği")] int hizmetId,
        [Description("Randevu tarihi, YYYY-AA-GG biçiminde")] string tarih,
        CancellationToken cancellationToken,
        [Description("İsteğe bağlı hekim kimliği")] int? hekimId = null)
    {
        if (hizmetId <= 0 || hekimId is <= 0)
            throw new McpException("Hizmet ve hekim kimlikleri pozitif sayı olmalıdır.");

        var availability = await scheduler.FindAsync(hizmetId, ReadDate(tarih), hekimId, cancellationToken)
            ?? throw new McpException("Hizmet bulunamadı.");
        return new McpAvailability(availability.Tarih, availability.Hizmet,
            availability.Hekimler.Select(item => new McpVeterinarianSlots(item.HekimId, item.Hekim,
                item.Saatler.Select(FormatTime).ToArray())).ToArray());
    }

    [McpServerTool(Name = "asi_takvimi", ReadOnly = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Üyenin kendi hayvanının aşı geçmişini ve yaklaşan doz tarihlerini gösterir.")]
    public async Task<PetVaccinationSchedule> GetVaccinationsAsync(
        [Description("Üyenin Hayvanlarım ekranındaki hayvan kimliği")] int hayvanId,
        ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        var ownerId = MemberId(principal);
        var pet = await pets.FindAsync(hayvanId, ownerId, cancellationToken)
            ?? throw new McpException("Hayvan kaydı bulunamadı.");
        var history = await vaccinations.ListForOwnerAsync(pet.Id, ownerId, cancellationToken);
        var upcoming = history.Where(item => item.NextDoseOn >= scheduler.Today)
            .OrderBy(item => item.NextDoseOn).ToList();
        return new PetVaccinationSchedule(pet.Id, pet.Name, history, upcoming);
    }

    [McpServerTool(Name = "randevu_olustur", ReadOnly = false, Destructive = false, Idempotent = false,
        OpenWorld = false, UseStructuredContent = true)]
    [Description("Üyenin kendi aktif hayvanı için seçilen boş saatte Bekliyor durumunda bir randevu oluşturur.")]
    public async Task<McpAppointmentReceipt> BookAsync(
        [Description("Üyenin aktif hayvanının kimliği")] int hayvanId,
        [Description("Uygun saat aramasındaki hizmet kimliği")] int hizmetId,
        [Description("Randevu tarihi, YYYY-AA-GG biçiminde")] string tarih,
        [Description("Uygun saat aramasındaki hekim kimliği")] int hekimId,
        [Description("Kliniğin yerel saati, HH:mm biçiminde")] string saat,
        ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        var ownerId = MemberId(principal);
        if (hizmetId <= 0 || hekimId <= 0)
            throw new McpException("Hizmet ve hekim kimlikleri pozitif sayı olmalıdır.");
        if (!TimeOnly.TryParseExact(saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            throw new McpException("Saati 14:30 gibi saat ve dakika biçiminde girin.");

        var date = ReadDate(tarih);
        var pet = await pets.FindAsync(hayvanId, ownerId, cancellationToken);
        if (pet is null || pet.IsArchived)
            throw new McpException("Aktif hayvan kaydı bulunamadı.");

        var selection = new BookingSelection
        {
            ServiceId = hizmetId,
            Date = date,
            Slot = FormattableString.Invariant($"{hekimId}-{time:HH:mm}")
        };
        var appointment = await scheduler.BookAsync(selection, pet.Id, ownerId, cancellationToken)
            ?? throw new McpException("Randevu oluşturulamadı. Hekimin güncel uygun saatlerini ve hayvan kaydını kontrol edin.");

        return new McpAppointmentReceipt(appointment.Id, "Bekliyor", appointment.PetId, appointment.VeterinarianId,
            appointment.ServiceName, appointment.Date, FormatTime(appointment.StartsAt), appointment.DurationMinutes,
            appointment.FeeInKurus / 100m);
    }

    private static string FormatTime(TimeOnly value) => value.ToString("HH:mm", CultureInfo.InvariantCulture);

    private string MemberId(ClaimsPrincipal principal) =>
        users.GetUserId(principal) ?? throw new McpException("Üye kimliği doğrulanamadı.");

    private DateOnly ReadDate(string value)
    {
        if (!DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            throw new McpException("Tarihi YYYY-AA-GG biçiminde girin.");
        if (date < scheduler.Today)
            throw new McpException("Bugün veya sonraki bir gün seçin.");
        return date;
    }
}

public sealed record McpAvailability(DateOnly Tarih, ClinicServiceDto Hizmet,
    IReadOnlyList<McpVeterinarianSlots> Hekimler);

public sealed record McpVeterinarianSlots(int HekimId, string Hekim, IReadOnlyList<string> Saatler);

public sealed record PetVaccinationSchedule(int HayvanId, string Hayvan, IReadOnlyList<VaccinationRow> Gecmis,
    IReadOnlyList<VaccinationRow> YaklasanDozlar);

public sealed record McpAppointmentReceipt(int RandevuId, string Durum, int HayvanId, int HekimId, string Hizmet,
    DateOnly Tarih, string Saat, int SureDakika, decimal Ucret);
