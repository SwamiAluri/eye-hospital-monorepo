// AuditDbContext for audit-service
using Audit.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Audit.Infrastructure
{
    public class AuditDbContext : DbContext
    {
        public AuditDbContext(DbContextOptions<AuditDbContext> options) : base(options) { }

        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("audit");
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("audit_logs");
                entity.HasKey(e => e.AuditId);
                entity.Property(e => e.AuditId).HasColumnName("audit_id");
                entity.Property(e => e.PatientId).HasColumnName("patient_id");
                entity.Property(e => e.ActorId).HasColumnName("actor_id");
                entity.Property(e => e.ActorRole).HasColumnName("actor_role");
                entity.Property(e => e.EntityType).HasColumnName("entity_type");
                entity.Property(e => e.EntityId).HasColumnName("entity_id");
                entity.Property(e => e.Action).HasColumnName("action");
                entity.Property(e => e.Details).HasColumnName("details");
                entity.Property(e => e.IpAddress).HasColumnName("ip_address");
                entity.Property(e => e.Provenance).HasColumnName("provenance");
                entity.Property(e => e.CorrelationId).HasColumnName("correlation_id");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.PrevHash).HasColumnName("prev_hash");
                entity.Property(e => e.Hash).HasColumnName("hash");
            });
        }
    }
}
