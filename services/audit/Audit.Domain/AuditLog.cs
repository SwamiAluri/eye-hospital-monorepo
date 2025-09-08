// AuditLog entity for audit-service
using System;
using System.Text.Json.Nodes;

namespace Audit.Domain.Models
{
    public class AuditLog
    {
        public Guid AuditId { get; set; }
        public Guid? PatientId { get; set; }
        public Guid? ActorId { get; set; }
        public string ActorRole { get; set; } = null!;
        public string EntityType { get; set; } = null!;
        public Guid? EntityId { get; set; }
        public string Action { get; set; } = null!;
        public JsonObject? Details { get; set; }
        public string? IpAddress { get; set; }
        public JsonObject? Provenance { get; set; }
        public string? CorrelationId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public string? PrevHash { get; set; }
        public string? Hash { get; set; }
    }
}
