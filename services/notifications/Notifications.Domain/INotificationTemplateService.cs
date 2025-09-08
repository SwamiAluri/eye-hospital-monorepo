using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Notifications.Domain.Models;

namespace Notifications.Domain.Interfaces
{
    public interface INotificationTemplateService
    {
        Task<IEnumerable<NotificationTemplate>> GetTemplatesAsync();
        Task<NotificationTemplate> GetTemplateByIdAsync(Guid id);
        Task<NotificationTemplate> CreateTemplateAsync(NotificationTemplate template);
        Task<NotificationTemplate> UpdateTemplateAsync(NotificationTemplate template);
        Task DeleteTemplateAsync(Guid id);
    }
}
