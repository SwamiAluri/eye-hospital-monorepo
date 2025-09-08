using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Interfaces;
using Notifications.Domain.Models;
using Notifications.Infrastructure.Data;

namespace Notifications.Infrastructure.Services
{
    public class EfNotificationTemplateService : INotificationTemplateService
    {
        private readonly NotificationsDbContext _db;
        public EfNotificationTemplateService(NotificationsDbContext db) { _db = db; }

        public async Task<IEnumerable<NotificationTemplate>> GetTemplatesAsync()
            => await _db.NotificationTemplates.ToListAsync();

        public async Task<NotificationTemplate> GetTemplateByIdAsync(Guid id)
            => await _db.NotificationTemplates.FindAsync(id);

        public async Task<NotificationTemplate> CreateTemplateAsync(NotificationTemplate template)
        {
            template.Id = Guid.NewGuid();
            template.CreatedAt = DateTime.UtcNow;
            template.UpdatedAt = DateTime.UtcNow;
            _db.NotificationTemplates.Add(template);
            await _db.SaveChangesAsync();
            return template;
        }

        public async Task<NotificationTemplate> UpdateTemplateAsync(NotificationTemplate template)
        {
            var existing = await _db.NotificationTemplates.FindAsync(template.Id);
            if (existing == null) return null;
            existing.TemplateKey = template.TemplateKey;
            existing.Locale = template.Locale;
            existing.Content = template.Content;
            existing.Channel = template.Channel;
            existing.Version = template.Version;
            existing.Active = template.Active;
            existing.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteTemplateAsync(Guid id)
        {
            var template = await _db.NotificationTemplates.FindAsync(id);
            if (template != null)
            {
                _db.NotificationTemplates.Remove(template);
                await _db.SaveChangesAsync();
            }
        }
    }
}
