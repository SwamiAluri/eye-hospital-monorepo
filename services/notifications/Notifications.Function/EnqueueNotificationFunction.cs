using System;
using System.Threading.Tasks;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Notifications.Domain.Models;
using Notifications.Domain.Interfaces;
using System.Text.Json;

namespace Notifications.Function
{
    public class EnqueueNotificationFunction
    {
        private readonly INotificationService _notificationService;
        private readonly INotificationPreferenceService _preferenceService;
        public EnqueueNotificationFunction(INotificationService notificationService, INotificationPreferenceService preferenceService)
        {
            _notificationService = notificationService;
            _preferenceService = preferenceService;
        }

        // Triggered by a BookingCreated event from a Service Bus topic/queue
        [FunctionName("EnqueueNotificationOnBookingCreated")]
        public async Task Run(
            [ServiceBusTrigger("booking-events", "notifications", Connection = "ServiceBusConnection")] string bookingEventJson,
            [ServiceBus("notification-queue", Connection = "ServiceBusConnection")] IAsyncCollector<string> notificationQueue,
            ILogger log)
        {
            // 1. Parse event
            var bookingEvent = JsonSerializer.Deserialize<BookingCreatedEvent>(bookingEventJson);
            // 2. Check notification rules and patient preferences (simplified)
            var prefs = await _preferenceService.GetPreferencesAsync(bookingEvent.PatientId);
            // TODO: Check template exists and preferences allow
            bool shouldNotify = true; // Replace with real rule check
            if (!shouldNotify)
            {
                log.LogInformation($"No notification needed for booking {bookingEvent.BookingId}");
                return;
            }
            // 3. Create notification in DB with status='queued'
            var notification = new Notification
            {
                UserId = bookingEvent.PatientId,
                TemplateKey = "booking_created",
                Status = "queued",
                Content = new NotificationContent { Title = "Booking Created", Body = $"Your booking {bookingEvent.BookingId} is confirmed." },
                CreatedAt = DateTime.UtcNow
            };
            await _notificationService.SendNotificationAsync(notification);
            // 4. Enqueue message for downstream processing
            var notifMsg = JsonSerializer.Serialize(new { notification.Id, notification.UserId, notification.TemplateKey });
            await notificationQueue.AddAsync(notifMsg);
            log.LogInformation($"Notification {notification.Id} enqueued for booking {bookingEvent.BookingId}");
        }
    }

    // Example event contract
    public class BookingCreatedEvent
    {
        public Guid BookingId { get; set; }
        public Guid PatientId { get; set; }
        // ...other fields
    }
}
