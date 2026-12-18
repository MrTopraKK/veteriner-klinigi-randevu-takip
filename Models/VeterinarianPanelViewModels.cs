using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public sealed class VeterinarianAccountInput
{
    [Required(ErrorMessage = "Hesabın e-posta adresini girin.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(256, ErrorMessage = "E-posta adresi en fazla 256 karakter olabilir.")]
    public string Email { get; set; } = string.Empty;
}

public sealed record VeterinarianAccountPage(
    int VeterinarianId, string VeterinarianName, string? LinkedEmail, VeterinarianAccountInput Input);

public sealed record VeterinarianAppointmentsPage(string VeterinarianName, IReadOnlyList<Appointment> Appointments);

public sealed record VeterinarianAppointmentPage(Appointment Appointment, ExaminationNoteInput Note);

public sealed class ExaminationNoteInput
{
    [Required(ErrorMessage = "Muayene notunu girin.")]
    [StringLength(ExaminationNote.MaxContentLength, ErrorMessage = "Muayene notu en fazla {1} karakter olabilir.")]
    public string Content { get; set; } = string.Empty;
}
