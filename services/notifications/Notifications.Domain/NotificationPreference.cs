using System;

namespace Notifications.Domain.Models
{
    public class NotificationPreference
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Category { get; set; }
        [System.ComponentModel.DataAnnotations.EnumDataType(typeof(NotificationChannel))]
        public NotificationChannel Channel { get; set; }
        public bool Enabled { get; set; }
        public string Locale { get; set; }
        public string QuietHours { get; set; } // JSON string for DND/quiet hours
        public bool Dnd { get; set; } // Do Not Disturb
        public bool Optin { get; set; } // User opt-in
        public bool Legal { get; set; } // Legal consent
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
