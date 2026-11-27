using Microsoft.EntityFrameworkCore;
using SH_CampusPlacement.Domain.Entities;
namespace SH_CampusPlacement.Infrastructure.Data;

public class  ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Recruiter> Recruiters { get; set; } = null!;
    public DbSet<Job> Jobs { get; set; } = null!;
    public DbSet<SH_CampusPlacement.Domain.Entities.Application> Applications { get; set; } = null!;



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Job>()
            .Property(j => j.Salary)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Student>()
            .Property(s => s.CGPA)
            .HasPrecision(4, 2);
    }
}

