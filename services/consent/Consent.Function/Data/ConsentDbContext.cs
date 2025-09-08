using Microsoft.EntityFrameworkCore;

namespace Consent.Function.Data
{
    public class ConsentDbContext : DbContext
    {
        public ConsentDbContext(DbContextOptions<ConsentDbContext> options) : base(options) { }

        public DbSet<Models.ConsentLedger> Consents { get; set; }
        public DbSet<Models.ConsentEvent> ConsentEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.ConsentLedger>()
                .Property(e => e.DataElements)
                .HasColumnType("jsonb");
            modelBuilder.Entity<Models.ConsentLedger>()
                .Property(e => e.Provenance)
                .HasColumnType("jsonb");
            modelBuilder.Entity<Models.ConsentLedger>()
                .Property(e => e.CreatedAt)
                .HasColumnName("created_at");
            modelBuilder.Entity<Models.ConsentLedger>()
                .Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");
        }
    }
}
