using System;
using System.ComponentModel.DataAnnotations;

namespace Notifications.Domain.Models
{
    public enum NotificationType { reminder, alert, critical, digest }
    public enum NotificationChannel { push, sms, email, whatsapp, ivr, inapp }
    public enum NotificationStatus { queued, sent, delivered, read, failed, scheduled }
    public enum NotificationPriority { normal, high }

    public class Notification
    {
        public Guid NotifId { get; set; } // PK
        public Guid? RequestId { get; set; }
        public Guid PatientId { get; set; }
        public string EntityType { get; set; }
        public Guid? EntityId { get; set; }
        [EnumDataType(typeof(NotificationType))]
        public NotificationType Type { get; set; }
        [EnumDataType(typeof(NotificationChannel))]
        public NotificationChannel Channel { get; set; }
        public string TemplateKey { get; set; }
        public string TemplateVersion { get; set; }
        public string Content { get; set; } // JSON string
        public string TemplateData { get; set; } // JSON string
        [EnumDataType(typeof(NotificationStatus))]
        public NotificationStatus Status { get; set; }
        public string ProviderResponse { get; set; } // JSON string
        public string ProviderMessageId { get; set; }
        [EnumDataType(typeof(NotificationPriority))]
        public NotificationPriority Priority { get; set; }
        public DateTime? SendAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
