using System;
using System.Threading.Tasks;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Notifications.Domain.Models;
using Notifications.Domain.Interfaces;
using System.Text.Json;
using System.Net.Http;

namespace Notifications.Function
{
    public class NotificationRouterFunction
    {
        private readonly INotificationService _notificationService;
        private readonly INotificationPreferenceService _preferenceService;
        private readonly IHttpClientFactory _httpClientFactory;
        public NotificationRouterFunction(INotificationService notificationService, INotificationPreferenceService preferenceService, IHttpClientFactory httpClientFactory)
        {
            _notificationService = notificationService;
            _preferenceService = preferenceService;
            _httpClientFactory = httpClientFactory;
        }

        // Triggered by messages in the notification-queue
        [FunctionName("RouteNotificationByPreference")]
        public async Task Run(
            [ServiceBusTrigger("notification-queue", Connection = "ServiceBusConnection")] string notifMsgJson,
            ILogger log)
        {
            var notifMsg = JsonSerializer.Deserialize<NotificationQueueMessage>(notifMsgJson);
            // Fetch notification and preferences
            var notification = await _notificationService.GetNotificationByIdAsync(notifMsg.NotificationId);
            // Scheduling: only process if SendAt is null or due
            if (notification.SendAt.HasValue && notification.SendAt.Value > DateTime.UtcNow)
            {
                // Not due yet, re-enqueue or skip
                log.LogInformation($"Notification {notification.Id} scheduled for {notification.SendAt}, skipping for now.");
                return;
            }
            var prefs = await _preferenceService.GetPreferencesAsync(notification.UserId);
            // Quiet hours (DND) logic
            var pref = prefs?.FirstOrDefault(p => p.Channel == "whatsapp" && p.Enabled);
            bool isCritical = notification.Category == "critical";
            if (pref != null && !string.IsNullOrEmpty(pref.QuietHours) && !isCritical)
            {
                // Assume QuietHours is JSON: { "start": "22:00", "end": "07:00" }
                var qh = System.Text.Json.JsonSerializer.Deserialize<QuietHours>(pref.QuietHours);
                var now = DateTime.UtcNow.TimeOfDay;
                var start = TimeSpan.Parse(qh.start);
                var end = TimeSpan.Parse(qh.end);
                bool inQuiet = start < end ? (now >= start && now < end) : (now >= start || now < end);
                if (inQuiet)
                {
                    // Postpone send (in production, re-enqueue with scheduled time)
                    log.LogInformation($"Notification {notification.Id} postponed due to quiet hours.");
                    notification.Status = "postponed";
                    await _notificationService.SendNotificationAsync(notification); // Update
                    return;
                }
            }
            // Localization: select template by locale
            var locale = pref?.Locale ?? "en-US";
            var templateKey = notification.TemplateKey ?? "booking_created";
            var data = new System.Collections.Generic.Dictionary<string, string> { { "bookingId", notification.Id.ToString() } };
            var localizedBody = TemplateService.Render(templateKey, locale, data);
            // Example: route to WhatsApp if preferred and BSP configured
            if (pref != null)
            {
                // Simulate sending to WhatsApp BSP
                var client = _httpClientFactory.CreateClient();
                var providerResponse = await client.PostAsync("https://example-bsp/send", new StringContent(System.Text.Json.JsonSerializer.Serialize(new {
                    to = notification.UserId,
                    message = localizedBody
                })));
                var responseContent = await providerResponse.Content.ReadAsStringAsync();
                // Store provider message id/response (simulate)
                notification.Status = providerResponse.IsSuccessStatusCode ? "delivered" : "failed";
                notification.ProviderMessageId = Guid.NewGuid().ToString(); // Simulated
                notification.ProviderResponse = responseContent;
                await _notificationService.SendNotificationAsync(notification); // Update notification
                log.LogInformation($"Notification {notification.Id} routed to WhatsApp BSP. Status: {notification.Status}");
            }
            else
            {
                log.LogInformation($"No WhatsApp preference or BSP not configured for notification {notification.Id}");
            }
        }
    }

    public class NotificationQueueMessage
    {
        public Guid NotificationId { get; set; }
        public Guid UserId { get; set; }
        public string TemplateKey { get; set; }
    }

    public class QuietHours
    {
        public string start { get; set; }
        public string end { get; set; }
    }
}
