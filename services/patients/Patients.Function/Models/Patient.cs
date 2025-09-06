using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Nodes;

namespace Patients.Function.Models
{
    [Table("patients", Schema = "patients")]
    public class Patient
    {
        [Key]
        [Column("patient_id")]
        public Guid PatientId { get; set; }

        [Required]
        [Column("mrn")]
        public string MRN { get; set; } = default!;

        [Required]
        [Column("name")]
        public string Name { get; set; } = default!;

        [Required]
        [Column("dob")]
        public DateTime DOB { get; set; }

        [Required]
        [Column("gender")]
        public string Gender { get; set; } = default!;

        [Column("email")]
        public string? Email { get; set; }

        [Column("mobile")]
        public string? Mobile { get; set; }

        [Column("address", TypeName = "jsonb")]
        public JsonObject? Address { get; set; }

        [Column("language_preference")]
        public string? LanguagePreference { get; set; }

        [Column("accessibility_settings", TypeName = "jsonb")]
        public JsonObject? AccessibilitySettings { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
