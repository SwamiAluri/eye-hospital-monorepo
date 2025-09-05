using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

// Build configuration to load secrets from Azure Key Vault
var config = new ConfigurationBuilder()
    .AddEnvironmentVariables()
    .AddAzureKeyVault(new Uri(Environment.GetEnvironmentVariable("KEYVAULT_URI")), new DefaultAzureCredential())
    .Build();

// Get Application Insights instrumentation key from Key Vault or env
var appInsightsKey = config["APPINSIGHTS_INSTRUMENTATIONKEY"];

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    //.WriteTo.ApplicationInsights(appInsightsKey, TelemetryConverter.Traces) // Uncomment and configure as needed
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

// Note: Set KEYVAULT_URI as an environment variable or use Workload Identity/CSI to mount secrets.
// The instrumentation key can be referenced as APPINSIGHTS_INSTRUMENTATIONKEY in Key Vault.
