using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using aspnetWebApp.Models;
using System.Text.Json;

namespace aspnetWebApp.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext (
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Student> Students { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // массив технологий храним в одной колонке как JSON;
        // ValueComparer нужен, чтобы EF правильно замечал изменения в массиве
        var technologiesComparer = new ValueComparer<string[]>(
            (left, right) => (left ?? Array.Empty<string>()).SequenceEqual(right ?? Array.Empty<string>()),
            technologies => technologies.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            technologies => technologies.ToArray());

        builder.Entity<Student>()
            .Property(student => student.Technologies)
            .HasConversion(
                technologies => JsonSerializer.Serialize(
                    technologies,
                    (JsonSerializerOptions?)null
                ),
                technologies =>JsonSerializer.Deserialize<string[]>(
                    technologies,
                    (JsonSerializerOptions?)null
                ) ?? Array.Empty<string>(),
                technologiesComparer
            );
        builder.Entity<Student>()
        .HasOne(student => student.User)
        .WithMany()
        .HasForeignKey(student => student.UserId)
        .OnDelete(DeleteBehavior.Cascade);
    }

}
