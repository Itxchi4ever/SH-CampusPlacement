using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Infrastructure.Identity;

namespace SH_CampusPlacement.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Recruiter> Recruiters => Set<Recruiter>();
    public DbSet<Job> Jobs => Set<Job>();

    public DbSet<SH_CampusPlacement.Domain.Entities.Application> Applications
        => Set<SH_CampusPlacement.Domain.Entities.Application>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Student - Identity User relationship
        builder.Entity<Student>()
            .HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<Student>(s => s.IdentityUserId);

        // Recruiter - Identity User relationship
        builder.Entity<Recruiter>()
            .HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<Recruiter>(r => r.IdentityUserId);

        // Decimal precision
        builder.Entity<Student>()
            .Property(s => s.CGPA)
            .HasPrecision(4, 2);

        builder.Entity<Job>()
            .Property(j => j.Salary)
            .HasPrecision(18, 2);
    }
}