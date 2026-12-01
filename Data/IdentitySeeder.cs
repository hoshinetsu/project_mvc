using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using project_mvc.Models;

namespace project_mvc.Data;

public static class IdentitySeeder
{
    public static readonly string[] Roles = ["Admin", "Teacher", "Student"];

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var context = services.GetRequiredService<SchoolDiaryContext>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Nie udało się utworzyć roli '{role}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        await EnsureUserAsync(userManager, "admin", "Admin123!", "admin@szkola.local", "Admin");
        await EnsureUserAsync(userManager, "nauczyciel1", "Nauczyciel123!", "nauczyciel1@szkola.local", "Teacher");
        var studentUser = await EnsureUserAsync(userManager, "uczen1", "Uczen123!", "jan.kowalski@szkola.local", "Student");

        var hasLinkedStudent = await context.Students.AnyAsync(s => s.UserId == studentUser.Id);
        if (!hasLinkedStudent)
        {
            context.Students.Add(new Student
            {
                FirstName = "Jan",
                LastName = "Kowalski",
                Email = "jan.kowalski@szkola.local",
                DateOfBirth = new DateOnly(2008, 5, 14),
                UserId = studentUser.Id
            });

            await context.SaveChangesAsync();
        }
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string login,
        string password,
        string contactEmail,
        string role)
    {
        var user = await userManager.FindByNameAsync(login);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = login,
                Email = contactEmail
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Nie udało się utworzyć użytkownika '{login}': {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Nie udało się przypisać roli '{role}' użytkownikowi '{login}': {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
            }
        }

        return user;
    }
}
