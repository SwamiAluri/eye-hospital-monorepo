using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Interfaces;
using Notifications.Domain.Models;
using Notifications.Infrastructure.Data;

namespace Notifications.Infrastructure.Services
{
    public class EfNotificationService : INotificationService
    {
        private readonly NotificationsDbContext _db;
        public EfNotificationService(NotificationsDbContext db) { _db = db; }


        public async Task<IEnumerable<Notification>> GetNotificationsAsync(Guid patientId)
        {
            return await _db.Notifications.Where(n => n.PatientId == patientId).OrderByDescending(n => n.CreatedAt).ToListAsync();
        }


        public async Task<Notification> GetNotificationByIdAsync(Guid notifId)
        {
            return await _db.Notifications.FindAsync(notifId);
        }


    // MarkAsReadAsync removed: Notification model does not have ReadAt. Use Status field for read status.


        public async Task SendNotificationAsync(Notification notification)
        {
            notification.NotifId = Guid.NewGuid();
            notification.CreatedAt = DateTime.UtcNow;
            notification.Status = "pending";
            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteNotificationAsync(Guid notifId)
        {
            var notif = await _db.Notifications.FindAsync(notifId);
            if (notif != null)
            {
                _db.Notifications.Remove(notif);
                await _db.SaveChangesAsync();
            }
        }
    }

    public class EfNotificationPreferenceService : INotificationPreferenceService
    {
        private readonly NotificationsDbContext _db;
        public EfNotificationPreferenceService(NotificationsDbContext db) { _db = db; }

        public async Task<IEnumerable<NotificationPreference>> GetPreferencesAsync(Guid userId)
        {
            return await _db.NotificationPreferences.Where(p => p.UserId == userId).ToListAsync();
        }

        public async Task SetPreferenceAsync(NotificationPreference preference)
        {
            var existing = await _db.NotificationPreferences.FirstOrDefaultAsync(p => p.UserId == preference.UserId && p.Category == preference.Category && p.Channel == preference.Channel);
            if (existing != null)
            {
                existing.Enabled = preference.Enabled;
                existing.Locale = preference.Locale;
                existing.QuietHours = preference.QuietHours;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                preference.Id = Guid.NewGuid();
                preference.UpdatedAt = DateTime.UtcNow;
                _db.NotificationPreferences.Add(preference);
            }
            await _db.SaveChangesAsync();
        }
    }
}
