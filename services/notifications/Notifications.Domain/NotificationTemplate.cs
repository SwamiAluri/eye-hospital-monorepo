using System;

namespace Notifications.Domain.Models
{
    public class NotificationTemplate
    {
        public Guid Id { get; set; }
        public string TemplateKey { get; set; } // e.g., booking_created
        public string Locale { get; set; } // e.g., en-US, hi-IN
        public string Content { get; set; } // Template body (with placeholders)
        [System.ComponentModel.DataAnnotations.EnumDataType(typeof(NotificationChannel))]
        public NotificationChannel Channel { get; set; }
        public string Version { get; set; } // Version string
        public bool Active { get; set; } // Is this template active?
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
