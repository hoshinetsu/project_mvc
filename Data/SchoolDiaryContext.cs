using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using project_mvc.Models;

namespace project_mvc.Data;

public class SchoolDiaryContext : IdentityDbContext<ApplicationUser>
{
    public SchoolDiaryContext(DbContextOptions<SchoolDiaryContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Student>(entity =>
        {
            entity.HasOne(s => s.User)
                .WithOne(u => u.Student)
                .HasForeignKey<Student>(s => s.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(s => s.UserId)
                .IsUnique();
        });
    }
}