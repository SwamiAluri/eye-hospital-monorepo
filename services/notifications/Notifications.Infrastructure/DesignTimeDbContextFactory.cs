using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Notifications.Infrastructure.Data;

namespace Notifications.Infrastructure
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<NotificationsDbContext>
    {
        public NotificationsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<NotificationsDbContext>();
            // Use a local/dev connection string for migrations. Update as needed.
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=notifications_dev;Username=postgres;Password=efpl!#$0606");
            return new NotificationsDbContext(optionsBuilder.Options);
        }
    }
}
