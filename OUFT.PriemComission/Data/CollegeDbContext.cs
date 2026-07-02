using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Data
{
    public class CollegeDbContext : IdentityDbContext
    {
        public CollegeDbContext(DbContextOptions<CollegeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Abiturient> Abiturients { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<BenefitCategory> BenefitCategories { get; set; }
        public DbSet<ApplicationBenefit> ApplicationBenefits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Abiturient>()
                .HasIndex(a => new { a.LastName, a.FirstName, a.Patronymic })
                .HasDatabaseName("IX_Abiturients_FullName");

            modelBuilder.Entity<Specialty>()
                .HasIndex(s => s.Code)
                .IsUnique()
                .HasDatabaseName("IX_Specialties_Code");

            modelBuilder.Entity<Application>()
                .HasIndex(a => new { a.AbiturientId, a.SpecialtyId })
                .HasDatabaseName("IX_Applications_Abiturient_Specialty");

            modelBuilder.Entity<Application>()
                .Property(a => a.AverageScore)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Application>()
                .Property(a => a.TotalRatingScore)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Abiturient)
                .WithMany(a => a.Applications)
                .HasForeignKey(a => a.AbiturientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Specialty)
                .WithMany(s => s.Applications)
                .HasForeignKey(a => a.SpecialtyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.Application)
                .WithMany(a => a.Documents)
                .HasForeignKey(d => d.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BenefitCategory>()
    .HasIndex(b => b.Code)
    .IsUnique()
    .HasDatabaseName("IX_BenefitCategories_Code");

            modelBuilder.Entity<ApplicationBenefit>()
                .HasIndex(ab => new { ab.ApplicationId, ab.BenefitCategoryId })
                .IsUnique()
                .HasDatabaseName("IX_ApplicationBenefit_Unique");
        }
    }
}