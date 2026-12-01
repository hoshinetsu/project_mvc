
using System.ComponentModel.DataAnnotations;
namespace project_mvc.Models;

public class Student
{
    public int Id { get; set; }

    [Display(Name = "Imię")]
    [Required(ErrorMessage = "Imię jest wymagane.")]
    [StringLength(50, ErrorMessage = "Imię może mieć maksymalnie 50 znaków.")]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "Nazwisko")]
    [Required(ErrorMessage = "Nazwisko jest wymagane.")]
    [StringLength(70, ErrorMessage = "Nazwisko może mieć maksymalnie 70 znaków.")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "E-mail kontaktowy")]
    [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
    [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Data urodzenia")]
    [Required(ErrorMessage = "Data urodzenia jest wymagana.")]
    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
}