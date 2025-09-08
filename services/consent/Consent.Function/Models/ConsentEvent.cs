using System;

namespace Consent.Function.Models
{
    public class ConsentEvent
    {
        public Guid ConsentId { get; set; }
        public string EventType { get; set; } // e.g., ConsentGranted, ConsentRevoked
        public DateTime Timestamp { get; set; }
        public string ActorId { get; set; }
        public string Details { get; set; } // JSON string for event details
    }
}
