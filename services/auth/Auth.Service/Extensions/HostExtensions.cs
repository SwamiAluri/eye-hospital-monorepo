using Microsoft.Extensions.Hosting;
using Auth.Service.Services;

namespace Auth.Service.Extensions
{
    public static class HostExtensions
    {
        public static IHost MigrateAndSeed(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;
            var config = services.GetRequiredService<IConfiguration>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("HostExtensions");

            // Run async tasks synchronously here (startup)
            SeedData.EnsureSeedDataAsync(services, config, logger).GetAwaiter().GetResult();
            return host;
        }
    }
}
