
using System;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Interfaces;
using Notifications.Infrastructure.Data;
using Notifications.Infrastructure.Services;

[assembly: FunctionsStartup(typeof(Notifications.Function.Startup))]

namespace Notifications.Function
{
    public class Startup : FunctionsStartup
    {
        public override void Configure(IFunctionsHostBuilder builder)
        {
            var connStr = System.Environment.GetEnvironmentVariable("NotificationsDbConnection");
            builder.Services.AddDbContext<NotificationsDbContext>(options => options.UseNpgsql(connStr));
            builder.Services.AddScoped<INotificationService, EfNotificationService>();
            builder.Services.AddScoped<INotificationPreferenceService, EfNotificationPreferenceService>();
            builder.Services.AddScoped<INotificationTemplateService, EfNotificationTemplateService>();
        }
    }
}
