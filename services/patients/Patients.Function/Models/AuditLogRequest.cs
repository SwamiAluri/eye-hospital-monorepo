using System;
using System.Collections.Generic;

namespace Patients.Function.Models
{
    public class AuditLogRequest
    {
        public Guid PatientId { get; set; }
        public string Field { get; set; } = default!;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string UserId { get; set; } = default!;
        public DateTime Timestamp { get; set; }
    }
}
