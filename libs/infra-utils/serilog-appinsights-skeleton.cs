using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    // Application Insights sink - get instrumentation key from Key Vault / config
    //.WriteTo.ApplicationInsights(<INSTRUMENTATION_KEY>, TelemetryConverter.Traces) // Uncomment and configure as needed
    .CreateLogger();

try
{
    var host = new HostBuilder()
        .ConfigureFunctionsWorkerDefaults()
        .ConfigureServices(services => {
            // add services
        })
        .UseSerilog()
        .Build();

    host.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Note: Store Application Insights instrumentation key in Key Vault and load at startup via configuration provider
// (e.g., Azure.Extensions.AspNetCore.Configuration.Secrets or environment variable populated from Key Vault at pod start).
