using System.ComponentModel.DataAnnotations;

namespace lab_app.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Podaj adres e-mail")]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Podaj hasło")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Potwierdź hasło")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Hasła muszą być identyczne")]
    public string ConfirmPassword { get; set; } = "";
}