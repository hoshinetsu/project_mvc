using Microsoft.EntityFrameworkCore;
using project_mvc.Models;

namespace project_mvc.Data;

public class SchoolDiaryContext : DbContext
{
    public SchoolDiaryContext(DbContextOptions<SchoolDiaryContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
}