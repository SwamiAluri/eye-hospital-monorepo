
        [FunctionName("DeleteNotification")]
        public async Task<IActionResult> DeleteNotification(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "notifications/{notificationId}")] HttpRequest req,
            Guid notificationId,
            ILogger log)
        {
            await _notificationService.DeleteNotificationAsync(notificationId);
            return new OkResult();
        }

        [FunctionName("GetNotificationMetrics")]
        public async Task<IActionResult> GetNotificationMetrics(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "notifications/metrics")] HttpRequest req,
            ILogger log)
        {
            // Example: count by status and total
            var all = await _notificationService.GetAllNotificationsAsync();
            var metrics = all
                .GroupBy(n => n.Status)
                .ToDictionary(g => g.Key, g => g.Count());
            metrics["total"] = all.Count();
            return new OkObjectResult(metrics);
        }



using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Notifications.Domain.Interfaces;
using Notifications.Domain.Models;

namespace Notifications.Function
{
    public class NotificationFunctions
    {
        private readonly INotificationService _notificationService;
        private readonly INotificationPreferenceService _preferenceService;

        // In-memory adapter config store (for demo; use DB in production)
        private static readonly Dictionary<string, AdapterConfig> _adapters = new();

        [FunctionName("RegisterAdapter")]
        public async Task<IActionResult> RegisterAdapter(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "adapters/register")] HttpRequest req,
            ILogger log)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var config = System.Text.Json.JsonSerializer.Deserialize<AdapterConfig>(body);
            if (config == null || string.IsNullOrEmpty(config.Name) || string.IsNullOrEmpty(config.Type))
                return new BadRequestObjectResult("Missing required fields");
            _adapters[config.Name] = config;
            return new OkObjectResult(new { status = "registered", adapter = config });
        }

        [FunctionName("GetAdapters")]
        public IActionResult GetAdapters(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "adapters")] HttpRequest req,
            ILogger log)
        {
            return new OkObjectResult(_adapters.Values);
        }



        [FunctionName("WebhookDelivery")]
        public async Task<IActionResult> WebhookDelivery(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notifications/webhook-delivery")] HttpRequest req,
            ILogger log)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var webhook = System.Text.Json.JsonSerializer.Deserialize<WebhookDeliveryRequest>(body);
            if (webhook == null || webhook.notification_id == Guid.Empty || string.IsNullOrEmpty(webhook.status))
                return new BadRequestObjectResult("Missing required fields");

            // Update notification status in DB
            await _notificationService.UpdateDeliveryStatusAsync(webhook.notification_id, webhook.status, webhook.provider_message_id, webhook.details);
            return new OkResult();
        }



        [FunctionName("EnqueueNotification")]
        public async Task<IActionResult> EnqueueNotification(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notifications")] HttpRequest req,
            [ServiceBus("notification-queue", Connection = "ServiceBusConnection")] IAsyncCollector<string> notificationQueue,
            ILogger log)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            NotificationEnqueueRequest payload;
            try
            {
                payload = System.Text.Json.JsonSerializer.Deserialize<NotificationEnqueueRequest>(body);
            }
            catch
            {
                return new BadRequestObjectResult("Invalid payload");
            }
            // Validate required fields
            if (payload == null || payload.patient_id == Guid.Empty || string.IsNullOrEmpty(payload.type) || string.IsNullOrEmpty(payload.template_key))
                return new BadRequestObjectResult("Missing required fields");


            // JWT auth validation
            string authHeader = req.Headers["Authorization"];
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return new UnauthorizedResult();
            var token = authHeader.Substring("Bearer ".Length).Trim();
            try
            {
                var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                // Optionally: validate claims, expiry, audience, etc.
                if (jwt.ValidTo < DateTime.UtcNow)
                    return new UnauthorizedResult();
            }
            catch
            {
                return new UnauthorizedResult();
            }

            // Resolve channels: combine requested and patient prefs (simplified)
            var prefs = await _preferenceService.GetPreferencesAsync(payload.patient_id);
            var finalChannels = payload.channels?.Count > 0 ? payload.channels : prefs?.Where(p => p.Enabled).Select(p => p.Channel).ToList();
            if (finalChannels == null || finalChannels.Count == 0)
                return new BadRequestObjectResult("No channels resolved");

            // Idempotency check
            var notification = new Notification
            {
                UserId = payload.patient_id,
                Category = payload.entity_type,
                Channel = string.Join(",", finalChannels),
                Status = "queued",
                Metadata = System.Text.Json.JsonSerializer.Serialize(payload),
                IdempotencyKey = payload.idempotency_key,
                CreatedAt = DateTime.UtcNow
            };
            await _notificationService.SendNotificationAsync(notification);

            // Publish NotificationCreated event
            var sbConn = Environment.GetEnvironmentVariable("ServiceBusConnection");
            var topic = Environment.GetEnvironmentVariable("NotificationEventsTopic") ?? "notification-events";
            var publisher = new NotificationEventPublisher(sbConn, topic);
            await publisher.PublishEventAsync(new {
                notification_id = notification.Id,
                user_id = notification.UserId,
                category = notification.Category,
                channel = notification.Channel,
                status = notification.Status,
                created_at = notification.CreatedAt
            }, "NotificationCreated");

            // Enqueue for processing
            var notifMsg = System.Text.Json.JsonSerializer.Serialize(new { notification.Id, notification.UserId, notification.Category, notification.Channel });
            await notificationQueue.AddAsync(notifMsg);
            return new OkObjectResult(new { notification_id = notification.Id, status = "queued" });
        }

        public class NotificationEnqueueRequest
        {
            public Guid patient_id { get; set; }
            public string entity_type { get; set; }
            public Guid? entity_id { get; set; }
            public string type { get; set; }
            public List<string> channels { get; set; }
            public string template_key { get; set; }
            public Dictionary<string, object> template_data { get; set; }
            public DateTime? send_at { get; set; }
            public string priority { get; set; }
            public string idempotency_key { get; set; }
        }
        private readonly INotificationService _notificationService;
        private readonly INotificationPreferenceService _preferenceService;

        public NotificationFunctions(INotificationService notificationService, INotificationPreferenceService preferenceService)
        {
            _notificationService = notificationService;
            _preferenceService = preferenceService;
        }

        [FunctionName("GetNotifications")]
        public async Task<IActionResult> GetNotifications(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "notifications/{userId}")] HttpRequest req,
            Guid userId,
            ILogger log)
        {
            var notifications = await _notificationService.GetNotificationsAsync(userId);
            return new OkObjectResult(notifications);
        }

        [FunctionName("MarkNotificationRead")]
        public async Task<IActionResult> MarkNotificationRead(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notifications/{notificationId}/read")] HttpRequest req,
            Guid notificationId,
            ILogger log)
        {
            await _notificationService.MarkAsReadAsync(notificationId);
            return new OkResult();
        }

        [FunctionName("GetNotificationPreferences")]
        public async Task<IActionResult> GetNotificationPreferences(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "notification-preferences/{userId}")] HttpRequest req,
            Guid userId,
            ILogger log)
        {
            var prefs = await _preferenceService.GetPreferencesAsync(userId);
            return new OkObjectResult(prefs);
        }

        [FunctionName("SetNotificationPreference")]
        public async Task<IActionResult> SetNotificationPreference(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notification-preferences")] HttpRequest req,
            ILogger log)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var pref = System.Text.Json.JsonSerializer.Deserialize<NotificationPreference>(body);
            await _preferenceService.SetPreferenceAsync(pref);
            return new OkResult();
        }
    }
}
