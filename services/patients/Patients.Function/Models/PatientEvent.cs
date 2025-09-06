using System;
using System.Collections.Generic;

namespace Patients.Function.Models
{
    public class PatientEvent
    {
        public Guid PatientId { get; set; }
        public string MRN { get; set; } = default!;
        public List<string> UpdatedFields { get; set; } = new();
        public DateTime Timestamp { get; set; }
        public string EventType { get; set; } = default!; // "PatientCreated" or "PatientUpdated"
    }
}
