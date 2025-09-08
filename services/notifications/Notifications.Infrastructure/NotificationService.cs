using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Notifications.Domain.Models;
using Notifications.Domain.Interfaces;
using Notifications.Infrastructure.Data;

namespace Notifications.Infrastructure.Services
{

    // This class delegates to EfNotificationService for actual implementation
    public class NotificationService : INotificationService
    {
        private readonly EfNotificationService _efService;
        public NotificationService(NotificationsDbContext db) { _efService = new EfNotificationService(db); }

    public Task<IEnumerable<Notification>> GetNotificationsAsync(Guid patientId) => _efService.GetNotificationsAsync(patientId);
    public Task<Notification> GetNotificationByIdAsync(Guid notifId) => _efService.GetNotificationByIdAsync(notifId);
    public Task SendNotificationAsync(Notification notification) => _efService.SendNotificationAsync(notification);
    public Task DeleteNotificationAsync(Guid notifId) => _efService.DeleteNotificationAsync(notifId);
    }


    // This class delegates to EfNotificationPreferenceService for actual implementation
    public class NotificationPreferenceService : INotificationPreferenceService
    {
        private readonly EfNotificationPreferenceService _efService;
        public NotificationPreferenceService(NotificationsDbContext db) { _efService = new EfNotificationPreferenceService(db); }

        public Task<IEnumerable<NotificationPreference>> GetPreferencesAsync(Guid userId) => _efService.GetPreferencesAsync(userId);
        public Task SetPreferenceAsync(NotificationPreference preference) => _efService.SetPreferenceAsync(preference);
    }
}
