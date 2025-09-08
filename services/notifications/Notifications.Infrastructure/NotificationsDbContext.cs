using Microsoft.EntityFrameworkCore;
using Notifications.Domain.Models;

namespace Notifications.Infrastructure.Data
{
    public class NotificationsDbContext : DbContext
    {
        public NotificationsDbContext(DbContextOptions<NotificationsDbContext> options) : base(options) { }

    public DbSet<Notification> Notifications { get; set; }
    public DbSet<NotificationPreference> NotificationPreferences { get; set; }
    public DbSet<NotificationTemplate> NotificationTemplates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var template = modelBuilder.Entity<NotificationTemplate>();
            template.ToTable("templates", "notifications");
            template.HasKey(t => t.Id);
            template.Property(t => t.Id).HasColumnName("id");
            template.Property(t => t.TemplateKey).HasColumnName("template_key");
            template.Property(t => t.Locale).HasColumnName("locale");
            template.Property(t => t.Content).HasColumnName("content");
            template.Property(t => t.Channel).HasColumnName("channel");
            template.Property(t => t.Version).HasColumnName("version");
            template.Property(t => t.Active).HasColumnName("active");
            template.Property(t => t.CreatedAt).HasColumnName("created_at");
            template.Property(t => t.UpdatedAt).HasColumnName("updated_at");
            var notif = modelBuilder.Entity<Notification>();
            notif.ToTable("notifications", "notifications");
            notif.HasKey(n => n.NotifId);
            notif.Property(n => n.NotifId).HasColumnName("notif_id");
            notif.Property(n => n.RequestId).HasColumnName("request_id");
            notif.Property(n => n.PatientId).HasColumnName("patient_id");
            notif.Property(n => n.EntityType).HasColumnName("entity_type");
            notif.Property(n => n.EntityId).HasColumnName("entity_id");
            notif.Property(n => n.Type).HasColumnName("type");
            notif.Property(n => n.Channel).HasColumnName("channel");
            notif.Property(n => n.TemplateKey).HasColumnName("template_key");
            notif.Property(n => n.TemplateVersion).HasColumnName("template_version");
            notif.Property(n => n.Content).HasColumnName("content").HasColumnType("jsonb");
            notif.Property(n => n.TemplateData).HasColumnName("template_data").HasColumnType("jsonb");
            notif.Property(n => n.Status).HasColumnName("status");
            notif.Property(n => n.ProviderResponse).HasColumnName("provider_response").HasColumnType("jsonb");
            notif.Property(n => n.ProviderMessageId).HasColumnName("provider_message_id");
            notif.Property(n => n.Priority).HasColumnName("priority");
            notif.Property(n => n.SendAt).HasColumnName("send_at");
            notif.Property(n => n.CreatedAt).HasColumnName("created_at");
            notif.Property(n => n.UpdatedAt).HasColumnName("updated_at");

            var pref = modelBuilder.Entity<NotificationPreference>();
            pref.ToTable("preferences", "notifications");
            pref.HasKey(p => p.Id);
            pref.Property(p => p.Id).HasColumnName("id");
            pref.Property(p => p.UserId).HasColumnName("user_id");
            pref.Property(p => p.Category).HasColumnName("category");
            pref.Property(p => p.Channel).HasColumnName("channel");
            pref.Property(p => p.Enabled).HasColumnName("enabled");
            pref.Property(p => p.Locale).HasColumnName("locale");
            pref.Property(p => p.QuietHours).HasColumnName("quiet_hours").HasColumnType("jsonb");
            pref.Property(p => p.Dnd).HasColumnName("dnd");
            pref.Property(p => p.Optin).HasColumnName("optin");
            pref.Property(p => p.Legal).HasColumnName("legal");
            pref.Property(p => p.CreatedAt).HasColumnName("created_at");
            pref.Property(p => p.UpdatedAt).HasColumnName("updated_at");
        }
    }
}
