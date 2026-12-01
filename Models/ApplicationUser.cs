using Microsoft.AspNetCore.Identity;

namespace project_mvc.Models;

public class ApplicationUser : IdentityUser
{
    public Student? Student { get; set; }
}
