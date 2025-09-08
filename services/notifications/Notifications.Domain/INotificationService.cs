using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Notifications.Domain.Models;

namespace Notifications.Domain.Interfaces
{
    public interface INotificationService
    {
    Task<IEnumerable<Notification>> GetNotificationsAsync(Guid patientId);
    Task<Notification> GetNotificationByIdAsync(Guid notifId);
    Task SendNotificationAsync(Notification notification);
    Task DeleteNotificationAsync(Guid notifId);
    }

    public interface INotificationPreferenceService
    {
        Task<IEnumerable<NotificationPreference>> GetPreferencesAsync(Guid userId);
        Task SetPreferenceAsync(NotificationPreference preference);
    }
}
