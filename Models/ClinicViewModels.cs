using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace VeterinerKlinigi.Models;

public sealed record ClinicServiceDto(int Id, string Ad, string Aciklama, int SureDakika, decimal Ucret);

public sealed record ClinicHomeViewModel(
    IReadOnlyList<ClinicHour> Hours, IReadOnlyList<ClinicServiceDto> Services,
    IReadOnlyList<VeterinarianOption> Veterinarians, AvailabilityInput Search,
    DateOnly Today, AvailabilityDto? Availability, string? Message);

public sealed class ClinicServiceInput
{
    [Display(Name = "Hizmet adı")]
    [Required(ErrorMessage = "Hizmet adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = "";

    [Display(Name = "Açıklama")]
    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string Description { get; set; } = "";

    [Display(Name = "Süre (dakika)")]
    [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
    public int DurationMinutes { get; set; } = 30;

    [Display(Name = "Ücret (TL)")]
    [Required(ErrorMessage = "Ücret zorunludur.")]
    [RegularExpression(@"[0-9]{1,6}([,.][0-9]{1,2})?", ErrorMessage = "Ücreti 0 ile 999999,99 arasında girin.")]
    public string Fee { get; set; } = "";

    public int FeeInKurus() =>
        (int)(decimal.Parse(Fee.Replace(',', '.'), CultureInfo.InvariantCulture) * 100);
}
