
using Microsoft.EntityFrameworkCore;
using PlacementManagement.Domain.Entities;

namespace PlacementManagement.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Company>()
            .ToTable("tblcompanies", "erpsystem");

        modelBuilder.Entity<Company>()
            .HasKey(x => x.CompanyId);

        modelBuilder.Entity<JobVacancy>()
            .ToTable("tblJobVacancies", "erpsystem");

        modelBuilder.Entity<JobVacancy>()
            .HasKey(x => x.JobId);

        modelBuilder.Entity<JobApplication>()
            .ToTable("tblJobApplications", "erpsystem");

        modelBuilder.Entity<JobApplication>()
            .HasKey(x => x.ApplicationId);
    }



    public DbSet<Company> Companies { get; set; }

    public DbSet<JobVacancy> JobVacancies { get; set; }

    public DbSet<JobApplication> JobApplications { get; set; }
}
