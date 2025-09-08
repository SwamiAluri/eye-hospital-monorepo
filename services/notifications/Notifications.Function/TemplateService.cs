using System.Collections.Generic;

namespace Notifications.Function
{
    public static class TemplateService
    {
        // Simulated in-memory template store
        private static readonly Dictionary<string, Dictionary<string, string>> Templates = new()
        {
            { "booking_created", new Dictionary<string, string>
                {
                    { "en-US", "Your booking {bookingId} is confirmed." },
                    { "hi-IN", "आपकी बुकिंग {bookingId} की पुष्टि हो गई है।" }
                }
            }
        };

        public static string Render(string templateKey, string locale, Dictionary<string, string> data)
        {
            if (!Templates.TryGetValue(templateKey, out var localized))
                return $"[Missing template: {templateKey}]";
            if (!localized.TryGetValue(locale, out var template))
                template = localized.ContainsKey("en-US") ? localized["en-US"] : localized.Values.First();
            foreach (var kv in data)
                template = template.Replace($"{{{kv.Key}}}", kv.Value);
            return template;
        }
    }
}
