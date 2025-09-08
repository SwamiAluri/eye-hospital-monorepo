using System;
using System.ComponentModel.DataAnnotations;

namespace Consent.Function.Models
{
    public class ConsentLedger
    {
        [Key]
        public Guid ConsentId { get; set; }
        [Required]
        public Guid PatientId { get; set; }
        [Required]
        [RegularExpression("record|insurance|trial|family|location|emergency|research|sharing")]
        public string EntityType { get; set; }
        public Guid? EntityId { get; set; }
        // Store as JSON string for JSONB
        public string DataElements { get; set; } // JSON array
        public string PurposeOfUse { get; set; }
        [Required]
        [RegularExpression("granted|revoked|expired")]
        public string Status { get; set; }
        public string PolicyVersion { get; set; }
        public Guid? ActorId { get; set; }
        public string Provenance { get; set; } // JSON object
        public DateTime? GrantedAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string RevokeReason { get; set; }
        public string Metadata { get; set; } // JSON string for extra info
    }
}
