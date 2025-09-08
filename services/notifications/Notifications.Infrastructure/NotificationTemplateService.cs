using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Notifications.Domain.Models;
using Notifications.Domain.Interfaces;
using Notifications.Infrastructure.Data;

namespace Notifications.Infrastructure.Services
{
    public class NotificationTemplateService : INotificationTemplateService
    {
        private readonly EfNotificationTemplateService _efService;
        public NotificationTemplateService(NotificationsDbContext db) { _efService = new EfNotificationTemplateService(db); }

        public Task<IEnumerable<NotificationTemplate>> GetTemplatesAsync() => _efService.GetTemplatesAsync();
        public Task<NotificationTemplate> GetTemplateByIdAsync(Guid id) => _efService.GetTemplateByIdAsync(id);
        public Task<NotificationTemplate> CreateTemplateAsync(NotificationTemplate template) => _efService.CreateTemplateAsync(template);
        public Task<NotificationTemplate> UpdateTemplateAsync(NotificationTemplate template) => _efService.UpdateTemplateAsync(template);
        public Task DeleteTemplateAsync(Guid id) => _efService.DeleteTemplateAsync(id);
    }
}
