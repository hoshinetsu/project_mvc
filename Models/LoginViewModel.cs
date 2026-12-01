using System.ComponentModel.DataAnnotations;

namespace project_mvc.Models;

public class LoginViewModel
{
    [Display(Name = "Login")]
    [Required(ErrorMessage = "Login jest wymagany.")]
    public string Login { get; set; } = string.Empty;

    [Display(Name = "Hasło")]
    [Required(ErrorMessage = "Hasło jest wymagane.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Zapamiętaj mnie")]
    public bool RememberMe { get; set; }
}
