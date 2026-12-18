using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public sealed class LoginInput
{
    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    [StringLength(256)]
    public string Email { get; set; } = "";

    [Display(Name = "Parola")]
    [Required(ErrorMessage = "Parola zorunludur.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public sealed class RegisterInput
{
    public string? ReturnUrl { get; set; }

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    [StringLength(256)]
    public string Email { get; set; } = "";

    [Display(Name = "Parola")]
    [Required(ErrorMessage = "Parola zorunludur.")]
    [StringLength(128, MinimumLength = 6, ErrorMessage = "Parola 6 ile 128 karakter arasında olmalıdır.")]
    [RegularExpression(@"(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^A-Za-z0-9]).+",
        ErrorMessage = "Parolada büyük harf, küçük harf, rakam ve özel karakter kullanın.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Parola tekrarı")]
    [Required(ErrorMessage = "Parolanızı tekrar girin.")]
    [Compare(nameof(Password), ErrorMessage = "Parolalar aynı olmalıdır.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
