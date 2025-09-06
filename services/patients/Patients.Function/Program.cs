using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Patients.Function.Services;
using Patients.Function;

var host = new Microsoft.Extensions.Hosting.HostBuilder()
	.ConfigureFunctionsWorkerDefaults()
	.ConfigureServices((context, services) =>
	{
		// Register AuditServiceClient with placeholder URL
		services.AddHttpClient<AuditServiceClient>();
		services.AddSingleton(sp =>
			new AuditServiceClient(
				sp.GetRequiredService<HttpClient>(),
				context.Configuration["AuditService:Url"] ?? "https://audit-service/api/audit"));
		// Register EF Core DbContextFactory with PostgreSQL
		services.AddDbContextFactory<Patients.Function.Data.PatientsDbContext>(options =>
			options.UseNpgsql(context.Configuration["ConnectionStrings:DefaultConnection"]));
		services.AddHostedService<Worker>();
	})
	.Build();

host.Run();
