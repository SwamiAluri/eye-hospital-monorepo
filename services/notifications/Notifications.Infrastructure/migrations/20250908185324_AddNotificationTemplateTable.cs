using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notifications.Infrastructure.migrations
{
    /// <inheritdoc />
    public partial class AddNotificationTemplateTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Advanced indexes from DDL
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS idx_notification_user_id ON notifications.notifications(patient_id);");
            migrationBuilder.Sql("CREATE UNIQUE INDEX IF NOT EXISTS idx_notification_idempotency_key ON notifications.notifications(idempotency_key) WHERE idempotency_key IS NOT NULL;");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS idx_notification_status ON notifications.notifications(status);");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS idx_notification_preferences_user_id ON notifications.preferences(user_id);");

            migrationBuilder.CreateTable(
                name: "templates",
                schema: "notifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    template_key = table.Column<string>(type: "text", nullable: false),
                    locale = table.Column<string>(type: "text", nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    channel = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<string>(type: "text", nullable: false),
                    active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_templates", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "templates",
                schema: "notifications");
        }
    }
}
