using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore;
using Patients.Function.Models;

namespace Patients.Function.Data
{
    public class PatientsDbContext : DbContext
    {
        public PatientsDbContext(DbContextOptions<PatientsDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Indexes
            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.MRN)
                .HasDatabaseName("idx_patients_mrn");
            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.Email)
                .HasDatabaseName("idx_patients_email");
            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.Mobile)
                .HasDatabaseName("idx_patients_mobile");
        }
    }
}
