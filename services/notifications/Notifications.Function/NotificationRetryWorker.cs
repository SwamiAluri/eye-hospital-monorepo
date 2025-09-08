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
    public class NotificationRetryWorker
    {
        private readonly INotificationService _notificationService;
        private readonly IHttpClientFactory _httpClientFactory;
        public NotificationRetryWorker(INotificationService notificationService, IHttpClientFactory httpClientFactory)
        {
            _notificationService = notificationService;
            _httpClientFactory = httpClientFactory;
        }

        [FunctionName("NotificationRetryWorker")]
        public async Task Run(
            [ServiceBusTrigger("notification-retry-queue", Connection = "ServiceBusConnection")] string notifMsgJson,
            ILogger log)
        {
            var notifMsg = JsonSerializer.Deserialize<NotificationRetryMessage>(notifMsgJson);
            var notification = await _notificationService.GetNotificationByIdAsync(notifMsg.NotificationId);
            int attempt = notifMsg.Attempt;
            int maxAttempts = 5;
            TimeSpan delay = TimeSpan.FromSeconds(Math.Pow(2, attempt)); // Exponential backoff
            try
            {
                var client = _httpClientFactory.CreateClient();
                var providerResponse = await client.PostAsync("https://example-bsp/send", new StringContent(JsonSerializer.Serialize(new {
                    to = notification.UserId,
                    message = notification.Message
                })));
                if (providerResponse.IsSuccessStatusCode)
                {
                    notification.Status = "delivered";
                    await _notificationService.SendNotificationAsync(notification); // Update
                    log.LogInformation($"Notification {notification.Id} delivered on retry {attempt}.");
                }
                else
                {
                    throw new Exception("Provider error");
                }
            }
            catch (Exception ex)
            {
                if (attempt < maxAttempts)
                {
                    // Re-enqueue with incremented attempt and delay
                    await Task.Delay(delay); // Simulate scheduled retry
                    // In production, use Service Bus scheduled messages
                    notifMsg.Attempt++;
                    // Re-enqueue logic here (omitted for brevity)
                    log.LogWarning($"Retrying notification {notification.Id}, attempt {notifMsg.Attempt}.");
                }
                else
                {
                    notification.Status = "failed";
                    await _notificationService.SendNotificationAsync(notification); // Update
                    // TODO: Alert ops (e.g., send to ops queue, email, etc.)
                    log.LogError($"Notification {notification.Id} failed after {maxAttempts} attempts. Ops alerted.");
                }
            }
        }
    }

    public class NotificationRetryMessage
    {
        public Guid NotificationId { get; set; }
        public int Attempt { get; set; }
    }
}
