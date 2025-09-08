using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Notifications.Domain.Models;
using Notifications.Infrastructure.Data;
using Notifications.Infrastructure.Services;

namespace Notifications.Tests
{
    public class NotificationServiceTests
    {
        private NotificationsDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<NotificationsDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new NotificationsDbContext(options);
        }

        [Fact]
        public async Task Can_Add_And_Get_Notification()
        {
            var db = GetDbContext();
            var service = new EfNotificationService(db);
            var notif = new Notification
            {
                UserId = Guid.NewGuid(),
                Category = "test",
                Title = "Test Title",
                Message = "Test Message",
                Channel = "email"
            };
            await service.SendNotificationAsync(notif);
            var notifs = await service.GetNotificationsAsync(notif.UserId);
            Assert.Single(notifs);
        }

        [Fact]
        public async Task Can_Set_And_Get_Preference()
        {
            var db = GetDbContext();
            var service = new EfNotificationPreferenceService(db);
            var pref = new NotificationPreference
            {
                UserId = Guid.NewGuid(),
                Category = "test",
                Channel = "email",
                Enabled = true,
                Locale = "en-US",
                QuietHours = "{}"
            };
            await service.SetPreferenceAsync(pref);
            var prefs = await service.GetPreferencesAsync(pref.UserId);
            Assert.Single(prefs);
        }
    }
}
