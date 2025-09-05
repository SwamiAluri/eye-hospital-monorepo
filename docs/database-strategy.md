# Database Strategy & EF Core Tips

- **Database**: Use managed Postgres (e.g., AWS RDS) for production. Each microservice should have its own schema/database (bounded context).
- **EF Core Migrations**: Store migrations in each service's folder (e.g., `services/appointments/Appointments.Function/Migrations`).
- **Connection Strings**:
  - **Production**: Inject from Azure Key Vault (via managed identity, CSI, or environment variable populated at pod start). See [Security & Operational Notes](security-operational-notes.md) for details on managed identity and secret management.
  - **Development**: Use environment variables (e.g., `ConnectionStrings__Default=Host=localhost;Username=dev;Password=dev;Database=appointments_dev`).

## Example: EF Core Migration Commands (run in each service folder)

```
dotnet ef migrations add InitialCreate --project Appointments.Function.csproj --output-dir Migrations
```

## Example: appsettings.Development.json

```
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Username=dev;Password=dev;Database=appointments_dev"
  }
}
```

## Example: appsettings.Production.json (Key Vault or env-injected)

---
**Security & Operational Notes:**
- Use [Azure Workload Identity](https://learn.microsoft.com/en-us/azure/aks/workload-identity-overview) or pod-identity for AKS pods to access Key Vault.
- Never store long-lived secrets in GitHub. Use Key Vault for prod/SIT/UAT, GitHub Secrets/env vars for dev.
- Integrate GitHub Actions with Azure using OIDC for short-lived auth.
- For scaling, use AKS + KEDA if event-driven autoscaling is needed.
- See [docs/security-operational-notes.md](security-operational-notes.md) for full guidance.

```
{
  "ConnectionStrings": {
    "Default": "<to be injected from Key Vault or environment>"
  }
}
```

## Example: Using Configuration in Program.cs

```
var builder = new HostBuilder()
    .ConfigureAppConfiguration((context, config) => {
        config.AddJsonFile("appsettings.json", optional: true)
              .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true)
              .AddEnvironmentVariables();
    })
    // ...
```

> **Tip:** Use [Azure.Extensions.AspNetCore.Configuration.Secrets](https://learn.microsoft.com/en-us/azure/developer/dotnet/aspire/key-vault/configuration-provider) for Key Vault integration.
