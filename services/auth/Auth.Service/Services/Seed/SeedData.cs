using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Auth.Service.Data;
using Auth.Service.Models;

namespace Auth.Service.Services
{
    public static class SeedData
    {
        public static async Task EnsureSeedDataAsync(IServiceProvider services, IConfiguration config, ILogger logger)
        {
            try
            {
                using var scope = services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
                var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                // Run migrations
                logger.LogInformation("Applying EF migrations...");
                await db.Database.MigrateAsync();

                // Roles to ensure
                var roles = new[] { "admin", "doctor", "patient", "staff" };

                foreach (var r in roles)
                {
                    if (!await roleMgr.RoleExistsAsync(r))
                    {
                        logger.LogInformation("Creating role: {role}", r);
                        var rr = new IdentityRole(r);
                        await roleMgr.CreateAsync(rr);
                    }
                }

                // Admin user info from config/env
                var adminEmail = config["Seed:AdminEmail"];
                var adminPass = config["Seed:AdminPassword"];
                var adminUserName = config["Seed:AdminUserName"] ?? adminEmail;

                if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPass))
                {
                    logger.LogWarning("Admin seed values are missing (Seed:AdminEmail / Seed:AdminPassword). Skipping admin creation.");
                    return;
                }

                var existing = await userMgr.FindByEmailAsync(adminEmail);
                if (existing == null)
                {
                    logger.LogInformation("Creating admin user {email}", adminEmail);
                    var admin = new ApplicationUser
                    {
                        Email = adminEmail,
                        UserName = adminUserName,
                        FullName = config["Seed:AdminFullName"] ?? "System Administrator",
                        EmailConfirmed = true
                    };

                    var createRes = await userMgr.CreateAsync(admin, adminPass);
                    if (!createRes.Succeeded)
                    {
                        logger.LogError("Failed to create admin user: {errors}", string.Join(", ", createRes.Errors.Select(e => e.Description)));
                        return;
                    }

                    // Add to roles
                    await userMgr.AddToRoleAsync(admin, "admin");
                    await userMgr.AddToRoleAsync(admin, "staff");

                    logger.LogInformation("Admin user created: {email}", adminEmail);
                }
                else
                {
                    logger.LogInformation("Admin user already exists: {email}", adminEmail);
                }
            }
            catch (Exception ex)
            {
                // Do not rethrow in production warmup; log and continue
                var loggerFactory = services.GetService<ILoggerFactory>();
                loggerFactory?.CreateLogger("SeedData").LogError(ex, "An error occurred while seeding the database.");
            }
        }
    }
}
